using UnityEngine;

public sealed partial class HyperlandGame
{
    AudioSource score;


    AudioSource turning, steps;
    AudioClip stoneStep, ivoryStep, brassStep, glassStep;
    float turnGain;
    bool alternateStep;

    void StartEffects()
    {
        turning=gameObject.AddComponent<AudioSource>();
        turning.playOnAwake=false;
        turning.loop=true;
        turning.clip=Resources.Load<AudioClip>("Foley/Turning");
        steps=gameObject.AddComponent<AudioSource>();
        steps.playOnAwake=false;
        stoneStep=Resources.Load<AudioClip>("Foley/Stone");
        ivoryStep=Resources.Load<AudioClip>("Foley/Ivory");
        brassStep=Resources.Load<AudioClip>("Foley/Brass");
        glassStep=Resources.Load<AudioClip>("Foley/Glass");
    }

    void SoundSlice(Vector3 angleDelta,float wDelta,float dt)
    {
        float rotation=angleDelta.magnitude/32f;
        float travel=Mathf.Abs(wDelta)/1.6f;
        float speed=Mathf.Clamp01((rotation+travel)/Mathf.Max(.001f,dt));
        turnGain=Mathf.MoveTowards(turnGain,speed,dt*(speed>turnGain?5:3.5f));
        turning.volume=turnGain*.34f*score.volume;
        if(speed>0){
            float translation=travel/(travel+rotation);
            turning.pitch=Mathf.Lerp(turning.pitch,.96f+.12f*speed-.27f*translation,1-Mathf.Exp(-9*dt));
        }
        if(turnGain>0 && !turning.isPlaying)turning.Play();
        if(turnGain==0 && turning.isPlaying)turning.Stop();
    }

    void SoundFootfall()
    {
        foreach(var section in solids){
            if(!section.Solid.Column(frame,feet,out _,out float top) || Mathf.Abs(top-feet.y)>.002f)continue;
            var material=section.SurfaceMaterial;
            var clip=material==glass?glassStep:material==gold?brassStep:material==ivory?ivoryStep:stoneStep;
            alternateStep=!alternateStep;
            steps.pitch=alternateStep?.96f:1.04f;
            steps.volume=score.volume;
            steps.PlayOneShot(clip,.14f);
            break;
        }
    }

    void StartScore()
    {
        if(!lens.GetComponent<AudioListener>())lens.gameObject.AddComponent<AudioListener>();
        score=gameObject.AddComponent<AudioSource>();
        score.playOnAwake=false;
        score.clip=Resources.Load<AudioClip>("ObservatoryNocturne");
        score.loop=true;
        score.spatialBlend=0;
        score.volume=PlayerPrefs.GetFloat("Hyperland.Volume",.45f);
        score.mute=PlayerPrefs.GetInt("Hyperland.MusicMuted",0)!=0;
        score.Play();
        StartEffects();
    }

    void ToggleScore()
    {
        score.mute=!score.mute;
        PlayerPrefs.SetInt("Hyperland.MusicMuted",score.mute?1:0);
        PlayerPrefs.Save();
    }

}
