using UnityEngine;

public sealed partial class AtlasLandscape
{
    Transform instrument;
    float spin,tilt;

    void Block(Vector3 p,Vector3 size,Color tint)
    {
        var a=p+new Vector3(-size.x,0,-size.z)*.5f;
        var x=Vector3.right*size.x;var z=Vector3.forward*size.z;var y=Vector3.up*size.y;
        Quad(a,a+y,a+y+x,a+x,tint);
        Quad(a+x,a+x+y,a+x+y+z,a+x+z,tint);
        Quad(a+x+z,a+x+z+y,a+z+y,a+z,tint);
        Quad(a+z,a+z+y,a+y,a,tint);
        Quad(a+y,a+y+z,a+y+z+x,a+y+x,tint);
        Quad(a,a+x,a+x+z,a+z,tint);
    }

    void Stair(Vector3 p,float tread,int count)
    {
        for(int i=0;i<count;i++)
            Block(p+Vector3.forward*(i*tread),new Vector3(tread*3.4f,tread*.62f*(i+1),tread),i%2==0?Limestone:new Color(.79f,.70f,.59f));
    }

    void Cascade(Vector3 lip,float drop,float width)
    {
        var water=new Color(.46f,.82f,.83f);
        Block(lip+Vector3.down*drop,new Vector3(width,drop,.07f),water);
        Block(lip+new Vector3(.03f,-drop,-.038f),new Vector3(width*.12f,drop,.01f),new Color(.83f,.97f,.91f));
        Bowl(lip+Vector3.down*(drop+.18f),width*2.6f);
    }

    void Hoop(float radius,float thickness,Quaternion rotation,Color color)
    {
        const int steps=48;
        for(int i=0;i<steps;i++){
            float a=2*Mathf.PI*i/steps,b=2*Mathf.PI*(i+1)/steps;
            Vector3 u=rotation*new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
            Vector3 v=rotation*new Vector3(Mathf.Cos(b),Mathf.Sin(b),0);
            Vector3 side=rotation*Vector3.forward*thickness*.5f;
            float inner=radius-thickness;
            Quad(u*radius+side,v*radius+side,v*inner+side,u*inner+side,color);
            Quad(u*inner-side,v*inner-side,v*radius-side,u*radius-side,color);
            Quad(u*radius-side,v*radius-side,v*radius+side,u*radius+side,color);
            Quad(u*inner+side,v*inner+side,v*inner-side,u*inner-side,color);
        }
    }

    void BuildInstrument(Vector3 p,float size,int chapter,Material material)
    {
        Profile(p,10,Limestone,1,R(.30f*size,0),R(.32f*size,.09f*size),R(.13f*size,.17f*size),R(.10f*size,.39f*size));
        instrument=new GameObject("Orrery").transform;
        instrument.SetParent(transform,false);
        instrument.localPosition=p+Vector3.up*(1.03f*size);
        instrument.localScale=Vector3.one*size;
        var dial=instrument.gameObject.AddComponent<AtlasLandscape>();
        dial.Hoop(.68f,.034f,Quaternion.identity,Copper);
        dial.Hoop(.54f,.027f,Quaternion.Euler(18,65,0),Limestone);
        dial.Profile(Vector3.zero,10,Clay,1,R(.02f,-.23f),R(.18f,0),R(.02f,.23f));
        dial.Finish(material);
        spin=9+chapter%5*2;tilt=10+chapter%4*6;
    }
    void Update()
    {
        if(instrument)instrument.localRotation=Quaternion.Euler(tilt,Time.time*spin,17);
    }

}
