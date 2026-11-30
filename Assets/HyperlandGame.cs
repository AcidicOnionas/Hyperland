using System.Collections.Generic;
using UnityEngine;

public sealed partial class HyperlandGame : MonoBehaviour
{
    const float Radius = .18f, Step = .235f, Height = .82f;
    static readonly string[] planes = { "XW", "YW", "ZW" };
    static readonly string[] chapters = { "The Folded Causeway", "The Printer’s Stair", "The High Margin", "The Dog-ear", "The Inclined Press", "The Atlas Spire", "The Saffron Cloister", "The Hanging Baths", "The Night Meridian", "The Last Signature", "The Lantern House", "The Nested Cabinet", "The Other Stair", "The Two Shores", "The Hollow Observatory", "The Sixteenth Vertex" };
    readonly List<CubeSection> solids = new List<CubeSection>();
    readonly List<Material> inks = new List<Material>();
    Transform room, courier;
    Material stone, wall, gold, ivory, ink, red, porcelain, brass;
    const float StarRadius=.22f;
    Mesh starMesh;
    PipModel pip;
    Transform beacon;
    Material sky;
    Material landscapeInk;
    Vector3 walkVelocity, lastPose;
    Vector3 sliderTarget;
    bool followingSlider;
    const string ProgressKey="Hyperland.CompletedChapters.v1";
    int completedChapters, lesson;
    float lessonTravel;
    Vector3 lessonStart;
    enum Page { Title, Play, Pause, Chapters, Settings, Closed }
    Page page, chapterBack;
    bool hasJourney;
    float curtain;
    Camera lens;
    Vector3 feet;
    Vector3 angles;
    SliceFrame frame;
    float offset,targetOffset;
    bool slidingOffset;
    bool CanTranslate => level<0 || level>=10;
    Material glass;

    Vector3 goalTop;

