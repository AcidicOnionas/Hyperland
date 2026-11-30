using UnityEngine;

// A folded travelling cloak, a pale cowl and one trailing end of cloth.
public sealed class PipModel : MonoBehaviour
{
    Transform body, left, right, ribbon;
    float stride, pace;
    Quaternion heading;
    public void Dress(Material coat,Material paper,Material leather)
    {
        body=new GameObject("Pip").transform;body.SetParent(transform,false);
        left=Oval("Left shoe",body,new Vector3(-.091f,.069f,-.023f),new Vector3(.145f,.13f,.21f),leather);
        right=Oval("Right shoe",body,new Vector3(.091f,.069f,-.023f),new Vector3(.145f,.13f,.21f),leather);
        Profile("Folded mantle",new[]{new Vector2(.207f,.105f),new Vector2(.216f,.14f),new Vector2(.159f,.35f),new Vector2(.121f,.486f),new Vector2(.072f,.535f)},coat,.012f,0);
        Oval("Face in shadow",body,new Vector3(0,.59f,-.07f),new Vector3(.19f,.18f,.15f),leather);
        Profile("Limestone cowl",new[]{new Vector2(.117f,.59f),new Vector2(.158f,.638f),new Vector2(.142f,.70f),new Vector2(.084f,.762f),new Vector2(.012f,.824f)},paper,0,.095f);
        ribbon=Oval("Trailing fold",body,new Vector3(.10f,.39f,.103f),new Vector3(.065f,.235f,.035f),coat);
        heading=body.localRotation=Quaternion.Euler(0,-25,0);
    }
    static Transform Oval(string label,Transform parent,Vector3 pos,Vector3 size,Material mat)
    {
        var obj=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.name=label;obj.transform.SetParent(parent,false);obj.transform.localPosition=pos;
        obj.transform.localScale=size;obj.GetComponent<SphereCollider>().enabled=false;
        obj.GetComponent<Renderer>().sharedMaterial=mat;return obj.transform;
    }
    void Profile(string label,Vector2[] rings,Material mat,float pleat,float lean)
    {
        const int sides=40;
        var verts=new Vector3[sides*rings.Length+2];
        var tris=new System.Collections.Generic.List<int>();
        for(int j=0;j<rings.Length;j++)for(int i=0;i<sides;i++){
            float a=i*Mathf.PI*2/sides;
            float r=rings[j].x+Mathf.Cos(a*3)*pleat*(1f-(float)j/(rings.Length-1));
            int v=j*sides+i,next=j*sides+(i+1)%sides;
            float taper=(float)j/(rings.Length-1);
            verts[v]=new Vector3(Mathf.Cos(a)*r+lean*taper*taper,rings[j].y,Mathf.Sin(a)*r*.88f+lean*taper*.5f);
            if(j+1<rings.Length)tris.AddRange(new[]{v,v+sides,next,next,v+sides,next+sides});
            if(j==0)tris.AddRange(new[]{verts.Length-2,v,next});
            if(j==rings.Length-1)tris.AddRange(new[]{verts.Length-1,next,v});
        }
        verts[verts.Length-2]=Vector3.up*rings[0].y;verts[verts.Length-1]=new Vector3(lean,rings[rings.Length-1].y,lean*.5f);
        var mesh=new Mesh{name=label,vertices=verts,triangles=tris.ToArray()};mesh.RecalculateNormals();
        var obj=new GameObject(label);obj.transform.SetParent(body,false);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;obj.AddComponent<MeshRenderer>().sharedMaterial=mat;
    }
    public bool Pose(Vector3 movement,float dt)
    {
        Vector3 flat=new Vector3(movement.x,0,movement.z);
        float distance=flat.magnitude;
        float speed=distance/Mathf.Max(.001f,dt);
        pace=Mathf.Lerp(pace,Mathf.Clamp01(speed/2.3f),1-Mathf.Exp(-13*dt));
        float previousStride=stride;
        stride=Mathf.Repeat(stride+distance*5.6f,Mathf.PI*2);
        if(distance>.0001f)
            heading=Quaternion.Slerp(heading,Quaternion.LookRotation(-flat),1-Mathf.Exp(-14*dt));

        float transfer=Mathf.Cos(stride);
        float rise=.038f*transfer*transfer*pace;
        float breath=.004f*Mathf.Sin(Time.time*1.8f)*(1-pace);
        body.localPosition=heading*Vector3.right*(transfer*.017f*pace)+Vector3.up*(rise+breath);
        body.localRotation=heading*Quaternion.Euler(-3*pace,0,transfer*2.4f*pace);
        PlaceFoot(left,-.091f,stride,rise+breath);
        PlaceFoot(right,.091f,stride+Mathf.PI,rise+breath);
        ribbon.localRotation=Quaternion.Euler(12+Mathf.Sin(stride-.65f)*14*pace,0,-17+transfer*5*pace);
        return (previousStride<Mathf.PI)!=(stride<Mathf.PI);
    }

    void PlaceFoot(Transform foot,float x,float phase,float bodyLift)
    {
        float swing=Mathf.Max(0,Mathf.Sin(phase));
        foot.localPosition=new Vector3(x,.069f-bodyLift+.079f*swing*swing*pace,
            -.023f+Mathf.Cos(phase)*.12f*pace);
        foot.localRotation=Quaternion.Euler(14*Mathf.Cos(phase)*swing*pace,0,0);
    }
    void OnDestroy(){
        foreach(var filter in GetComponentsInChildren<MeshFilter>())
            if(filter.sharedMesh && filter.sharedMesh.name==filter.gameObject.name)Destroy(filter.sharedMesh);
    }
}
