using UnityEngine;

public sealed partial class HyperlandGame
{
    static readonly Vector3 OverviewFocus=new Vector3(0,.55f,0);
    static readonly Vector3 IsometricBoom=new Vector3(10,10,-10);
    Vector3 panTarget,panFocus,panVelocity;
    Vector2 lastPointer;
    float zoomTarget=1,zoomFactor=1,viewYaw,yawTarget;
    bool draggingView,inspecting;

    void ResetView()
    {
        panTarget=panFocus=OverviewFocus;panVelocity=Vector3.zero;
        zoomTarget=zoomFactor=1;viewYaw=yawTarget=0;
        draggingView=inspecting=false;
    }

    void FindPip()
    {
        panTarget=courier.position+Vector3.up*.42f;
        panVelocity=Vector3.zero;zoomTarget=1;draggingView=false;inspecting=true;
    }

    void PanBy(Vector2 screenDistance)
    {
        var heading=Vector3.ProjectOnPlane(lens.transform.up,Vector3.up).normalized;
        // Translate the focal point across the horizontal plane. Foreshortening must
        // be inverted for a vertical mouse drag to track the map under the pointer.
        panTarget+=lens.transform.right*screenDistance.x+
            heading*(screenDistance.y/Vector3.Dot(heading,lens.transform.up));
        float reach=Mathf.Max(14,Vector3.Distance(OverviewFocus,courier.position)+5,
            Vector3.Distance(OverviewFocus,goalTop)+5);
        panTarget=OverviewFocus+Vector3.ClampMagnitude(panTarget-OverviewFocus,reach);
        inspecting=true;
    }

    void ReadViewControls(float dt)
    {
        Vector2 pointer=Input.mousePosition;
        if(Input.GetMouseButtonDown(1)||Input.GetMouseButtonDown(2)){
            draggingView=true;lastPointer=pointer;
        }
        if(draggingView){
            if(Input.GetMouseButton(1)||Input.GetMouseButton(2)){
                Vector2 delta=lastPointer-pointer;
                if(delta.sqrMagnitude>0)PanBy(delta*(2*lens.orthographicSize/Mathf.Max(1,lens.pixelHeight)));
                lastPointer=pointer;
            }else draggingView=false;
        }
        var keys=new Vector2(Axis(KeyCode.L,KeyCode.J),Axis(KeyCode.I,KeyCode.K));
        if(keys.sqrMagnitude>0)PanBy(keys.normalized*(lens.orthographicSize*1.3f*dt));
        float wheel=Input.mouseScrollDelta.y;
        if(wheel!=0){zoomTarget=Mathf.Clamp(zoomTarget*Mathf.Exp(-.13f*wheel),.55f,1.7f);inspecting=true;}
        if(Input.GetKeyDown(KeyCode.LeftBracket)){yawTarget-=90;inspecting=true;}
        if(Input.GetKeyDown(KeyCode.RightBracket)){yawTarget+=90;inspecting=true;}
        if(Input.GetKeyDown(KeyCode.Space))FindPip();
        if(Input.GetKeyDown(KeyCode.Home)){panTarget=OverviewFocus;zoomTarget=1;yawTarget=0;inspecting=false;}
    }

    Transform outskirts;

    void UpdateView(float dt)
    {
        if(page==Page.Title || page==Page.Chapters || page==Page.Closed || (page==Page.Settings && settingsBack==Page.Title)){
            ShowFrontispiece(page==Page.Chapters?selectedChapter:-1);
            return;
        }
        if(menuModel){Destroy(menuModel.gameObject);menuModel=null;ColorTheme(level);}
        if(page==Page.Play)ReadViewControls(dt);else draggingView=false;
        panFocus=Vector3.SmoothDamp(panFocus,panTarget,ref panVelocity,draggingView?.045f:.15f,Mathf.Infinity,dt);
        float ease=1-Mathf.Exp(-10*dt);
        viewYaw=Mathf.LerpAngle(viewYaw,yawTarget,ease);
        zoomFactor=Mathf.Lerp(zoomFactor,zoomTarget,ease);
        bool wide=level==5 || level==9 || level>=10;
        float framing=Mathf.Max(wide?6.8f:5.1f,(wide?8.5f:6.8f)/lens.aspect);
        lens.orthographicSize=framing*zoomFactor;
        Vector3 boom=Quaternion.AngleAxis(viewYaw,Vector3.up)*IsometricBoom;
        lens.transform.rotation=Quaternion.LookRotation(-boom,Vector3.up);
        Vector3 focus=panFocus;
        lens.transform.position=focus+boom;
        // Orthographic projection keeps the silhouette while depth places all scenery behind the puzzle.
        if(outskirts)outskirts.position=lens.transform.forward*64f+focus*.32f+Vector3.down*.8f;

        float horizon=Vector3.Dot(focus,lens.transform.right)*.011f+Mathf.Sin(viewYaw*Mathf.Deg2Rad)*.12f;
        sky.SetVector("_Drift",new Vector4(horizon,0,0,0));

    }
    void OnApplicationFocus(bool focused){if(!focused)draggingView=false;}
}
