using UnityEngine;
public sealed partial class HyperlandGame
{
    Page settingsBack;
    void OpenSettings(){settingsBack=page;page=Page.Settings;}

    void DrawBookOverlay(float w,float h)
    {
        float x=w*.11f, y=h*.19f;
        TintRect(new Rect(0,0,w,h),new Color(.94f,.92f,.85f,.77f));
        GUI.Label(new Rect(x,y,330,54),page==Page.Pause?"Paused":page==Page.Settings?"Settings":"Journey closed",headingStyle);
        y+=76;
        if(page==Page.Settings){
            if(Button(new Rect(x,y,200,34),score.mute?"Music   /   Off":"Music   /   On"))ToggleScore();
            GUI.Label(new Rect(x,y+47,82,25),"Volume",textStyle);
            float volume=Rail(new Rect(x+80,y+48,120,22),score.volume,0,1,true);
            if(!Mathf.Approximately(volume,score.volume)){score.volume=volume;PlayerPrefs.SetFloat("Hyperland.Volume",volume);}
            if(Button(new Rect(x,y+96,200,36),"Back")){PlayerPrefs.Save();page=settingsBack;}
        }else if(page==Page.Pause){
            if(Button(new Rect(x,y,190,34),"Resume",true))page=Page.Play;
            if(Button(new Rect(x,y+40,190,34),"Restart"))LoadLevel(level);
            if(Button(new Rect(x,y+80,190,34),"Settings"))OpenSettings();
            if(Button(new Rect(x,y+120,190,34),"Main menu"))page=Page.Title;
        }else if(Button(new Rect(x,y,190,34),"Return to Hyperland")){score.UnPause();page=Page.Title;}
    }

    float Rail(Rect r,float value,float min,float max,bool active){
        Color old=GUI.color;GUI.color=Color.clear;
        float result=GUI.HorizontalSlider(r,value,min,max);GUI.color=old;
        float left=r.x+5,right=r.xMax-5,handle=Mathf.Lerp(left,right,Mathf.InverseLerp(min,max,value));
        TintRect(new Rect(left,r.center.y,right-left,1),new Color(.57f,.62f,.60f));
        if(min<0)TintRect(new Rect(r.center.x,r.center.y-3,1,7),Paper);
        TintRect(new Rect(left,r.center.y,handle-left,1.5f),active?Accent:new Color(.38f,.48f,.48f));
        TintRect(new Rect(handle-2,r.center.y-4,4,8),active?Accent:Paper);
        return result;
    }
    void QuitJourney(){
        PlayerPrefs.Save();score.Pause();page=Page.Closed;
#if !UNITY_WEBGL && !UNITY_EDITOR
        Application.Quit();
#endif
    }
}
