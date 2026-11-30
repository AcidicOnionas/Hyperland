using UnityEngine;

// This closed Euler circuit visits each tesseract edge once. Each length of
// title ribbon therefore has one specific edge to straighten into and back.
public sealed class ChapterTesseract : MonoBehaviour
{
    static readonly int[] route={0,8,10,2,6,14,10,11,3,7,15,11,9,1,5,13,9,8,12,14,15,13,12,4,6,7,5,4,0,2,3,1,0};
    const int Steps=5, Sections=32*Steps, Sides=8;
    const float BarRadius=.0195f, JointRadius=.026f;
    readonly Transform[] jewels=new Transform[16];
    readonly Vector3[] projected=new Vector3[16];
    readonly Vector3[] folded=new Vector3[(Sections+1)*Sides];
    readonly Vector3[] vertices=new Vector3[Sections*Sides*4];
    readonly Color[] colors=new Color[Sections*Sides*4];
    readonly Vector3[] cornerA=new Vector3[Sides],cornerB=new Vector3[Sides];
    static readonly Color[] inks={new Color(.46f,.67f,.72f),new Color(.91f,.74f,.46f),new Color(.96f,.91f,.81f),new Color(.82f,.54f,.43f)};
    static readonly Color outside=new Color(.93f,.87f,.74f), inside=new Color(.55f,.69f,.70f), link=new Color(.80f,.76f,.65f);
    // Start at the same corner as the title ribbon and trace both profiles in order.
    readonly Vector2[] round=new Vector2[Sides];
    Mesh ribbon;
    Transform marker;
    float lastTint=-1;
    public float ChapterPose {get;set;}
    public float Unfold {get;set;}

    static Vector3 Fold(float t){
        float r=1.13f+.48f*Mathf.Cos(3*t);
        return new Vector3(r*Mathf.Cos(2*t),.7f*Mathf.Sin(3*t),r*Mathf.Sin(2*t));
    }
    public void Build(int index,Material pigment){
        ChapterPose=index;
        for(int j=0;j<Sides;j++){
            float angle=(135-j*360f/Sides)*Mathf.Deg2Rad;
            round[j]=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
        }
        for(int i=0;i<16;i++){
            var gem=new GameObject("Corner").AddComponent<AtlasLandscape>();
            gem.transform.SetParent(transform,false);gem.BuildJoint(JointRadius,false,pigment);jewels[i]=gem.transform;
        }
        var core=new GameObject("Compass gem").AddComponent<AtlasLandscape>();
        marker=core.transform;marker.SetParent(transform,false);core.BuildJoint(.058f,true,pigment);
        for(int i=0;i<=Sections;i++){
            float t=2*Mathf.PI*(i%Sections)/Sections;
            Vector3 center=Fold(t), tangent=(Fold(t+.001f)-Fold(t-.001f)).normalized;
            Vector3 across=Quaternion.AngleAxis(28*Mathf.Sin(3*t),tangent)*Vector3.Cross(tangent,Vector3.up).normalized*.22f;
            Vector3 thick=Vector3.Cross(tangent,across).normalized*.037f;
            for(int j=0;j<Sides;j++){
                Vector2 q=round[j]/Mathf.Max(Mathf.Abs(round[j].x),Mathf.Abs(round[j].y));
                folded[Sides*i+j]=center+q.x*across+q.y*thick;
            }
        }
        ribbon=new Mesh{name="Folded atlas"};ribbon.MarkDynamic();
        int[] triangles=new int[Sections*Sides*6];
        for(int i=0;i<Sections*Sides;i++){
            int v=i*4,k=i*6;triangles[k]=v;triangles[k+1]=v+1;triangles[k+2]=v+2;
            triangles[k+3]=v;triangles[k+4]=v+2;triangles[k+5]=v+3;
        }
        ribbon.vertices=vertices;ribbon.triangles=triangles;
        gameObject.AddComponent<MeshFilter>().sharedMesh=ribbon;
        gameObject.AddComponent<MeshRenderer>().sharedMaterial=pigment;
        LateUpdate();
    }
    void LateUpdate(){
        float time=Time.unscaledTime,phase=time*.19f+ChapterPose*.52f;
        float c=Mathf.Cos(phase),s=Mathf.Sin(phase);
        Quaternion orientation=Quaternion.Euler(7+4*Mathf.Sin(time*.14f),14+13*Mathf.Sin(time*.13f+ChapterPose*.54f),-5+3*Mathf.Sin(ChapterPose*.72f));
        Quaternion titleRotation=Quaternion.Euler(20,time*6,26);
        for(int i=0;i<16;i++){
            float x=(i&1)==0?-1:1,y=(i&2)==0?-1:1,z=(i&4)==0?-1:1,w=(i&8)==0?-1:1;
            projected[i]=orientation*new Vector3(x*c-w*s,y,z)*(1.32f/(1.75f-.51f*(x*s+w*c)));
            jewels[i].localPosition=projected[i];
            jewels[i].localScale=Vector3.one*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.55f,1,Unfold));
        }
        int from=Mathf.Clamp(Mathf.FloorToInt(ChapterPose),0,15);
        marker.localPosition=Unfold*Vector3.Lerp(projected[from],projected[Mathf.Min(15,from+1)],ChapterPose-from);
        marker.localScale=Vector3.one*Mathf.SmoothStep(0,1,Unfold);
        bool tintChanged=lastTint!=Unfold;
        for(int edge=0;edge<32;edge++){
            Vector3 a=projected[route[edge]],b=projected[route[edge+1]],tangent=(b-a).normalized;
            Quaternion basis=Quaternion.FromToRotation(Vector3.up,tangent);
            Vector3 across=basis*Vector3.right*BarRadius, thick=basis*Vector3.back*BarRadius;
            // Terminate inside the rounded joint, so four flat ends never protrude.
            float trim=Mathf.Sqrt(JointRadius*JointRadius-BarRadius*BarRadius)*.88f;
            a+=tangent*trim;b-=tangent*trim;
            int first=route[edge],second=route[edge+1];
            Color finish=((first^second)==8)?link:((first&8)!=0?outside:inside);
            for(int step=0;step<=Steps;step++){
                int section=edge*Steps+step;
                Vector3 center=Vector3.Lerp(a,b,(float)step/Steps);
                for(int j=0;j<Sides;j++){
                    Vector3 strut=center+across*round[j].x+thick*round[j].y;
                    cornerB[j]=Vector3.Lerp(titleRotation*folded[section*Sides+j],strut,Unfold);
                }
                if(step>0)for(int j=0;j<Sides;j++){
                    int next=(j+1)%Sides,v=((section-1)*Sides+j)*4;
                    vertices[v]=cornerA[j];vertices[v+1]=cornerB[j];vertices[v+2]=cornerB[next];vertices[v+3]=cornerA[next];
                    if(tintChanged){
                        Color col=Color.Lerp(inks[j/2],finish,Unfold);
                        colors[v]=colors[v+1]=colors[v+2]=colors[v+3]=col;
                    }
                }
                for(int j=0;j<Sides;j++)cornerA[j]=cornerB[j];
            }
        }
        ribbon.vertices=vertices;
        if(tintChanged){ribbon.colors=colors;lastTint=Unfold;}
        ribbon.RecalculateNormals();ribbon.RecalculateBounds();
    }
    void OnDestroy(){if(ribbon)Destroy(ribbon);}
}
