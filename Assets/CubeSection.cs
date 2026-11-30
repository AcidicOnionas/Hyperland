using System;
using System.Collections.Generic;
using UnityEngine;

// Each row maps the displayed point (u,v,t) to one coordinate of its 4D position.
// Apply world-plane rotations in a fixed XW, YW, ZW order, independent of UI selection.
public readonly struct SliceFrame
{
    readonly Vector3 x,y,z,w;
    public readonly float WOffset;
    public SliceFrame(Vector3 angles,float wOffset=0)
    {
        WOffset=wOffset;
        Vector3 carry=Vector3.zero;
        x=Rotate(Vector3.right,angles.x,ref carry);
        y=Rotate(Vector3.up,angles.y,ref carry);
        z=Rotate(Vector3.forward,angles.z,ref carry);
        w=carry;
    }
    static Vector3 Rotate(Vector3 axis,float degrees,ref Vector3 carry)
    {
        float c=degrees==90?0:Mathf.Cos(degrees*Mathf.Deg2Rad);
        float s=degrees==90?1:Mathf.Sin(degrees*Mathf.Deg2Rad);
        Vector3 row=c*axis-s*carry;
        carry=s*axis+c*carry;
        return row;
    }
    public Vector3 Row(int i)=>i==0?x:i==1?y:i==2?z:w;
}

public readonly struct HyperBox
{
    public readonly Vector4 Min,Max;
    readonly Vector3 shear;
    readonly float centreBias;
    public HyperBox(float x0,float x1,float y0,float y1,float z0,float z1,float w0,float w1,Vector3 shear=default)
    {
        Min=new Vector4(x0,y0,z0,w0); Max=new Vector4(x1,y1,z1,w1);
        this.shear=shear;
        centreBias=Vector3.Dot(shear,(Vector3)((Min+Max)*.5f));
    }

    // Oblique W end faces sweep across a slab during translation. Both mesh and
    // collision use this same world-to-solid coordinate map.
    public Vector3 WRow(SliceFrame f)=>f.Row(3)-shear.x*f.Row(0)-shear.y*f.Row(1)-shear.z*f.Row(2);
    public float WOrigin(SliceFrame f)=>f.WOffset+centreBias;
    // Clip a vertical line against the eight half-spaces of the actual slice.
    public bool Column(SliceFrame frame,Vector3 p,out float bottom,out float top)
    {
        bottom=float.NegativeInfinity; top=float.PositiveInfinity;
        for(int i=0;i<4;i++){
            var n=i==3?WRow(frame):frame.Row(i);
            float offset=n.x*p.x+n.z*p.z+(i==3?WOrigin(frame):0);
            if(Mathf.Abs(n.y)<1e-7f){
                if(offset<Min[i]-.00001f || offset>Max[i]+.00001f)return false;
                continue;
            }
            float a=(Min[i]-offset)/n.y,b=(Max[i]-offset)/n.y;
            bottom=Mathf.Max(bottom,Mathf.Min(a,b)); top=Mathf.Min(top,Mathf.Max(a,b));
            if(bottom>=top)return false;
        }
        return true;
    }
}

public sealed class CubeSection
{
    public readonly HyperBox Solid;
    public bool HasVolume {get;private set;}
    readonly Mesh mesh=new Mesh();
    readonly MeshCollider collider;
    readonly MeshRenderer renderer;
    public Material SurfaceMaterial=>renderer.sharedMaterial;
    readonly MaterialPropertyBlock glaze=new MaterialPropertyBlock();
    readonly List<Vector3> vertices=new List<Vector3>(64), face=new List<Vector3>(12);
    readonly List<int> triangles=new List<int>(144);
    readonly Vector3[] normals=new Vector3[8];
    readonly float[] limits=new float[8];
    readonly List<Vector3> points=new List<Vector3>(32);

    readonly VaultedPlinth plinth;
    public CubeSection(Transform parent,string name,HyperBox solid,Material material,Material foundation=null)
    {
        Solid=solid;
        var obj=new GameObject(name);
        obj.transform.SetParent(parent,false);
        mesh.name=name+" section";mesh.MarkDynamic();
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        renderer=obj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        collider=obj.AddComponent<MeshCollider>();
        if(foundation)plinth=new VaultedPlinth(obj.transform,foundation);
    }

