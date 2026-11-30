using UnityEngine;

public sealed partial class AtlasLandscape
{
    static readonly Color Porcelain=new Color(.96f,.91f,.81f), Lagoon=new Color(.46f,.67f,.72f),
        Marigold=new Color(.91f,.74f,.46f), Leaf=new Color(.69f,.79f,.61f), Vermilion=new Color(.82f,.54f,.43f);

    public void BuildJoint(float r,bool selected,Material pigment)
    {
        Profile(Vector3.zero,12,selected?new Color(.88f,.65f,.53f):new Color(.88f,.84f,.73f),1,
            R(0,-r),R(r*.71f,-r*.71f),R(r,0),R(r*.71f,r*.71f),R(0,r));
        Finish(pigment);
    }

    public void BuildWayside(int theme,bool lower,Material pigment)
    {
        var p=Vector3.zero;
        if(lower){
            // An open loggia descends below the exposed lip, leaving the walkway free.
            Block(new Vector3(0,-.12f,0),new Vector3(1.72f,.12f,.57f),Porcelain);
            Arcade(new Vector3(0,-1.32f,-.07f));
            Block(new Vector3(0,-1.44f,0),new Vector3(1.44f,.13f,.47f),Lagoon);
            if(theme==2 || theme==0)Cascade(new Vector3(.45f,-.02f,-.32f),1.93f,.19f);
            else for(int i=0;i<3;i++)Profile(new Vector3(-.43f+i*.42f,-1.46f,0),6,Marigold,1,R(.017f,-.24f),R(.09f,-.11f),R(.03f,0));
        }else{
            Block(new Vector3(0,-.16f,0),new Vector3(1.15f,.17f,1.03f),Porcelain);
            Block(p,new Vector3(1.07f,.065f,.95f),Leaf);
            if(theme==3)BuildInstrument(Vector3.up*.05f,1.28f,14,pigment);
            else{
                for(int i=0;i<4;i++){
                    Vector3 q=new Vector3((i%2-.5f)*.62f,.065f,(i/2-.5f)*.62f);
                    Profile(q,8,Porcelain,1,R(.115f,0),R(.115f,.045f),R(.077f,.105f),R(.058f,1.06f),R(.081f,1.15f),R(.124f,1.18f),R(.124f,1.21f));
                }
                Profile(Vector3.up*1.26f,8,Porcelain,1,R(.55f,0),R(.59f,.035f),R(.59f,.078f),R(.55f,.105f));
                Profile(Vector3.up*1.36f,theme==1?4:8,theme==1?Vermilion:Marigold,1,
                    R(.56f,0),R(.57f,.028f),R(.49f,.11f),R(.30f,.25f),R(.16f,.39f),R(.045f,.52f));
                Profile(Vector3.up*1.84f,8,Marigold,1,R(.025f,0),R(.023f,.30f));
                var tip=new Vector3(0,2.12f,0);
                Quad(tip,tip+new Vector3(.26f,.08f,0),tip+new Vector3(.51f,.045f,0),tip+new Vector3(.27f,-.045f,0),Vermilion);
                Quad(tip+new Vector3(.27f,-.045f,0),tip+new Vector3(.51f,.045f,0),tip+new Vector3(.26f,.08f,0),tip,Vermilion);
            }
            Tree(new Vector3(-.43f,.06f,-.37f),.48f);
            Tree(new Vector3(-.28f,.06f,-.40f),.30f);
        }
        Finish(pigment);
    }
}
