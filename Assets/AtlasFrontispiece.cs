using UnityEngine;

public sealed partial class HyperlandGame
{
    AtlasLandscape menuModel;
    int displayedChapter;
    float openedAt,foldProgress;
    float chapterFrom,chapterPose;
    float seasonFrom,seasonTo;
    Color horizonFrom,horizonTo;
    ChapterTesseract dial;
    static readonly Color[] horizons={new Color(.73f,.87f,.79f),new Color(.91f,.76f,.72f),new Color(.67f,.84f,.87f),new Color(.75f,.74f,.88f)};
    GUIStyle plateTitle, plateCaption;

    void ShowFrontispiece(int chapter)
    {
        bool newModel=!menuModel;
        if(newModel){
            if(menuModel){menuModel.gameObject.SetActive(false);Destroy(menuModel.gameObject);}
            menuModel=new GameObject("Atlas frontispiece").AddComponent<AtlasLandscape>();
            menuModel.transform.SetParent(transform,false);
            menuModel.transform.localPosition=new Vector3(160,0,160);
            foldProgress=chapter<0?0:1;
            dial=menuModel.gameObject.AddComponent<ChapterTesseract>();
            dial.Build(Mathf.Max(0,chapter),landscapeInk);
        }
        if(newModel || displayedChapter!=chapter){
            int theme=chapter<0?0:AtlasLandscape.Theme(chapter);
            chapterFrom=newModel?chapter:chapterPose;
            horizonFrom=newModel?horizons[theme]:sky.GetColor("_Low");
            seasonFrom=newModel?theme:sky.GetFloat("_Season");
            horizonTo=horizons[theme];seasonTo=theme;
            displayedChapter=chapter;openedAt=Time.unscaledTime;
        }
        float t=Mathf.SmoothStep(0,1,(Time.unscaledTime-openedAt)/.85f);
        chapterPose=Mathf.Lerp(chapterFrom,chapter,t);
        Color horizon=Color.Lerp(horizonFrom,horizonTo,t);
        sky.SetColor("_Low",horizon);sky.SetColor("_High",Color.Lerp(horizon,new Color(.47f,.58f,.69f),.48f));
        sky.SetFloat("_Season",Mathf.Lerp(seasonFrom,seasonTo,t));
        sky.SetVector("_Drift",new Vector4(.92f*Mathf.Sin(chapterPose*.55f),.085f*Mathf.Sin(chapterPose*.87f),0,0));
        foldProgress=Mathf.MoveTowards(foldProgress,chapter<0?0:1,Time.unscaledDeltaTime/1.55f);
        dial.Unfold=Mathf.SmoothStep(0,1,foldProgress);
        dial.ChapterPose=Mathf.Max(0,chapterPose);
        lens.orthographicSize=Mathf.Lerp(3.45f,3.35f,dial.Unfold);
        Vector3 focus=menuModel.transform.position-new Vector3(1,0,1).normalized*(lens.orthographicSize*lens.aspect*.36f*(1-dial.Unfold));
        lens.transform.rotation=Quaternion.LookRotation(-IsometricBoom,Vector3.up);
        lens.transform.position=focus+IsometricBoom;
    }

    void DrawFrontispiece(float w,float h)
    {
        bool title=page==Page.Title;
        if(plateTitle==null){
            plateTitle=new GUIStyle(headingStyle){alignment=TextAnchor.MiddleCenter,fontSize=32};
            plateTitle.normal.textColor=new Color(.095f,.18f,.22f);
            plateCaption=new GUIStyle(textStyle){alignment=TextAnchor.MiddleCenter,fontSize=13};
            plateCaption.normal.textColor=plateTitle.normal.textColor;
        }
        float x=w*.5f, y=h-90;
        if(title){
            float left=w*.095f,top=h*.18f;
            GUI.Label(new Rect(left,top,280,65),"Hyperland",headingStyle);
            TintRect(new Rect(left,top+69,190,1),new Color(.49f,.53f,.49f,.56f));
            if(Button(new Rect(left,top+88,190,34),"Play",true))OpenChapters();
            if(Button(new Rect(left,top+126,190,32),"Level select"))OpenChapters();
            if(Button(new Rect(left,top+162,190,32),"Tutorial"))LoadLevel(-1);
            if(Button(new Rect(left,top+198,190,32),"Settings"))OpenSettings();
            if(Button(new Rect(left,top+234,190,32),"Quit"))QuitJourney();
        }else{
            GUI.Label(new Rect(18,14,w-36,26),"CHAPTER   "+(selectedChapter+1)+"   /   "+chapters.Length,plateCaption);
            GUI.Label(new Rect(12,37,w-24,54),chapters[selectedChapter],plateTitle);
            const float pitch=31;
            for(int i=0;i<chapters.Length;i++){
                var card=new Rect(x-pitch*chapters.Length*.5f+i*pitch,h-40,pitch-2,25);
                if(Button(card,(i+1).ToString("00"),i==selectedChapter))selectedChapter=i;
            }
            if(Button(new Rect(18,20,75,30),"Back"))page=chapterBack;
            if(selectedChapter>0 && Button(new Rect(x-205,y,85,38),"Previous"))selectedChapter--;
            if(selectedChapter+1<chapters.Length && Button(new Rect(x+120,y,85,38),"Next"))selectedChapter++;
            if(selectedChapter<=completedChapters){
                if(Button(new Rect(x-100,y,200,38),"Enter chapter",true)){
                    if(hasJourney && !won && level==selectedChapter)page=Page.Play;
                    else LoadLevel(selectedChapter);
                }
            }else GUI.Label(new Rect(x-112,y,224,40),"Complete chapter "+selectedChapter+" to unlock",plateCaption);
        }
    }
}
