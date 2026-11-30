using UnityEngine;

public sealed partial class HyperlandGame
{
    void BuildSixteenthVertex()
    {
        Add("Departure sill",wall,1.15f,3.2f,-.56f,0,-7.1f,-5.8f);
        Add("Dawn span",gold,1.4f,2.65f,-.34f,0,-5.8f,-4.7f,3.72f,5.52f);
        Add("East turning court",stone,1.2f,3.4f,-.62f,0,-4.7f,-3.35f,-9,9);
        Add("Reversed transept",gold,-1.55f,1.2f,-.34f,0,-4.55f,-3.48f,-5.65f,-3.45f);
        Add("West turning court",wall,-3.15f,-1.55f,-.58f,0,-4.7f,-2.7f,-9,9);
        LanternRoom("East gatehouse",1.21f,3.37f,-4.70f,-3.35f,0,1.93f,-1.45f,1.2f);
        LanternRoom("West vestry",-3.12f,-1.57f,-4.68f,-2.73f,0,1.83f,.26f,2.55f);
        for(int i=0;i<6;i++){
            Add("Return stair "+(i+1),i%2==0?ivory:gold,-2.92f,-1.58f,0,.18f*(i+1),
                -2.7f+i*.42f,-2.7f+(i+1)*.42f,-2.55f,-.68f);
        }
        Add("Elevated transverse gallery",stone,-3.15f,3.35f,.76f,1.08f,-.18f,2.2f,-5,7.25f);
        // The partitions occupy opposite W bands. Their intervening chamber
        // gives Pip a place to reverse the slice between thresholds.
        Add("Amber screen",glass,-1.02f,-.85f,1.08f,3.24f,-.18f,2.2f,-3.95f,.9f);
        Add("Blue screen",glass,.72f,.89f,1.08f,3.24f,-.18f,2.2f,.10f,4.35f);
        Add("Reading room parapet",ivory,-1.06f,.93f,1.08f,2.25f,2.05f,2.2f,-5,7.25f);
        Add("Reading room lintel",wall,-1.06f,.93f,3.12f,3.28f,-.18f,2.2f,-5,7.25f);
        Add("Compound span",gold,1.4f,2.72f,.78f,1.08f,2.2f,4,5.28f,6.30f);
        Add("Crown vestibule",wall,.35f,3.9f,.61f,1.08f,4,4.91f,-5,7.25f);
        Add("Western ambulatory",wall,.35f,1.45f,.61f,1.08f,4.91f,7.48f,-5,7.25f);
        Add("Eastern ambulatory",wall,2.75f,3.9f,.61f,1.08f,4.91f,7.48f,-5,7.25f);
        LanternRoom("Ivory crown",.57f,3.66f,4.16f,7.28f,1.08f,2.55f,-2.95f,2.95f);
        // A narrow staircase crosses the open well at the heart of the crown.
        for(int i=0;i<3;i++)Add("Crown tread",gold,1.45f,2.75f,1.04f,1.08f+.105f*(i+1),
            4.91f+i*.35f,4.91f+(i+1)*.35f,-.42f,.42f);
        crownDais=Add("Crown dais",ivory,1.4f,2.8f,1.04f,1.395f,5.96f,6.54f,-.42f,.42f);
        BuildGoal(new Vector3(2.1f,2.35f,6.47f));
        feet=new Vector3(2.36f,0,-6.45f);
    }
}