    public void SetPassage(int axis,int direction,float state){
        glaze.SetVector("_Passage",new Vector4(axis,direction,state,0));
        renderer.SetPropertyBlock(glaze);
    }
    public void Rebuild(SliceFrame frame)
    {
        var origin=new Vector4(0,0,0,Solid.WOrigin(frame));
        Vector3 wRow=Solid.WRow(frame);
        glaze.SetVector("_Min4",Solid.Min-origin);
        glaze.SetVector("_Max4",Solid.Max-origin);
        glaze.SetVector("_RowX",frame.Row(0));
        glaze.SetVector("_RowY",frame.Row(1));
        glaze.SetVector("_RowZ",frame.Row(2));
        glaze.SetVector("_RowW",wRow);
        renderer.SetPropertyBlock(glaze);
        collider.sharedMesh=null;
        plinth?.Clear();
        mesh.Clear(); vertices.Clear();triangles.Clear();points.Clear();HasVolume=false;
        for(int i=0;i<4;i++){
            var row=i==3?wRow:frame.Row(i);
            if(row.sqrMagnitude<1e-14f && (Solid.Min[i]>origin[i] || Solid.Max[i]<origin[i]))return;
            normals[2*i]=-row; normals[2*i+1]=row;
            limits[2*i]=origin[i]-Solid.Min[i]; limits[2*i+1]=Solid.Max[i]-origin[i];
        }
        // Three distinct box facets define each candidate vertex. Retain it only
        // when it satisfies every slab; order the boundary polygons on their facets.
        for(int a=0;a<6;a++)for(int b=a+1;b<7;b++)for(int c=b+1;c<8;c++){
            var bc=Vector3.Cross(normals[b],normals[c]);
            float det=Vector3.Dot(normals[a],bc);
            if(Mathf.Abs(det)<1e-7f)continue;
            var p=(limits[a]*bc+limits[b]*Vector3.Cross(normals[c],normals[a])+limits[c]*Vector3.Cross(normals[a],normals[b]))/det;
            bool keep=true;
            for(int k=0;k<8;k++)if(Vector3.Dot(normals[k],p)>limits[k]+.000012f){keep=false;break;}
            if(!keep)continue;
            foreach(var v in points)if((v-p).sqrMagnitude<1e-9f){keep=false;break;}
            if(keep)points.Add(p);
        }
        if(points.Count<4)return;
        Vector3 interior=Vector3.zero;
        foreach(var p in points)interior+=p;
        interior/=points.Count;
        for(int k=0;k<8;k++){
            var n=normals[k];float length=n.magnitude;
            if(length<1e-7f)continue;
            float distance=limits[k]/length;n/=length;
            if(distance-Vector3.Dot(n,interior)<1e-6f)continue;
            bool duplicate=false;
            for(int j=0;j<k;j++){
                float other=normals[j].magnitude;
                if(other>1e-7f && (n-normals[j]/other).sqrMagnitude<1e-12f && Mathf.Abs(distance-limits[j]/other)<1e-5f){duplicate=true;break;}
            }
            if(duplicate)continue;
            face.Clear();Vector3 center=Vector3.zero;
            foreach(var p in points)if(Mathf.Abs(Vector3.Dot(n,p)-distance)<.00004f){face.Add(p);center+=p;}
            if(face.Count<3)continue;
            center/=face.Count;
            var right=Vector3.Cross(n,Mathf.Abs(n.y)<.9f?Vector3.up:Vector3.right).normalized;
            var up=Vector3.Cross(n,right);
            face.Sort((a,b)=>Polar(a-center,right,up).CompareTo(Polar(b-center,right,up)));
            if(k==2 && n.y<-.05f)plinth?.Face(face,center);
            int start=vertices.Count;vertices.AddRange(face);
            for(int j=1;j+1<face.Count;j++){
                triangles.Add(start);triangles.Add(start+j);triangles.Add(start+j+1);
            }
        }
        if(triangles.Count<12)return;
        mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();
        collider.sharedMesh=mesh;HasVolume=true;plinth?.Finish();
    }
    // A separating face supplies a conservative empty-ball radius for this
    // convex section. The same half-spaces generated its mesh and collider.
    public float Clearance(Vector3 point)
    {
        if(!HasVolume)return float.PositiveInfinity;
        float separation=0;
        for(int k=0;k<8;k++){
            float distance=Vector3.Dot(normals[k],point)-limits[k];
            if(distance>0 && normals[k].sqrMagnitude>1e-14f)
                separation=Mathf.Max(separation,distance/normals[k].magnitude);
        }
        return separation;
    }
    static float Polar(Vector3 v,Vector3 right,Vector3 up)=>Mathf.Atan2(Vector3.Dot(v,up),Vector3.Dot(v,right));
    public void Dispose(){plinth?.Dispose();UnityEngine.Object.Destroy(mesh);}
}
