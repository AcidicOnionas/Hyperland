using UnityEngine;

public sealed partial class HyperlandGame
{
    CubeSection crownDais;

    bool OnCrownDais()
    {
        var slice=new SliceFrame(angles,offset);
        float authoredHeight=Vector3.Dot(slice.Row(1),feet);
        return Mathf.Abs(authoredHeight-crownDais.Solid.Max.y)<.012f &&
            crownDais.Solid.Column(slice,feet,out _,out float top) && Mathf.Abs(top-feet.y)<.015f;
    }
}
