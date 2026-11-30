using UnityEngine;

public sealed partial class HyperlandGame
{
    void BuildPrelude()
    {
        Add("Forecourt",stone,-1.9f,1.9f,-.45f,0,-2.8f,-.48f);
        Add("Turning leaf",gold,.53f,1.7f,-.28f,0,-.48f,.64f,.35f,2.1f);
        Add("Garden landing",wall,-1.6f,2,-.45f,0,.64f,2.75f);
        Add("Practice pillar",wall,-1.65f,-1.25f,0,1.35f,-1.65f,-1.18f,-.95f,.95f);
        feet=new Vector3(-.55f,0,-2);
        BuildGoal(new Vector3(.54f,.05f,2));
    }

    // Resolve a fixed finish from an authored world point at a design orientation.
    // Only level construction uses this bearing; arrival is always spatial contact.
    void GoalAt(Vector3 world,Vector3 designAngles)
    {
        var f=new SliceFrame(designAngles);
        Vector3 a=f.Row(0),b=f.Row(1),c=f.Row(2);
        float u=world.x/a.x,v=(world.y-b.x*u)/b.y;
        BuildGoal(new Vector3(u,v,(world.z-c.x*u-c.y*v)/c.z));
    }

    void BuildLastChapters(int index)
    {
        if(index==6){
            Add("East cloister",stone,-1.2f,2.8f,-.65f,0,-3.5f,-1);
            Add("Saffron hinge",gold,1.45f,2.55f,-.32f,0,-1,1,.62f,2.2f);
            Add("Turning court",wall,1,2.8f,-.85f,0,1,3.2f);
            Add("West hinge",gold,-1,1,-.32f,0,2,2.85f,.36f,2.2f);
            Add("West cloister",stone,-3,-1,-.65f,0,1.7f,3.2f);
            feet=new Vector3(0,0,-2.7f);GoalAt(new Vector3(-2,.055f,2.4f),new Vector3(30,0,25));
        } else if(index==7){
            Add("Bathhouse entrance",stone,-3.2f,-1,-.7f,0,-3.5f,-1);
            for(int i=0;i<4;i++)Add("Travertine tread",wall,-2.95f,-1.15f,-.6f,.2f*(i+1),-1+i*.4f,-1+(i+1)*.4f);
            Add("Raised bath",stone,-3,-1,-.6f,.8f,.6f,2.4f);
            Add("Aqueduct",gold,-1,1,.48f,.8f,1.1f,2,.99f,1.72f);
            Add("Water garden",wall,1,3.3f,-.7f,.8f,.95f,3.3f);
            Add("Garden screen",stone,1.8f,2.04f,.8f,1.65f,2.05f,3.3f);
            feet=new Vector3(-2,0,-2.6f);GoalAt(new Vector3(2.65f,.855f,2.55f),new Vector3(0,35,25));
        } else if(index==8){
            Add("Observatory",wall,.8f,3.2f,-.8f,0,.65f,2.4f);
            Add("East meridian",gold,-.8f,.8f,-.32f,0,1.15f,1.95f,.10f,1.45f);
            Add("Meridian court",stone,-3,-.8f,-.7f,0,.72f,2.45f);
            Add("Counterfold",gold,-2.65f,-1.55f,-.32f,0,-2,.72f,-2.65f,-.7f);
            Add("Night archive",wall,-3,-.3f,-.65f,0,-3.4f,-2);
            feet=new Vector3(2.6f,0,1.55f);GoalAt(new Vector3(-.95f,.055f,-2.75f),new Vector3(30,0,25));
        } else {
            Add("Bookbinder’s quay",stone,.75f,2.9f,-.65f,0,-4,-2.8f);
            for(int i=0;i<4;i++)Add("Gilded stair",wall,1.1f,2.75f,-.6f,.2f*(i+1),-2.8f+.4f*i,-2.8f+.4f*(i+1));
            Add("East sill",stone,1,2.9f,-.6f,.8f,-1.2f,-.8f);
            Add("First signature",gold,1.55f,2.55f,.44f,.8f,-.8f,1.65f,.9f,2.95f);
            Add("High court",wall,.85f,2.85f,-.55f,.8f,1.65f,3);
            Add("Spine",gold,-1.15f,.85f,.44f,.8f,1.95f,2.75f,.65f,2.8f);
            Add("Counterweight court",stone,-2.95f,-1.15f,-.6f,.8f,1.55f,2.95f);
            Add("Last signature",gold,-2.65f,-1.65f,.44f,.8f,2.95f,4.05f,-1.85f,-.55f);
            Add("Colophon",wall,-3,-1.35f,-.6f,.8f,4.05f,5.25f);
            feet=new Vector3(2,0,-3.5f);GoalAt(new Vector3(-2.15f,.855f,4.68f),new Vector3(32,20,0));
        }
    }
}

