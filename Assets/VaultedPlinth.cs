using System.Collections.Generic;
using UnityEngine;

// A render-only undercroft follows the lower perimeter of the current 3D section.
public sealed class VaultedPlinth
{
    readonly Mesh mesh=new Mesh{name="Vaulted foundation"};
    readonly List<Vector3> vertices=new List<Vector3>();
    readonly List<Color> colors=new List<Color>();
    readonly List<int> indices=new List<int>();
    readonly Color stone=new Color(.84f,.82f,.73f), reveal=new Color(.49f,.62f,.63f);
    public VaultedPlinth(Transform parent,Material material){
        var obj=new GameObject("Undercroft");obj.transform.SetParent(parent,false);
        mesh.MarkDynamic();obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        obj.AddComponent<MeshRenderer>().sharedMaterial=material;
    }
    public void Clear(){mesh.Clear();vertices.Clear();indices.Clear();colors.Clear();}
    void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color ink){
        int k=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
        for(int i=0;i<4;i++)colors.Add(ink);
        indices.Add(k);indices.Add(k+1);indices.Add(k+2);indices.Add(k);indices.Add(k+2);indices.Add(k+3);
    }
    public void Face(List<Vector3> polygon,Vector3 center){
        for(int e=0;e<polygon.Count;e++){
            Vector3 a=polygon[e],b=polygon[(e+1)%polygon.Count];
            float length=Vector3.ProjectOnPlane(b-a,Vector3.up).magnitude;
            if(length<.48f)continue;
            // Set the arcade back behind the projecting coping of the walking surface.
            a=Vector3.Lerp(a,center,.085f);b=Vector3.Lerp(b,center,.085f);
            Vector3 inward=Vector3.ProjectOnPlane(center-(a+b)*.5f,Vector3.up).normalized*.16f;
            int bays=Mathf.Clamp(Mathf.RoundToInt(length/2.6f),1,3);
            float depth=Mathf.Min(1.74f,length/bays*.89f);
            for(int bay=0;bay<bays;bay++){
                for(int j=0;j<14;j++){
                    float t=(float)j/14,u=(j+1f)/14;
                    Vector3 p=Vector3.Lerp(a,b,(bay+t)/bays),q=Vector3.Lerp(a,b,(bay+u)/bays);
                    Vector3 lp=p-Vector3.up*Drop(t,depth),lq=q-Vector3.up*Drop(u,depth);
                    Quad(p,q,lq,lp,stone);
                    Quad(lp,lq,lq+inward,lp+inward,reveal);
                    Quad(lp+inward,lq+inward,q+inward,p+inward,stone);
                }
            }
        }
    }
    static float Drop(float t,float depth){
        float x=(t-.5f)/.355f;
        if(Mathf.Abs(x)>=1)return depth;
        return depth*(.67f-.50f*Mathf.Sqrt(1-x*x));
    }
    public void Finish(){if(vertices.Count==0)return;mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();}
    public void Dispose(){Object.Destroy(mesh);}
}
