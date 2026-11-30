using UnityEngine;

public sealed partial class HyperlandGame
{
    Material starGold;
    float visibleStarRadius;

    void LateUpdate()
    {
        if(!beacon || page!=Page.Play)return;
        float t=Time.time;
        Vector3 center=goalTop+Vector3.up*(.085f*Mathf.Sin(t*2.3f));
        float clearance=StarRadius+.006f;
        foreach(var section in solids)
            clearance=Mathf.Min(clearance,section.Clearance(center));
        visibleStarRadius=Mathf.Clamp(clearance-.006f,0,StarRadius);
        beacon.localPosition=center;
        beacon.localScale=Vector3.one*(visibleStarRadius/StarRadius);
        beacon.rotation=lens.transform.rotation*Quaternion.Euler(0,30*Mathf.Sin(t*1.4f),t*54);
        if(!won && TouchesVisibleStar(feet))CheckStamp();
    }

    bool TouchesVisibleStar(Vector3 p)
    {
        return visibleStarRadius>.001f && TouchesGoal(p,beacon.localPosition,visibleStarRadius);
    }

    void DrawBuriedGoal(float uiScale)
    {
        if(visibleStarRadius>StarRadius*.32f || won)return;
        Vector3 pos=lens.WorldToScreenPoint(room.TransformPoint(goalTop));
        if(pos.z<=0)return;
        Vector2 center=new Vector2(pos.x,Screen.height-pos.y)/uiScale;
        var matrix=GUI.matrix;
        GUI.matrix=matrix*Matrix4x4.TRS(center,Quaternion.Euler(0,0,45),Vector3.one);
        Color rim=new Color(.98f,.85f,.39f,.92f);
        TintRect(new Rect(-5,-5,10,1.5f),rim);TintRect(new Rect(-5,3.5f,10,1.5f),rim);
        TintRect(new Rect(-5,-5,1.5f,10),rim);TintRect(new Rect(3.5f,-5,1.5f,10),rim);
        GUI.matrix=matrix;
    }
}
