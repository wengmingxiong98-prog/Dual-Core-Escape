using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    public partial class SoundManager
    {
        readonly List<AudioClip> synthesized=new List<AudioClip>();
        readonly float[] levels=new float[10];
        readonly float[] settings={.61f,.55f,.84f};
        readonly string[] prefs={"DualCore.Music","DualCore.Room","DualCore.Effects"};
        readonly float[] warehouse={.2f,.35f,.51f,.31f,.55f,.14f};
        readonly float[] underground={.36f,.58f,.32f,.62f};
        readonly string[] boots={"boot0","boot1","boot2"},wood={"wood0","wood1","wood2"};
        AudioSource beat,room,wind,fan,water,magnet,motor;
        PlayerController hero;
        Elevator lift;
        GameManager gm;
        float distance,lastX,previewEnd;
        public void PreviewAir()=>previewEnd=Time.unscaledTime+1.35f;
        int step,second=-1;
        bool muted;
        public bool Muted=>muted;
        public float Setting(int index)=>settings[index];
        float Gain(int index)=>muted?0:settings[index]*settings[index];
        public void SetVolume(int index,float value){
            settings[index]=Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(prefs[index],settings[index]);
        }
        public void Mute(){
            muted=!muted;
            PlayerPrefs.SetInt("DualCore.Mute",muted?1:0);
        }
        void BuildMix(){
            gm=GetComponent<GameManager>();
            for(int i=0;i<settings.Length;i++)settings[i]=PlayerPrefs.GetFloat(prefs[i],settings[i]);
            muted=PlayerPrefs.GetInt("DualCore.Mute",0)!=0;
            foreach(var key in new[]{"factory","underground","pulse","room","draft","fan","flow","field",
                      "boot0","boot1","boot2","wood0","wood1","wood2","dash","lift","warn","jet","splash","valve","tick"}){
                var clip=Resources.Load<AudioClip>("DualCoreAudio/"+key);
                if(clip)clips[key]=clip;
                else Debug.LogWarning("Missing sound: "+key);
            }
            var custom=Resources.Load<AudioClip>("DualCoreAudio/bgm");
            clips["bgm"]=custom?custom:Get(LevelBuilder.Second?"underground":"factory");
            music=Loop("bgm");
            if(!custom)beat=Loop("pulse");
            room=Loop("room");wind=Loop("draft");
            if(LevelBuilder.Second){
                fan=Loop("fan");water=Loop("flow");magnet=Loop("field");
            }else motor=Loop("hum");
        }
        AudioSource Loop(string key){
            var voice=gameObject.AddComponent<AudioSource>();
            voice.playOnAwake=false;voice.loop=true;voice.volume=0;
            voice.clip=Get(key);
            return voice;
        }
        void Start(){
            hero=GetComponentInChildren<PlayerController>();
            lift=GetComponentInChildren<Elevator>();
            if(hero)lastX=hero.transform.position.x;
            double start=AudioSettings.dspTime+.16;
            foreach(var v in new[]{music,beat,wind,room,fan,water,magnet,motor})
                if(v && v.clip)v.PlayScheduled(start);
        }
        public static void Near(string key,Vector2 pos,float radius,float volume,float pitch=1){
            if(!I || !I.hero || HUD.Blocked || !I.Get(key))return;
            Vector2 delta=pos-(Vector2)I.hero.transform.position;
            float gain=Mathf.Clamp01(1-delta.magnitude/radius);
            if(gain<=0)return;
            var v=I.pool[I.poolIndex];
            Play(key,volume*Mathf.Sqrt(gain),pitch);
            v.panStereo=Mathf.Clamp(delta.x/radius,-.8f,.8f);
        }
        void Blend(AudioSource v,float level,float rate,float pan=0){
            if(!v)return;
            v.volume=muted || level==0 && v.volume<.0002f?0:
                Mathf.Lerp(v.volume,level,1-Mathf.Exp(-Time.unscaledDeltaTime*rate));
            v.panStereo=Mathf.Clamp(pan,-.74f,.74f);
        }
        void Steps(float x){
            float travel=Mathf.Abs(x-lastX);
            lastX=x;
            if(!hero.IsGrounded || travel>.65f || Mathf.Abs(GameInput.Horizontal)<.1f ||
               (gm.energy && gm.energy.Dashing)){distance=0;return;}
            distance+=travel;
            if(distance<1.32f)return;
            distance-=1.32f;
            var col=hero.GroundCollider;
            bool timber=col && (col.TryGetComponent<TiltPlank>(out _) ||
                col.TryGetComponent<PushBox>(out var box) && !box.heavy ||
                col.name=="Buoyant crates");
            int i=(step++)%3;
            Play(timber?wood[i]:boots[i],.49f,.95f+.1f*Mathf.Repeat(step*.618f,1));
        }
        void LateUpdate(){
            if(!gm || !hero)return;
            var e=gm.energy;
            int z=Mathf.Clamp(gm.Zone,0,e?3:5);
            bool talk=DialogueSystem.IsActive;
            bool active=!HUD.Blocked && !gm.Finished && !hero.IsDead;
            float x=hero.transform.position.x;
            float mix=Gain(0)*(gm.Finished?.22f:talk?.38f:HUD.Blocked?.59f:hero.IsDead?.41f:1);
            float bed=active?Gain(1)*(talk?.46f:1):(Time.unscaledTime<previewEnd?Gain(1):0);
            float urgency=e && e.Seconds>0?Mathf.Clamp01((11-e.Seconds)/1.5f):0;
            Blend(music,mix*(1-.19f*urgency),talk?10:4);
            float groove=e?underground[z]:warehouse[z];
            if(e && e.Started && e.Seconds>0)groove=.75f+urgency*.67f;
            Blend(beat,active?mix*groove:0,active?2.7f:9);
            float outside=!e?Mathf.InverseLerp(132,143,x):0;
            Blend(room,bed*(1-outside)*(.48f+.2f*groove),4);
            Blend(wind,bed*(.12f+outside*.73f+(!e && z==1?.28f:0)),4);
            if(e){
                float proximity=Mathf.Clamp01(1-Mathf.Abs(x-113.5f)/10);
                Blend(fan,bed*proximity*(e.works.RidingWind?1.04f:.66f),6,(113.5f-x)/11);
                float pool=Mathf.Clamp01(1-Mathf.Abs(x-104)/9);
                Blend(water,bed*pool*(e.works.Pumping?1.04f:.31f),7,(104-x)/10);
                Blend(magnet,active && e.works.Attracting?Gain(2)*.43f:0,20);
                int remaining=Mathf.CeilToInt(e.Seconds);
                if(active && remaining>0 && remaining<=10 && remaining!=second)
                    Play("tick",remaining<=3?.89f:.56f,remaining<=3?1.25f:1);
                second=remaining;
            }else Blend(motor,lift && lift.Moving?bed*.91f:0,9);
            if(active && !talk)Steps(x);
            else{lastX=x;distance=0;}
            float fx=Gain(2);
            for(int i=0;i<pool.Length;i++)pool[i].volume=levels[i]*fx;
        }
    }
}
