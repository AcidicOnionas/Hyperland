using System.Collections.Generic;
using UnityEngine;

// A chapter's outlying islands share a single vertex-coloured display mesh.
// The scenery has no colliders and is never included in the slice or floor solver.
public sealed partial class AtlasLandscape : MonoBehaviour
{
    readonly List<Vector3> vertices=new List<Vector3>();
    readonly List<Color> colors=new List<Color>();
    readonly List<int> triangles=new List<int>();
    Mesh mesh;
    static readonly Color Rock=new Color(.43f,.54f,.56f), Limestone=new Color(.81f,.77f,.65f),
        Turf=new Color(.56f,.69f,.57f), Bark=new Color(.53f,.42f,.32f), Cypress=new Color(.29f,.53f,.48f),
        Clay=new Color(.74f,.47f,.38f), Copper=new Color(.76f,.63f,.40f), Slate=new Color(.39f,.53f,.61f);

    public static int Theme(int chapter)
    {
        switch(chapter){
            case 1:case 4:case 8:return 1; // printers' district
            case 2:case 7:case 13:return 2; // bath gardens
            case 5:case 9:case 12:case 14:return 3; // observatories
            default:return 0;
        }
    }

    public void Build(int chapter,List<CubeSection> solids,Material material)
    {
        int theme=Theme(chapter);
        var right=new Vector3(1,0,1).normalized;
        var far=new Vector3(-1,0,1).normalized;
        float west=0,east=0;
        foreach(var section in solids){
            var box=section.Solid;
            west=Mathf.Min(west,Vector3.Dot(right,(Vector3)box.Min));
            east=Mathf.Max(east,Vector3.Dot(right,(Vector3)box.Max));
        }
        // A single distant cloister, held above its stepped garden by open bays.
        BuildCourt(right*(west-1.1f)+far*3.3f+Vector3.down*.85f,theme,material);
        Finish(material);
    }
    void BuildCourt(Vector3 p,int theme,Material material){
        for(int i=0;i<3;i++)Arcade(p+Vector3.right*(i-1)*1.12f);
        Block(p+Vector3.up*1.26f,new Vector3(3.75f,.16f,1.04f),Limestone);
        Vector3 terrace=p+new Vector3(-1.16f,1.42f,0);
        Block(terrace,new Vector3(1.05f,.08f,.88f),Turf);
        Tree(terrace+Vector3.up*.08f, .83f);
        Vector3 tower=p+new Vector3(1.22f,1.42f,0);
        for(int i=0;i<4;i++){
            Vector3 q=tower+new Vector3((i%2-.5f)*.68f,0,(i/2-.5f)*.58f);
            Profile(q,12,Limestone,1,R(.091f,0),R(.078f,.16f),R(.062f,1.44f));
        }
        Block(tower+Vector3.up*1.44f,new Vector3(.91f,.12f,.82f),Limestone);
        if(theme==3)BuildInstrument(tower+Vector3.up*1.56f,.73f,theme,material);
        else Profile(tower+Vector3.up*1.56f,16,Copper,1,R(.405f,0),R(.405f,.032f),R(.355f,.12f),R(.245f,.23f),R(.10f,.345f),R(.018f,.41f));
        Stair(p+new Vector3(-1.55f,0,-1.78f),.21f,11);
    }
    void Finish(Material material){
        mesh=new Mesh{name="Atlas architecture"};
        mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetTriangles(triangles,0);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
        gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;
        vertices.Clear();colors.Clear();triangles.Clear();
    }
    int Vertex(Vector3 p,Color color){int i=vertices.Count;vertices.Add(p);colors.Add(color);return i;}
    void Tri(int a,int b,int c){triangles.Add(a);triangles.Add(b);triangles.Add(c);}
    void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color color){
        int i=Vertex(a,color);Vertex(b,color);Vertex(c,color);Vertex(d,color);
        Tri(i,i+1,i+2);Tri(i,i+2,i+3);
    }
    // Rings are ordered from the base upwards. Shared vertices round the sides
    // while separate caps retain the sharp lip of stonework and glazed roofs.
    void Profile(Vector3 p,int sides,Color color,float depth,params Vector2[] rings)
    {
        int start=vertices.Count;
        for(int j=0;j<rings.Length;j++)for(int i=0;i<sides;i++){
            float a=2*Mathf.PI*i/sides;
            Vertex(p+new Vector3(Mathf.Cos(a)*rings[j].x,rings[j].y,Mathf.Sin(a)*rings[j].x*depth),color);
        }
        for(int j=1;j<rings.Length;j++)for(int i=0;i<sides;i++){
            int a=start+(j-1)*sides+i,b=start+(j-1)*sides+(i+1)%sides;
            Tri(a,a+sides,b);Tri(b,a+sides,b+sides);
        }
        for(int end=0;end<2;end++){
            int row=end*(rings.Length-1);
            int center=Vertex(p+Vector3.up*rings[row].y,color);
            for(int i=0;i<sides;i++)Vertex(vertices[start+row*sides+i],color);
            for(int i=0;i<sides;i++){
                int a=center+1+i,b=center+1+(i+1)%sides;
                if(end==0)Tri(center,a,b);else Tri(center,b,a);
            }
        }
    }
    static Vector2 R(float radius,float height)=>new Vector2(radius,height);
    void Island(Vector3 p,float r,int theme){
        Profile(p,9,Rock,.80f,R(.14f*r,-1.45f*r),R(.58f*r,-1.13f*r),R(.90f*r,-.61f*r),R(.99f*r,-.14f*r));
        Profile(p,9,Limestone,.80f,R(r,-.15f*r),R(1.01f*r,-.08f*r));
        Profile(p,9,theme==0?Turf:Limestone,.80f,R(r,-.079f*r),R(.97f*r,0));
    }
    void Tree(Vector3 p,float s){
        Profile(p,9,Bark,1,R(.065f*s,0),R(.047f*s,.39f*s));
        Profile(p,32,new Color(.62f,.73f,.60f),.79f,R(.13f*s,.35f*s),R(.32f*s,.45f*s),R(.39f*s,.62f*s),R(.36f*s,.80f*s),R(.22f*s,.96f*s),R(.03f*s,1.02f*s));
    }
    void Shrine(Vector3 p,float s){
        Profile(p,8,Limestone,1,R(.42f*s,0),R(.42f*s,.13f*s),R(.31f*s,.19f*s),R(.30f*s,.86f*s));
        Profile(p,8,Slate,1,R(.40f*s,.86f*s),R(.42f*s,.92f*s),R(.1f*s,1.19f*s));
        Profile(p,12,Copper,1,R(.055f*s,1.18f*s),R(.014f*s,1.40f*s));
    }
    void Atelier(Vector3 p,float s=1){
        Profile(p,4,Limestone,.88f,R(.77f*s,0),R(.77f*s,.73f*s));
        Profile(p,4,Clay,.88f,R(.88f*s,.73f*s),R(.9f*s,.78f*s),R(.39f*s,1.10f*s));
        Vector3 flue=p+new Vector3(-.35f,0,.18f)*s;
        Profile(flue,8,Clay,1,R(.145f*s,.84f*s),R(.112f*s,1.43f*s),R(.16f*s,1.44f*s),R(.16f*s,1.5f*s));
        Profile(flue,8,Slate,1,R(.097f*s,1.50f*s),R(.097f*s,1.505f*s));
        // Recessed-looking inlays on the two street facades.
        foreach(int sign in new[]{-1,1}){
            Vector3 tangent=new Vector3(1,0,sign*.88f).normalized;
            Vector3 face=p+new Vector3(sign*.386f,.39f,-.34f)*s;
            for(int k=-1;k<=1;k+=2){
                Vector3 m=face+tangent*(k*.15f*s),t=tangent*.076f*s,v=Vector3.up*.155f*s;
                Quad(m-t-v,m-t+v,m+t+v,m+t-v,Slate);
            }
        }
    }
    void Bowl(Vector3 p,float s){
        Profile(p,20,Limestone,1,R(.51f*s,0),R(.52f*s,.12f*s),R(.59f*s,.25f*s),R(.58f*s,.28f*s));
        Profile(p,24,new Color(.44f,.68f,.68f),1,R(.50f*s,.281f*s),R(.50f*s,.285f*s));
    }
    void Arcade(Vector3 p){
        for(int i=-1;i<=1;i++){
            var q=p+Vector3.right*i*.56f;
            Profile(q,16,Limestone,1,R(.125f,0),R(.125f,.055f),R(.094f,.10f),R(.077f,.83f),R(.085f,.90f),R(.13f,.96f));
        }
        for(int i=0;i<2;i++){
            Vector3 center=p+Vector3.right*(-.28f+.56f*i)+Vector3.up*.95f;
            for(int j=0;j<12;j++){
                float a=j*Mathf.PI/12,b=(j+1)*Mathf.PI/12;
                Vector3 u=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0),v=new Vector3(Mathf.Cos(b),Mathf.Sin(b),0);
                Vector3 f=Vector3.back*.11f;
                Quad(center+u*.20f+f,center+v*.20f+f,center+v*.32f+f,center+u*.32f+f,Limestone);
                Quad(center+u*.32f+f,center+v*.32f+f,center+v*.32f-f,center+u*.32f-f,Limestone);
                Quad(center+u*.20f-f,center+v*.20f-f,center+v*.20f+f,center+u*.20f+f,Limestone);
                Quad(center+u*.32f-f,center+v*.32f-f,center+v*.20f-f,center+u*.20f-f,Limestone);
            }
        }
    }
    void Observatory(Vector3 p){
        Profile(p,16,Limestone,1,R(.61f,0),R(.64f,.12f),R(.50f,.19f),R(.49f,.90f));
        Profile(p,20,Copper,1,R(.54f,.90f),R(.54f,.98f));
        Profile(p,24,Slate,1,R(.53f,.98f),R(.49f,1.19f),R(.36f,1.39f),R(.19f,1.51f),R(.025f,1.55f));
        Profile(p,12,Copper,1,R(.055f,1.55f),R(.018f,1.78f));
    }
    void OnDestroy(){if(mesh)Destroy(mesh);}
}
