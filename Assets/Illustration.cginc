#ifndef HYPERLAND_ILLUSTRATION_INCLUDED
#define HYPERLAND_ILLUSTRATION_INCLUDED

// Four painted face families, shared by the sliced and authored meshes.
// World-space directions keep the palette attached to the building on camera turns.
half3 AtlasInk(half3 pigment, half3 normal, float viewDepth, float height)
{
    half3 n=normalize(normal);
    half sunward=smoothstep(-.26,.26,dot(n,half3(-.78,0,-.62)));
    half up=smoothstep(.22,.70,n.y);
    half down=smoothstep(.15,.82,-n.y);
    half3 warm=pigment*half3(.93,.85,.74)+half3(.025,.026,.025);
    half3 cool=pigment*half3(.64,.72,.79)+half3(.035,.045,.059);
    half3 under=pigment*half3(.52,.62,.73)+half3(.05,.057,.072);
    half3 paper=pigment*half3(1.02,1.01,.975)+half3(.017,.016,.017);
    half3 ink=lerp(lerp(lerp(cool,warm,sunward),paper,up),under,down);
    ink*=.989+.019*smoothstep(-2.,3.,height);
    half distanceWash=.19*smoothstep(19.,70.,viewDepth);
    return lerp(ink,half3(.80,.86,.89),distanceWash);
}
#endif
