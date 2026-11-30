using UnityEngine;

public sealed partial class HyperlandGame
{
    static readonly Color Panel=new Color(.97f,.95f,.88f,.83f);
    static readonly Color Paper=new Color(.15f,.21f,.22f);
    static readonly Color Accent=new Color(.49f,.34f,.15f);
    GUIStyle textStyle,headingStyle,buttonStyle;

    void InitType()
    {
        if(textStyle!=null)return;
        textStyle=new GUIStyle(GUI.skin.label){fontSize=15,alignment=TextAnchor.MiddleLeft,wordWrap=true};
        textStyle.normal.textColor=Paper;
        headingStyle=new GUIStyle(textStyle){fontSize=38,fontStyle=FontStyle.Normal};
        buttonStyle=new GUIStyle(textStyle){alignment=TextAnchor.MiddleCenter,fontSize=15};
    }
    static void TintRect(Rect r,Color color)
    {
        var prev=GUI.color;GUI.color=color;
        GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=prev;
    }
    bool Button(Rect r,string label,bool primary=false)
    {
        bool hover=r.Contains(Event.current.mousePosition);
        if(hover)TintRect(r,new Color(.98f,.97f,.91f,.55f));
        if(primary || hover)TintRect(new Rect(r.x+6,r.yMax-2,r.width-12,1),primary?Accent:Paper);
        buttonStyle.normal.textColor=primary?Accent:Paper;
        GUI.Label(r,label,buttonStyle);
        return GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    void OpenChapters()
    {
        selectedChapter=page==Page.Pause && level>=0?level:Mathf.Min(completedChapters,chapters.Length-1);
        chapterBack=page;page=Page.Chapters;
    }
    int selectedChapter;
    static readonly string[] lessonNames={"Walk","Width · XW","Height · YW","Depth · ZW","Turn back","Combine planes","Travel along W","Look around","Finish"};
    static readonly string[] lessonText={
        "Walk with WASD or the arrow keys. Stairs rise underfoot; turning a lift carries you with it.",
        "Select XW with 1 or its button. Hold E to turn, or drag the first slider right. Watch the gold bridge open.",
        "Select YW with 2 and hold E, or drag its slider. Watch the height of the pillar change. XW keeps its angle.",
        "Select ZW with 3, or press Tab to cycle planes. Turn with E or the slider and watch the depth of the landing.",
        "Hold Q to turn the selected plane back, or drag its slider left.",
        "Choose XW. Hold Shift + 3 while pressing E to turn XW and ZW together. You can also adjust the two sliders in sequence.",
        "In the lantern chapters, F and V slide the whole slice along W. Try the W slider, then bring it back to its centre mark.",
        "Drag with the right or middle mouse button, or pan with IJKL. Scroll to zoom. [ and ] turn the view. Space finds Pip; Home restores the overview.",
        "Cross the bridge and touch the star. Esc pauses and resumes. Menu opens the pause page. R restarts. Click the finish button or press Enter."
    };

    void SetLesson(int next)
    {
        lesson=Mathf.Clamp(next,0,lessonText.Length-1);
        lessonStart=angles;
        lessonTravel=0;
        if(lesson==6)visitedOffset=false;
    }
    bool visitedOffset;

    void Practice(Vector3 moved)
    {
        lessonTravel+=new Vector2(moved.x,moved.z).magnitude;
        Vector3 change=angles-lessonStart;
        bool tried=false;
        switch(lesson){
            case 0: tried=lessonTravel>.55f;break;
            case 1: tried=angles.x>=23 && Mathf.Abs(change.x)>=3;break;
            case 2: case 3: tried=Mathf.Abs(change[lesson-1])>=8;break;
            case 4: tried=Mathf.Min(change.x,Mathf.Min(change.y,change.z)) < -4;break;
            case 5: tried=Mathf.Abs(change.x)>=5 && Mathf.Abs(change.z)>=5;break;
            case 6: visitedOffset|=Mathf.Abs(offset)>.45f;tried=visitedOffset && Mathf.Abs(offset)<.1f;break;
            case 7: tried=Vector3.Distance(panTarget,OverviewFocus)>.45f;break;
        }
        if(tried)SetLesson(lesson+1);
    }

    void DrawLesson(float width,float height)
    {
        float x=239,y=height-120,w=width-x-18;
        TintRect(new Rect(x,y,w,105),Panel);
        GUI.Label(new Rect(x+14,y+5,w-173,27),lessonNames[lesson],textStyle);
        if(lesson>0 && Button(new Rect(x+w-137,y+6,57,25),"Back"))SetLesson(lesson-1);
        if(lesson+1<lessonText.Length && Button(new Rect(x+w-73,y+6,61,25),"Next"))SetLesson(lesson+1);
        GUI.Label(new Rect(x+14,y+34,w-28,65),lessonText[lesson],textStyle);
    }

    void OnGUI()
    {
        if(!room)return;
        InitType();
        float scale=Mathf.Min(Screen.width/800f,Screen.height/490f);
        scale=Mathf.Clamp(scale,.32f,2.5f);
        var matrix=GUI.matrix;
        GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
        float w=Screen.width/scale,h=Screen.height/scale;
        if(page==Page.Title || page==Page.Chapters){
            DrawFrontispiece(w,h);
        }else if(page==Page.Pause || page==Page.Settings || page==Page.Closed){
            DrawBookOverlay(w,h);
        }else{
            DrawBuriedGoal(scale);
            string chapterName=level<0?"First steps":chapters[level];
            float labelWidth=textStyle.CalcSize(new GUIContent(chapterName)).x+24;
            TintRect(new Rect(19,19,2,17),Accent);
            GUI.Label(new Rect(29,12,labelWidth,32),chapterName,textStyle);
            if(Button(new Rect(w-94,16,74,31),"Menu"))page=Page.Pause;
            if(level==15 && !won)GUI.Label(new Rect(29,40,w-170,28),"Raise the ivory altar to the star.",textStyle);
            if(inspecting && Button(new Rect(w-192,16,88,31),"Find Pip"))FindPip();
            if(won){
                float x=(w-244)*.5f;
                if(level<0){
                    TintRect(new Rect(x-68,h-116,380,37),Panel);
                    GUI.Label(new Rect(x-58,h-115,360,34),"Practice complete. Your journey awaits.",textStyle);
                }
                if(Button(new Rect(x,h-69,244,42),level<0?"Back to title":level==chapters.Length-1?"Finish atlas":"Next chapter",true))Advance();
            }else{
                // A persistent three-row instrument replaces the debug graph and numeric readouts.
                float extra=CanTranslate?32:0;
                TintRect(new Rect(17,h-116-extra,201,99+extra),new Color(.97f,.95f,.89f,.68f));
                for(int i=0;i<3;i++){
                    float y=h-108-extra+30*i;
                    if(Button(new Rect(24,y,46,23),planes[i],i==plane))SelectPlane(i);
                    Rect rail=new Rect(84,y+3,128,18);
                    float displayed=followingSlider?sliderTarget[i]:angles[i];
                    float v=Rail(rail,displayed,0,90,i==plane);
                    if(!Mathf.Approximately(v,displayed)){
                        SelectPlane(i);
                        if(!followingSlider)sliderTarget=angles;
                        sliderTarget[i]=v;followingSlider=true;
                    }
                }
                if(CanTranslate){
                    float y=h-48;
                    GUI.Label(new Rect(25,y,57,23),"W  ↔",textStyle);
                    Rect rail=new Rect(84,y+3,128,18);
                    float current=slidingOffset?targetOffset:offset;
                    float value=Rail(rail,current,-3,3,true);
                    if(!Mathf.Approximately(value,current)){targetOffset=value;slidingOffset=true;}
                }
                if(Time.unscaledTime<sliceHintUntil){
                    string hint=wallInWay?"Move clear of the wall to keep shifting.":"Move onto wider ground to keep turning.";
                    GUI.Label(new Rect(242,h-54,w-260,37),hint,textStyle);
                }else if(level<0){
                    DrawLesson(w,h);
                }else if(level==10){
                    GUI.Label(new Rect(240,h-62,w-265,48),"Turn XW and travel along W (V / F) to unfold the approach. Look for the far edge of the glass.",textStyle);
                }
            }
        }
        if(curtain>0)TintRect(new Rect(0,0,w,h),new Color(.82f,.83f,.77f,curtain/.32f*.75f));
        GUI.matrix=matrix;
    }
}