    int level, plane;
    bool blocked, won;
    float sliceHintUntil;
    bool wallInWay;


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureController()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.path != "Assets/Relay.unity") return;
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "Hyperland" && !root.TryGetComponent<HyperlandGame>(out _))
                root.AddComponent<HyperlandGame>();
    }

    Material Paint(float r,float g,float b)
    {
        var m = new Material(Resources.Load<Shader>("Porcelain")) { color = new Color(r,g,b) };
        inks.Add(m);
        return m;
    }

    void Start()
    {
        lens = Camera.main;
        if (!lens) lens = new GameObject("Isometric camera").AddComponent<Camera>();
        StartScore();
        lens.orthographic = true;
        var target = new Vector3(0,.55f,0);
        lens.transform.position = target + new Vector3(10,10,-10);
        lens.transform.LookAt(target);
        lens.clearFlags = CameraClearFlags.Skybox;
        sky=new Material(Resources.Load<Shader>("PaperSky")); inks.Add(sky);
        RenderSettings.skybox=sky; lens.allowMSAA=true; QualitySettings.antiAliasing=4;
        landscapeInk=new Material(Resources.Load<Shader>("PaperLandscape"));
        inks.Add(landscapeInk);
        lens.backgroundColor = new Color(.05f,.076f,.095f);
        RenderSettings.ambientLight = new Color(.65f,.67f,.72f);
        var lamp = new GameObject("Reading lamp").AddComponent<Light>();
        lamp.type = LightType.Directional;
        lamp.transform.rotation = Quaternion.Euler(44,-36,0);
        lamp.shadows=LightShadows.Soft; lamp.shadowStrength=.48f;
        RenderSettings.sun=lamp; QualitySettings.shadows=ShadowQuality.All;
        QualitySettings.shadowDistance=42;
        stone=Paint(.32f,.52f,.54f); wall=Paint(.48f,.69f,.67f);
        gold=Paint(.89f,.74f,.47f); ivory=Paint(.99f,.91f,.72f);
        ink=Paint(.09f,.12f,.16f); red=Paint(.70f,.37f,.28f);
        porcelain=Paint(.98f,.89f,.72f);brass=Paint(.94f,.68f,.31f);
        var enamel=Resources.Load<Shader>("Enamel");
        foreach(var m in new[]{stone,wall,gold,ivory}){Color tint=m.color;m.shader=enamel;m.color=tint;}
        wall.SetFloat("_Finish",1);
        gold.SetFloat("_Finish",2);
        completedChapters=Mathf.Clamp(PlayerPrefs.GetInt(ProgressKey,0),0,chapters.Length);
        glass=new Material(Resources.Load<Shader>("LanternGlass"));inks.Add(glass);
        LoadLevel(0);
        page=Page.Title;hasJourney=false;
    }

    CubeSection Add(string name,Material mat,float x0,float x1,float y0,float y1,
                    float z0,float z1,float w0=-5,float w1=5)
    {
        bool finiteBand=CanTranslate && (w0> -5 || w1<5);
        var shear=finiteBand?new Vector3(.38f,.18f,.46f):Vector3.zero;
        bool vaulted=(mat==stone || mat==wall) && y0<0 && x1-x0>1.4f && z1-z0>1.4f;
        var solid=new CubeSection(room,name,new HyperBox(x0,x1,y0,y1,z0,z1,w0,w1,shear),mat,vaulted?landscapeInk:null);
        solids.Add(solid);
        return solid;
    }

    void LoadLevel(int index)
    {
        if(index < -1 || index >= chapters.Length || index > completedChapters)return;
        if(room) {
            room.gameObject.SetActive(false);
            foreach(var solid in solids) solid.Dispose();

            solids.Clear();
            Destroy(room.gameObject);
        }
        level=index;
        page=Page.Play;hasJourney=true;curtain=.32f;
        lesson=0;lessonTravel=0;lessonStart=Vector3.zero;
        walkVelocity=Vector3.zero;followingSlider=false;
        ColorTheme(index);
        room=new GameObject(index<0?"First Steps":chapters[index]).transform;
        room.SetParent(transform,false);
        if(index==0) {
            Add("Vestibule",stone,-4,2,-.48f,0,-4,-1,-2,3);
            Add("Side wall",wall,-4,-3.72f,0,1.55f,-4,-1,-2,3);
            Add("Gap partition",wall,-4,2,0,1.15f,-1.24f,-1,-2,.45f);
            Add("Amber crossing",gold,-.75f,1.35f,-.36f,0,-1,1,.65f,2.35f);
            Add("Far hall",stone,-2.8f,3,-.48f,0,1,4.3f);
            Add("Hall screen",wall,-.42f,.42f,0,.9f,1.55f,1.75f);
            Add("Back wall",wall,-2.8f,3,0,1.45f,4.05f,4.3f);
            BuildGoal(new Vector3(0,.055f,3.4f));
            feet=new Vector3(0,0,-2.8f);
        } else if(index==1) {
            Add("Typesetter’s bench",stone,-4,-1,-.48f,0,-2,2);
            Add("Printer’s rule",gold,-1,1,-.36f,0,.4f,1.5f,.65f,2.4f);
            Add("Stair foot",stone,1,2,-.48f,0,-2,2.6f);
            for(int i=0;i<4;i++)
                Add("Type block "+(i+1),i%2==0?wall:stone,2+i*.48f,2+(i+1)*.48f,-.48f,(i+1)*.2f,-2,2.6f);
            Add("Printer’s landing",wall,3.92f,5,-.48f,.8f,-2,2.6f);
            Add("Type cabinet",stone,3.04f,3.23f,.6f,1.5f,.35f,2.6f);
            BuildGoal(new Vector3(4.46f,.855f,0));
            feet=new Vector3(-3,0,0);
        } else if(index==2) {
            Add("Bindery floor",stone,-2,2,-.5f,0,-4,-2);
            for(int i=0;i<4;i++)
                Add("Folio "+(i+1),i%2==0?wall:stone,-1,1,-.48f,(i+1)*.19f,-2+i*.4f,-2+(i+1)*.4f);
            Add("Gilt lift",gold,-1,1,-.48f,.95f,-.4f,1);
            Add("Upper gallery",stone,-1.35f,1.35f,.58f,.95f,1,4,1.15f,3);
            Add("Gallery screen",wall,-1.18f,.32f,.95f,1.6f,2.05f,2.25f,1.15f,3);
            Add("Gallery parapet",wall,-1.35f,-1.18f,.95f,1.45f,1,4,1.15f,3);
            BuildGoal(new Vector3(0,1.73f,3.3f));
            feet=new Vector3(0,0,-3);
        }
        if(index<0)BuildPrelude();
        else if(index==15)BuildSixteenthVertex();
        else if(index>=10)BuildHiddenRooms(index);
        else if(index>=6)BuildLastChapters(index);
        else if(index>=3)BuildAdvanced(index);
        plane=0; angles=Vector3.zero;offset=targetOffset=0;slidingOffset=false; won=blocked=false;sliceHintUntil=0;
        ResetView();
        BuildCourier();
        DrawSlice();
        outskirts=new GameObject("Distant architecture").transform;
        outskirts.SetParent(room,false);
        outskirts.gameObject.AddComponent<AtlasLandscape>().Build(index,solids,landscapeInk);
        PlaceCourier();
    }

    void ColorTheme(int index)
    {
        var themes=new[]{new Color(.62f,.76f,.77f),new Color(.68f,.73f,.81f),new Color(.71f,.80f,.70f),new Color(.55f,.69f,.79f)};
        int theme=AtlasLandscape.Theme(index);
        Color tone=themes[theme];
        stone.color=Color.Lerp(tone,new Color(.89f,.80f,.67f),.56f);wall.color=Color.Lerp(tone,new Color(.94f,.86f,.73f),.81f);
        sky.SetColor("_High",Color.Lerp(tone,new Color(.79f,.87f,.92f),.85f));
        sky.SetColor("_Low",Color.Lerp(tone,new Color(.90f,.94f,.93f),.90f));
        sky.SetFloat("_Season",theme);
    }
    void BuildCourier()
    {
        courier=new GameObject("Pip the cartographer").transform;
        courier.SetParent(room,false);
        pip=courier.gameObject.AddComponent<PipModel>();
        pip.Dress(red,porcelain,ink);
        courier.localPosition=lastPose=feet;
    }
    void BuildAdvanced(int index)
    {
        if(index==4){
            Add("Press forecourt",stone,-1,1,-.45f,0,-3,1);
            for(int i=0;i<4;i++)
                Add("Press step "+(i+1),wall,1+i*.38f,1+(i+1)*.38f,-.45f,(i+1)*.2f,-1.5f,.65f);
            Add("Press landing",stone,2.52f,3.7f,-.45f,.8f,-1.5f,.65f);
            Add("Inclined press bed",gold,2.55f,3.65f,.42f,.8f,.65f,2.1f,1.65f,3);
            Add("Upper type case",wall,1.7f,3.8f,.42f,.8f,2.1f,3.6f);
            BuildGoal(new Vector3(3.3f,2,3));feet=new Vector3(0,0,-2);
            return;
        }
        Add("Register table",stone,-2.5f,2.3f,-.45f,0,-3.5f,-.4f);
        Add("Diagonal crease",gold,.7f,1.75f,-.36f,0,-.4f,1.4f,.49f,2.05f);
        Add("Folded leaf",stone,index==3?.75f:-.3f,2,-.45f,0,1.4f,3);
        feet=new Vector3(0,0,-2.7f);

        if(index==3){
            Add("Return crease",gold,-.7f,.75f,-.36f,0,1.95f,2.75f,.42f,2.15f);
            Add("Outer leaf",stone,-1.8f,-.7f,-.45f,0,1.85f,2.95f);
            BuildGoal(new Vector3(-1.4f,.055f,2.24f));
            return;
        }

        for(int i=0;i<4;i++)
            Add("Index step "+(i+1),wall,2+i*.32f,2+(i+1)*.32f,-.4f,(i+1)*.19f,1.55f,2.55f);
        Add("Spire sill",stone,3.28f,4.3f,.35f,.76f,1.55f,2.55f);
        Add("Spire bridge",gold,3.3f,4.25f,.35f,.76f,2.55f,3.45f,3.1f,4.8f);
        Add("Crown",wall,3,4.4f,.35f,.76f,3.45f,4.35f,1,7);
        BuildGoal(new Vector3(4.14f,1.95f,5.45f));
    }

    // Preserve the old beacon's centre at the midpoint of its former idle bob.
    // The star is a collectible in room space and supplies no walkable surface.
    void BuildGoal(Vector3 top)
    {
        goalTop=top+Vector3.up*.38f;
        beacon=new GameObject("Compass star").transform;
        beacon.SetParent(room,false);
        beacon.localPosition=goalTop;
        beacon.localRotation=lens.transform.rotation;
        if(!starMesh)starMesh=MakeStar();
        beacon.gameObject.AddComponent<MeshFilter>().sharedMesh=starMesh;
        if(!starGold){starGold=new Material(Resources.Load<Shader>("Daystar"));inks.Add(starGold);}
        beacon.gameObject.AddComponent<MeshRenderer>().sharedMaterial=starGold;
        visibleStarRadius=0;
    }

    static Mesh MakeStar()
    {
        var vertices=new Vector3[60];
        var indices=new int[60];
        for(int i=0;i<10;i++){
            float a=(90+36*i)*Mathf.Deg2Rad,b=a+36*Mathf.Deg2Rad;
            Vector3 p=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*StarRadius*(i%2==0?1:.44f);
            Vector3 q=new Vector3(Mathf.Cos(b),Mathf.Sin(b),0)*StarRadius*(i%2==0?.44f:1);
            int k=i*6;
            vertices[k]=Vector3.back*.095f;vertices[k+1]=q;vertices[k+2]=p;
            vertices[k+3]=Vector3.forward*.095f;vertices[k+4]=p;vertices[k+5]=q;
        }
        for(int i=0;i<indices.Length;i++)indices[i]=i;
        var mesh=new Mesh{name="Faceted compass star",vertices=vertices,triangles=indices};
        mesh.RecalculateNormals();
        return mesh;
    }
    void DrawSlice()
    {
        frame=new SliceFrame(angles,offset);
        foreach(var solid in solids)solid.Rebuild(frame);
        Physics.SyncTransforms();
    }

    void SelectPlane(int next)=>plane=next;

    bool FindSupport(Vector3 p,SliceFrame candidate,out float top)
    {
        top=float.NegativeInfinity;
        foreach(var solid in solids)
            if(solid.Solid.Column(candidate,p,out _,out float y) && Mathf.Abs(y-p.y)<=Step)
                top=Mathf.Max(top,y);
        return !float.IsNegativeInfinity(top);
    }

    static bool BlocksBody(CubeSection solid,Vector3 feetAt,SliceFrame slice)
    {
        for(int i=0;i<5;i++){
            Vector3 probe=feetAt;
            if(i==1)probe.x+=Radius; if(i==2)probe.x-=Radius;
            if(i==3)probe.z+=Radius; if(i==4)probe.z-=Radius;
            if(solid.Solid.Column(slice,probe,out float lo,out float hi)
                && hi>feetAt.y+Step && lo<feetAt.y+Height)return true;
        }
        return false;
    }

    bool CanStand(Vector3 p,SliceFrame slice,out float top,out bool wall)
    {
        wall=false;
        if(!FindSupport(p,slice,out top))return false;
        p.y=top;
        foreach(var solid in solids){
            if(BlocksBody(solid,p,slice)){wall=true;return false;}
        }
        return true;
    }

    bool CanChangeSlice(SliceFrame slice,out float top)
    {
        if(CanStand(feet,slice,out top,out bool wall))return true;
        blocked=true;
        wallInWay=wall;
        sliceHintUntil=Time.unscaledTime+1.6f;
        return false;
    }

    void RotateTo(Vector3 target)
    {
        if(won)return;
        for(int i=0;i<3;i++)target[i]=Mathf.Clamp(target[i],0,90);
        if(target.Equals(angles))return;
        Vector3 before=angles;
        while(!angles.Equals(target)){
            Vector3 next=Vector3.MoveTowards(angles,target,.25f);
            if(!CanChangeSlice(new SliceFrame(next,offset),out float y))break;
            feet.y=y;angles=next;
            CheckStamp();if(won)break;
        }
        if(!angles.Equals(before))DrawSlice();
    }

    void ShiftTo(float target)
    {
        if(!CanTranslate || won)return;
        target=Mathf.Clamp(target,-3,3);
        float previous=offset;
        while(offset!=target){
            float next=Mathf.MoveTowards(offset,target,.025f);
            if(!CanChangeSlice(new SliceFrame(angles,next),out float y))break;
            offset=next;feet.y=y;
            CheckStamp();if(won)break;
        }
        if(offset!=previous)DrawSlice();
    }

    void Walk(Vector3 delta)
    {
        if(won)return;
        Vector3 next=feet+delta;
        if(CanStand(next,frame,out float y,out _)){
            next.y=y;
            feet=next;CheckStamp();
        }
    }

    static readonly int PipGround=Shader.PropertyToID("_PipGround");
    void PlaceCourier(){
        var displayed=courier.localPosition;displayed.x=feet.x;displayed.z=feet.z;
        displayed.y=Mathf.Lerp(displayed.y,feet.y,1-Mathf.Exp(-18*Time.deltaTime));
        courier.localPosition=displayed;
        Shader.SetGlobalVector(PipGround,room.TransformPoint(feet));
    }

    static bool TouchesGoal(Vector3 basePoint,Vector3 center,float radius)
    {
        Vector3 d=center-basePoint;
        float side=Mathf.Max(0,new Vector2(d.x,d.z).magnitude-.235f);
        float vertical=d.y-Mathf.Clamp(d.y,-.015f,Height+.025f);
        return side*side+vertical*vertical<=radius*radius;
    }
    void CheckStamp()
    {
        if(won)return;
        if(level==15 && !OnCrownDais())return;
        if(!(TouchesGoal(feet,goalTop,StarRadius) || TouchesVisibleStar(feet) ||
            (level!=15 && TouchesGoal(courier.localPosition,goalTop,StarRadius))))return;
        won=true;
        if(level>=0 && completedChapters==level){
            completedChapters=level+1;
            PlayerPrefs.SetInt(ProgressKey,completedChapters);
            PlayerPrefs.Save();
        }
    }
    void Advance(){
        if(level<0 || level==chapters.Length-1){page=Page.Title;hasJourney=false;}
        else LoadLevel(level+1);
    }


    void Update()
    {
        float dt=Mathf.Min(Time.deltaTime,.05f);
        UpdateView(dt);
        curtain=Mathf.MoveTowards(curtain,0,dt);
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(page==Page.Settings)page=settingsBack;
            else if(page==Page.Chapters)page=chapterBack;
            else if(page==Page.Play)page=Page.Pause;
            else if(page==Page.Pause)page=Page.Play;
        }
        if(page!=Page.Play || won)SoundSlice(Vector3.zero,0,dt);
        if(page!=Page.Play)return;
        if(Input.GetKeyDown(KeyCode.R))LoadLevel(level);
        if(won){
            PlaceCourier();
            pip.Pose(Vector3.zero,dt);
            if(Input.GetKeyDown(KeyCode.Return))Advance();
            return;
        }
        if(Input.GetKeyDown(KeyCode.Tab)) SelectPlane((plane+1)%planes.Length);
        for(int i=0;i<planes.Length;i++) if(!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift) && Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))) SelectPlane(i);
        Vector3 previousAngles=angles;
        float previousOffset=offset;
        blocked=false;
        Vector3 input=Vector3.zero;
        input[plane]=Axis(KeyCode.E,KeyCode.Q);
        if(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)){
            for(int i=0;i<3;i++)
                if(Input.GetKey((KeyCode)((int)KeyCode.Alpha1+i)))input[i]=Axis(KeyCode.E,KeyCode.Q);
        }
        if(input.sqrMagnitude>0){
            followingSlider=false;
            RotateTo(angles+input*32*dt);
        }else if(followingSlider){
            float distance=Vector3.Distance(angles,sliderTarget);
            float step=distance<.04f?distance:Mathf.Min(80*dt,distance*(1-Mathf.Exp(-14*dt)));
            RotateTo(Vector3.MoveTowards(angles,sliderTarget,step));
            if(blocked || angles.Equals(sliderTarget))followingSlider=false;
        }
        if(CanTranslate){
            int shift=Axis(KeyCode.F,KeyCode.V);
            if(shift!=0){slidingOffset=false;ShiftTo(offset+shift*1.6f*dt);}
            else if(slidingOffset){
                float distance=Mathf.Abs(targetOffset-offset);
                float step=distance<.003f?distance:Mathf.Min(3.2f*dt,distance*(1-Mathf.Exp(-14*dt)));
                ShiftTo(Mathf.MoveTowards(offset,targetOffset,step));
                if(blocked || offset==targetOffset)slidingOffset=false;
            }
        }
        SoundSlice(angles-previousAngles,offset-previousOffset,dt);
        float u=Axis(KeyCode.D,KeyCode.A)+Axis(KeyCode.RightArrow,KeyCode.LeftArrow);
        float z=Axis(KeyCode.W,KeyCode.S)+Axis(KeyCode.UpArrow,KeyCode.DownArrow);
        Vector3 desired=Vector3.ClampMagnitude(new Vector3(u,0,z),1)*2.7f;
        desired=Quaternion.AngleAxis(viewYaw,Vector3.up)*desired;
        walkVelocity=Vector3.MoveTowards(walkVelocity,desired,dt*(desired.sqrMagnitude>0?17:26));
        Vector3 delta=walkVelocity*dt;
        Walk(Vector3.right*delta.x); Walk(Vector3.forward*delta.z);
        PlaceCourier(); CheckStamp();
        Vector3 moved=feet-lastPose;
        if(pip.Pose(moved,dt))SoundFootfall();
        if(level<0)Practice(moved);
        lastPose=feet;
    }

    static int Axis(KeyCode positive,KeyCode negative)=>(Input.GetKey(positive)?1:0)-(Input.GetKey(negative)?1:0);

    void OnDestroy()
    {
        foreach(var solid in solids) solid.Dispose();
        if(starMesh)Destroy(starMesh);
        foreach(var mat in inks) Destroy(mat);
    }
}





