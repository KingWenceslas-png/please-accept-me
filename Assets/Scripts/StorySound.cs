using UnityEngine;

public sealed partial class Interview
{
    void Cue(AudioClip cue,float volume=1)
    {
        if(!muted)audioOut.PlayOneShot(cue,volume);
    }

    // Short foley cues use a repeatable noise source and a struck-tone envelope.
    void MakeStorySounds()
    {
        AudioClip Make(string title,float duration,System.Func<float,float,float> sample)
        {
            float[] wave=new float[(int)(44100*duration)];
            var rng=new System.Random(704);
            for(int i=0;i<wave.Length;i++){
                float t=i/44100f;
                wave[i]=Mathf.Clamp(sample(t,(float)rng.NextDouble()-.5f),-.55f,.55f)
                    *Mathf.Clamp01((duration-t)*40);
            }
            var clip=AudioClip.Create(title,wave.Length,1,44100,false);
            clip.SetData(wave,0);
            return clip;
        }
        float Tone(float hz,float time)=>Mathf.Sin(2*Mathf.PI*hz*time);
        float Ring(float hz,float time)=>time<0?0:.16f*Tone(hz,time)*Mathf.Exp(-5*time);
        elevator=Make("Seventh floor",1.3f,(t,n)=>Ring(831,t)+Ring(622,t-.29f));
        morning=Make("Alarm",1.1f,(t,n)=>Ring(1120,t)+Ring(1120,t-.17f)+Ring(1120,t-.34f));
        knock=Make("Office door",.87f,(t,n)=>{
            float local=Mathf.Repeat(t,.286f);
            return (.33f*Tone(146,local)+.21f*Tone(230,local)+.26f*n)*Mathf.Exp(-31*local);
        });
        printing=Make("Toner",1.38f,(t,n)=>.09f*Tone(128+12*Tone(1.5f,t),t)+.19f*n*Mathf.Abs(Tone(4,t)));
        footsteps=Make("Tile floor",1.44f,(t,n)=>{
            float local=Mathf.Repeat(t,.24f);
            return (.17f*Tone(91,local)+.27f*n)*Mathf.Exp(-24*local);
        });
        paperRustle=Make("Fold",.51f,(t,n)=>.18f*n*Mathf.Abs(Tone(2,t))*Mathf.Exp(-2*t));
    }
}
