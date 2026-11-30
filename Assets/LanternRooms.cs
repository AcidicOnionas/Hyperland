using UnityEngine;

public sealed partial class HyperlandGame
{
    // The brass sill, four walls and glazed roof share one finite extent in W.
    // The window is solid glass; the only entrance is around a fourth-dimensional edge.
    void LanternRoom(string name,float left,float right,float front,float back,
                     float floor,float height,float w0,float w1)
    {
        const float t=.16f;
        float roof=floor+height;
        Add(name+" left wall",wall,left,left+t,floor,roof,front,back,w0,w1);
        Add(name+" right wall",glass,right-t,right,floor,roof,front,back,w0,w1);
        Add(name+" back wall",wall,left+t,right-t,floor,roof,back-t,back,w0,w1);
        Add(name+" sill",gold,left+t,right-t,floor,floor+.25f,front,front+t,w0,w1);
        Add(name+" window",glass,left+t,right-t,floor+.25f,roof-.14f,front,front+t,w0,w1);
        Add(name+" lintel",wall,left+t,right-t,roof-.14f,roof,front,front+t,w0,w1);
        Add(name+" skylight",glass,left,right,roof,roof+.10f,front,back,w0,w1);
    }

    // These steps occupy the home band. Returning inside the room restores
    // the route up to the fixed goal without testing the player's dial settings.
    void HomeSteps(float x,float z,float floor,float starRise=.65f,float treadRise=.2f)
    {
        for(int i=0;i<3;i++)
            Add("Lantern tread "+(i+1),i==2?stone:gold,x-.65f,x+.65f,floor,floor+treadRise*(i+1),
                z+i*.35f,z+(i+1)*.35f,-.42f,.42f);
        Add("Lantern dais",stone,x-.7f,x+.7f,floor,floor+treadRise*3,z+1.05f,z+1.98f,-.42f,.42f);
        BuildGoal(new Vector3(x,floor+starRise,z+1.54f));
    }

    void BuildHiddenRooms(int index)
    {
        if(index==10){
            Add("Gatehouse",wall,.35f,2.8f,-.6f,0,-6.3f,-4.85f);
            Add("Folded approach",gold,1.25f,2.45f,-.4f,0,-4.85f,-3.5f,3.75f,5.45f);
            Add("Reading garden",stone,-3,3,-.5f,0,-3.5f,3);
            LanternRoom("Lantern house",-1.65f,1.65f,-.95f,2.7f,0,2,-.85f,.85f);
            HomeSteps(0,.15f,0);
            feet=new Vector3(1.85f,0,-5.6f);
        }else if(index==11){
            Add("West vestibule",wall,-6.6f,-5.1f,-.6f,0,.85f,3.1f);
            Add("Cabinet slide",gold,-5.1f,-3.7f,-.38f,0,1.45f,2.6f,3.75f,5.45f);
            Add("Cabinet plinth",stone,-3.7f,3.7f,-.58f,0,-4.4f,3.8f);
            LanternRoom("Outer case",-3,3,-2.6f,3.2f,0,2.7f,-3.4f,.85f);
            LanternRoom("Inner case",-1.5f,1.5f,-.65f,2.65f,0,1.9f,-4.15f,5.4f);
            HomeSteps(0,.1f,0);
            feet=new Vector3(-5.85f,0,2);
        }else if(index==12){
            Add("Stairhead island",wall,-3.35f,-.95f,-.6f,0,-6.5f,-5);
            Add("Counterfold",gold,-2.85f,-1.55f,-.4f,0,-5,-3.6f,-5.45f,-3.75f);
            Add("Ground floor",stone,-3.4f,3.6f,-.56f,0,-3.6f,3.2f);
            for(int i=0;i<6;i++)
                Add("Back stair "+(i+1),i%2==0?wall:gold,-2.85f,-1.55f,0,.15f*(i+1),
                    -1.7f+i*.46f,-1.7f+(i+1)*.46f,-2.8f,-.8f);
            Add("Shared landing",stone,-3,3.4f,.63f,.9f,1.06f,3);
            LanternRoom("Upper reading room",-.7f,3.12f,1.13f,2.93f,.9f,1.95f,-4.7f,4.05f);
            // A west-east staircase fits between the two glazed facades.
            for(int i=0;i<3;i++)Add("Upper tread",gold,-.22f+.36f*i,-.22f+.36f*(i+1),.9f,.96f+.06f*i,1.53f,2.53f,-.42f,.42f);
            Add("Upper desk",stone,.86f,2.65f,.9f,1.08f,1.53f,2.53f,-.42f,.42f);
            BuildGoal(new Vector3(2,1.85f,2.03f));
            feet=new Vector3(-2.2f,0,-5.75f);
        }else if(index==13){
            Add("South shore",stone,-3.1f,3,-.55f,0,-4,-1.35f);
            Add("Sunken causeway",gold,1.25f,2.45f,-.35f,0,-1.35f,-.25f,3.75f,5.55f);
            Add("Ferry island",wall,-2.6f,2.6f,-.72f,0,-.25f,.55f);
            Add("High causeway",gold,-2.45f,-1.25f,-.35f,0,.55f,1.75f,3.75f,5.65f);
            Add("North shore",stone,-3.1f,3,-.55f,0,1.75f,4.7f,-8,8);
            LanternRoom("Ferry office",-2.75f,.15f,1.93f,4.58f,0,1.8f,-.75f,3.4f);
            HomeSteps(-1.3f,2.25f,0);
            feet=new Vector3(.5f,0,-3.2f);
        }else{
            Add("South pendulum",wall,.7f,2.85f,-.6f,0,-7.1f,-5.8f);
            Add("Pendulum arm",gold,1.4f,2.55f,-.38f,0,-5.8f,-4.6f,3.75f,5.5f);
            Add("Observatory forecourt",stone,-3.35f,3.35f,-.65f,0,-4.6f,2.05f);
            LanternRoom("Outer observatory",-3.1f,3.1f,-2.7f,1.97f,0,3,-3.4f,.78f);
            for(int i=0;i<5;i++)
                Add("Counterstair "+(i+1),i%2==0?stone:wall,-2.65f,-1.45f,0,.2f*(i+1),
                    -1.9f+.49f*i,-1.9f+.49f*(i+1),-2.6f,-.85f);
            Add("Instrument gallery",stone,-2.8f,2.75f,.72f,1,.55f,1.73f);
            // The catwalk stays in one 4D band while the outer wall ends in another.
            Add("Lens catwalk",gold,-2.5f,-1.45f,.72f,1,1.73f,3.05f,3.95f,5.9f);
            Add("Telescope platform",wall,-2.65f,2.8f,.55f,1,3.05f,5.95f,-8,8);
            LanternRoom("Lens vault",-2.45f,.43f,3.18f,5.84f,1,2,-.88f,3.4f);
            HomeSteps(-1,3.55f,1,1.12f,.105f);
            feet=new Vector3(2,0,-6.45f);
        }
    }
}
