using UnityEngine;
using System.Collections.Generic;

namespace DualCore
{
    // Runs after FactoryArt positions its parallax panoramas.
    [DefaultExecutionOrder(250)]
    public sealed class FactoryEffects : MonoBehaviour
    {
        static readonly Color Amber=new Color(1,.64f,.23f), Mint=new Color(.18f,1,.72f),
            Cyan=new Color(.27f,.87f,1), Red=new Color(1,.09f,.08f);
        readonly Color[] mood={Amber,Mint,new Color(1,.31f,.08f),Cyan,Amber,new Color(.65f,.82f,1)};
        Sprite soft,cone,ring;
        Camera cam;
        readonly List<System.Action<float>> updates=new List<System.Action<float>>();
        readonly RaycastHit2D[] hits=new RaycastHit2D[16];
        readonly SpriteRenderer[] motes=new SpriteRenderer[78];
        readonly SpriteRenderer[] mist=new SpriteRenderer[18];
        readonly SpriteRenderer[] pulses=new SpriteRenderer[14];
        readonly float[] ages=new float[14];
        int next;

        static Sprite Texture(int mode)
        {
            const int n=128;
            var t=new Texture2D(n,n,TextureFormat.RGBA32,true);
            t.wrapMode=TextureWrapMode.Clamp;
            var pixels=new Color32[n*n];
            for(int i=0;i<pixels.Length;i++){
                float x=(i%n+.5f)/n*2-1,v=(i/n+.5f)/n;
                float r=Mathf.Sqrt(x*x+(v*2-1)*(v*2-1));
                float a=Mathf.Pow(Mathf.Clamp01(1-r),2.3f);
                if(mode==1){
                    float d=Mathf.Abs(x)/(.13f+.87f*(1-v));
                    a=Mathf.SmoothStep(0,1,(1-d)*2)*Mathf.Pow(v,1.3f)*Mathf.Clamp01((1-v)*22);
                    a*=.8f+.2f*Mathf.Sin(d*21);
                }
                if(mode==2)a=Mathf.Clamp01(1-Mathf.Abs(r-.88f)*16);
                pixels[i]=new Color(1,1,1,a);
            }
            t.SetPixels32(pixels);t.Apply(true,true);
            return Sprite.Create(t,new Rect(0,0,n,n),Vector2.one*.5f,n,0,SpriteMeshType.FullRect);
        }
        static Color Tint(Color c,float a){c.a=a;return c;}
        static void Size(SpriteRenderer s,float w,float h){s.transform.localScale=new Vector3(w,h,1);}
        SpriteRenderer Light(Transform parent,float x,float y,float w,float h,Color c,int order,Sprite shape=null)
        {
            var go=new GameObject("Light FX");
            go.transform.SetParent(parent,false);
            go.transform.localPosition=new Vector3(x,y,0);
            var sr=Art.AddSprite(go,shape?shape:soft,c,order);
            Size(sr,w,h);
            return sr;
        }
        public void Pulse(Vector3 position,Color c)
        {
            int i=next++%pulses.Length;
            if(!pulses[i])return;
            ages[i]=.48f;
            pulses[i].transform.position=position;
            pulses[i].color=c;
            pulses[i].enabled=true;
        }
        void Start()
        {
            cam=Camera.main;
            soft=Texture(0);cone=Texture(1);ring=Texture(2);
            for(int i=0;i<pulses.Length;i++){
                pulses[i]=Light(transform,0,0,0,0,Cyan,14,ring);
                pulses[i].enabled=false;
            }
            for(int i=0;i<motes.Length;i++)motes[i]=Light(transform,0,0,1,1,Amber,-14);
            for(int i=0;i<mist.Length;i++)mist[i]=Light(transform,0,0,1,1,Mint,-28);
            if(LevelBuilder.Second){
                Shaft(0,.22f,.22f,Amber,5);Shaft(0,.52f,.37f,Amber,-7);
                Shaft(1,.5f,.12f,new Color(.77f,.26f,1),0);
                Shaft(2,.5f,.35f,Red,0);
            }else{
            Shaft(0,.38f,.23f,Amber,0);
            Shaft(0,.80f,.40f,Amber,-8);
            Shaft(1,.48f,.04f,Mint,10);
            Shaft(2,.72f,.28f,mood[2],-12);
            Shaft(3,.54f,.38f,Cyan,0);
            Shaft(4,.40f,.29f,Amber,-16);
            Shaft(4,.93f,.16f,Amber,0);
            Shaft(5,.864f,.16f,mood[5],-24);
            }
            foreach(var p in GetComponentsInChildren<Pickup>())PickupLight(p);
            foreach(var cp in GetComponentsInChildren<Checkpoint>())Lamp(cp.lamp);
            foreach(var plate in GetComponentsInChildren<PressurePlate>()){
                Lamp(plate.lamp);
                var strip=Light(plate.transform,0,.16f,3.8f,.85f,Amber,4);
                updates.Add(t=>strip.color=Tint(plate.Pressed?Mint:Amber,.43f+.12f*Mathf.Sin(t*4)));
                plate.Changed+=on=>{if(on)Pulse(plate.transform.position+Vector3.up*.26f,Mint);};
            }
            foreach(var e in GetComponentsInChildren<Elevator>()){
                foreach(var l in e.lamps)Lamp(l);
                var wash=Light(e.transform,0,1.2f,3,2.6f,Mint,-1,cone);
                bool moving=false;
                updates.Add(t=>{
                    wash.color=Tint(e.Powered?Mint:Red,e.Moving?.54f+.16f*Mathf.Sin(8*t):.2f);
                    if(moving!=e.Moving)Pulse(e.transform.position+Vector3.up*.2f,Cyan);
                    moving=e.Moving;
                });
            }
            foreach(var g in GetComponentsInChildren<LaserGate>())Laser(g);
            foreach(var door in GetComponentsInChildren<SlidingDoor>())DoorSignal(door);
            foreach(var vent in GetComponentsInChildren<SteamVent>())vent.Soft=soft;
            if(LevelBuilder.Second){
                Drip(101.2f,6.5f,()=>GameManager.I.energy.works.SurfaceY);
                Drip(107.35f,7.8f,()=>GameManager.I.energy.works.SurfaceY);
            }
            foreach(var pad in GetComponentsInChildren<Trampoline>()){
                var pool=Light(pad.transform,0,.27f,3.8f,1.3f,Mint,5);
                updates.Add(t=>pool.color=Tint(Mint,.55f+.18f*Mathf.Sin(5*t)));
            }
            foreach(var box in GetComponentsInChildren<PushBox>()){
                var collider=box.GetComponent<BoxCollider2D>();
                Shadow(collider);
                Dust(box,collider);
            }
            gameObject.AddComponent<SceneLighting>().Build(soft,cone);
            foreach(var door in GetComponentsInChildren<EscapeDoor>()){
                var glow=Light(door.transform,0,3,3,2,Mint,-2);
                updates.Add(t=>glow.color=Tint(Mint,.48f+.18f*Mathf.Sin(t*3)));
            }
        }
        void DoorSignal(SlidingDoor door)
        {
            var size=door.GetComponent<BoxCollider2D>().size;
            var origin=door.transform.position;
            float y=origin.y+size.y*.5f;
            var casing=GetComponent<FactoryArt>().Place(transform,FactoryArt.Part.Deck,origin.x,y,size.x+.64f,.45f,3);
            casing.color=new Color(.54f,.6f,.7f);
            var bar=Art.Quad("Safety light",transform,new Vector2(origin.x,y),new Vector2(size.x,.11f),Red,4);
            var glow=Light(transform,origin.x,y,3.1f,1.4f,Red,5);
            var timer=Art.Quad("Gate time",transform,new Vector2(origin.x,y+.38f),new Vector2(1.48f,.09f),Amber,5);
            var run=GetComponent<EnergyRun>();
            bool timed=run && run.gate==door;
            updates.Add(t=>{
                float height=door.transform.position.y-origin.y;
                bool count=timed && !run.Passed && run.GateTime>0;
                timer.enabled=count;
                if(count)timer.size=new Vector2(1.48f*run.GateTime/5,.09f);
                bool alert=(count && run.GateTime<1.25f) || (height>.015f && height<size.y);
                Color c=alert?Color.Lerp(Amber,Red,.5f+.5f*Mathf.Sin(t*19)):height>=size.y?Mint:Red;
                bar.color=c;
                glow.color=Tint(c,alert?.96f:.7f);
            });
        }
        void Drip(float x,float y,System.Func<float> surface)
        {
            var pipe=GetComponent<FactoryArt>().Place(transform,FactoryArt.Part.Pipe,x,y+5,10,.26f,-12);
            pipe.transform.localRotation=Quaternion.Euler(0,0,90);
            pipe.color=new Color(.52f,.6f,.76f);
            GetComponent<FactoryArt>().Place(transform,FactoryArt.Part.Deck,x,y+.07f,.41f,.17f,-11);
            var drop=Light(transform,x,y,.105f,.21f,Tint(Cyan,.87f),5,Art.Circle);
            var ripple=Light(transform,x,y,.5f,.12f,Cyan,9,ring);
            updates.Add(t=>{
                float phase=Mathf.Repeat(t+x,1.92f);
                float floor=surface();
                float impact=Mathf.Sqrt(Mathf.Max(0,y-floor)/8);
                drop.enabled=phase<impact;
                drop.transform.position=new Vector3(x,y-8*phase*phase);
                float f=Mathf.Clamp01((phase-impact)/.45f);
                ripple.enabled=f>0 && f<1;
                ripple.transform.position=new Vector3(x,floor);
                ripple.color=Tint(Color.white,.81f*(1-f));
                Size(ripple,.16f+f*.95f,.045f+f*.17f);
            });
        }
        void Shaft(int index,float u,float v,Color color,float tilt)
        {
            var bg=transform.Find("Panorama "+(index+1)).GetComponent<SpriteRenderer>();
            var ray=Light(transform,0,0,index==5?10:6,13,color,-46,cone);
            var halo=Light(transform,0,0,5,4,color,-45);
            updates.Add(t=>{
                halo.enabled=ray.enabled=bg.enabled;
                if(!bg.enabled)return;
                var b=bg.bounds;
                var source=new Vector3(b.min.x+b.size.x*u,b.max.y-b.size.y*v,0);
                halo.transform.position=source;
                ray.transform.rotation=Quaternion.Euler(0,0,tilt+1.8f*Mathf.Sin(t*.57f+u*6));
                ray.transform.position=source-ray.transform.up*6.5f;
                float power=bg.color.a*(.9f+.08f*Mathf.Sin(t*2+u*18)+.02f*Mathf.Sin(t*11));
                halo.color=Tint(color,.61f*power);
                ray.color=Tint(color,(index==5?.17f:.31f)*power);
            });
        }
        void PickupLight(Pickup p)
        {
            var glow=Light(p.transform,0,0,2,2,Color.white,5);
            var color=Pickup.ColorOf(p.kind);
            updates.Add(t=>{if(p)glow.color=Tint(color,.53f+.21f*Mathf.Sin(t*4+p.transform.position.x));});
        }
        void Lamp(SpriteRenderer lamp)
        {
            var glow=Light(transform,0,0,1.8f,1.8f,Color.white,5);
            updates.Add(t=>{
                glow.transform.position=lamp.transform.position;
                glow.color=Tint(lamp.color,.72f+.15f*Mathf.Sin(t*4));
            });
        }
        void Laser(LaserGate g)
        {
            var bloom=Light(g.transform,0,0,1.9f,g.height*1.85f,Red,3);
            var top=Light(g.transform,0,g.height*.5f-.16f,2,1.5f,Red,4);
            var bottom=Light(g.transform,0,-g.height*.5f+.16f,2,1.5f,Red,4);
            bool wasOn=false;
            updates.Add(t=>{
                bool on=g.hurt.enabled;
                bool warn=!on && g.beam.size.x>.045f;
                top.color=bottom.color=on?Red:warn?Tint(Amber,.48f+g.beam.color.a):Color.clear;
                bloom.color=on?Tint(Red,.74f+.09f*Mathf.Sin(t*32)):Color.clear;
                if(on && !wasOn)Pulse(bottom.transform.position,Red);
                wasOn=on;
            });
        }
        void Dust(PushBox box,BoxCollider2D shape)
        {
            var rb=box.GetComponent<Rigidbody2D>();
            var clouds=new SpriteRenderer[6];
            var origins=new Vector3[clouds.Length];
            var life=new float[clouds.Length];
            for(int i=0;i<clouds.Length;i++){
                clouds[i]=Light(transform,0,0,1,1,Color.clear,4);
                clouds[i].enabled=false;
            }
            float lastY=0,cooldown=0;
            int cursor=0;
            updates.Add(t=>{
                if(Time.deltaTime<=0)return;
                Vector2 velocity=rb.Vel();
                var b=shape.bounds;
                bool landed=lastY < -3 && Mathf.Abs(velocity.y)<.2f;
                lastY=velocity.y;
                cooldown-=Time.deltaTime;
                bool dragging=Mathf.Abs(velocity.x)>.2f && Mathf.Abs(velocity.y)<.15f && cooldown<=0;
                if(landed || dragging){
                    cooldown=.08f;
                    for(int j=0;j<(landed?6:1);j++){
                        int slot=cursor++%6;
                        float side=landed?(j%2==0?1:-1):-Mathf.Sign(velocity.x);
                        origins[slot]=new Vector3(b.center.x+side*b.extents.x,b.min.y+.04f,side);
                        life[slot]=.42f;
                    }
                }
                for(int j=0;j<clouds.Length;j++){
                    if(life[j]<=0)continue;
                    float f=1-Mathf.Clamp01((life[j]-=Time.deltaTime)/.42f);
                    var cloud=clouds[j];
                    cloud.enabled=f<1;
                    cloud.transform.position=new Vector3(origins[j].x+origins[j].z*f*(.24f+.1f*j),
                        origins[j].y+f*(.22f+.08f*(j%3)),0);
                    Size(cloud,.36f+f,.22f+.6f*f);
                    cloud.color=Tint(new Color(.94f,.83f,.68f),.58f*(1-f));
                }
            });
        }
        void Shadow(BoxCollider2D box)
        {
            var shade=Light(transform,0,0,1,.2f,Color.black,2);
            var filter=new ContactFilter2D{useTriggers=false};
            updates.Add(t=>{
                var bounds=box.bounds;
                var foot=new Vector2(bounds.center.x,bounds.min.y+.12f);
                shade.enabled=false;
                if(Mathf.Abs(foot.x-cam.transform.position.x)>cam.aspect*cam.orthographicSize+2)return;
                int count=Physics2D.Raycast(foot,Vector2.down,filter,hits,3.2f);
                for(int i=0;i<count;i++){
                    var hit=hits[i];
                    if(hit.collider==box || hit.normal.y<.35f || hit.collider.GetComponent<PlayerController>())continue;
                    shade.enabled=true;
                    float weight=1-hit.distance/3.2f;
                    shade.transform.position=hit.point+Vector2.up*.018f;
                    shade.transform.up=hit.normal;
                    Size(shade,bounds.size.x*1.85f+.55f,.32f+.18f*(1-weight));
                    shade.color=Tint(Color.black,weight);
                    break;
                }
            });
        }
        void LateUpdate()
        {
            if(!cam || !soft)return;
            float t=Time.time;
            foreach(var update in updates)update(t);
            for(int i=0;i<pulses.Length;i++){
                if(!pulses[i].enabled)continue;
                float f=Mathf.Clamp01((ages[i]-=Time.deltaTime)/.48f);
                float radius=.25f+1.9f*(1-f*f);
                Size(pulses[i],radius,radius*.65f);
                pulses[i].color=Tint(pulses[i].color,.9f*f);
                pulses[i].enabled=f>0;
            }
            Atmosphere(t);
        }
        void Atmosphere(float t)
        {
            Vector3 eye=cam.transform.position;
            float w=cam.orthographicSize*cam.aspect*2+3,h=cam.orthographicSize*2+3;
            int zone=Mathf.Clamp(GameManager.I.Zone,0,5);
            Color c=LevelBuilder.Second ? (zone==0?Amber:zone==1?new Color(.76f,.49f,1):zone==2?Cyan:Red) : mood[zone];
            bool sparks=LevelBuilder.Second?zone==3:zone==2||zone==4, wind=zone==5;
            for(int i=0;i<motes.Length;i++){
                bool visible=i<(Journey.Quality==2?78:Journey.Quality==1?42:14);
                motes[i].enabled=visible;
                if(!visible)continue;
                float seed=i*17.319f;
                float rate=.6f+.4f*Mathf.Sin(seed);
                float x=Mathf.Repeat(seed+t*(wind?-3.1f:.18f)*rate+Mathf.Sin(t*.68f+seed)*.58f-eye.x*.65f,w)-w*.5f;
                float y=Mathf.Repeat(seed*6.21f+t*rate*(sparks?2.1f:zone==1?-1.4f:.36f)-eye.y*.7f,h)-h*.5f;
                var p=motes[i];
                p.transform.position=new Vector3(eye.x+x,eye.y+y,0);
                float size=.065f+.11f*rate;
                Size(p,wind?size*2:size,sparks?size*1.85f:wind?size*.56f:size);
                p.color=Tint(Color.Lerp(c,Color.white,rate*.7f),.56f+.4f*Mathf.Sin(seed+t*2));
            }
            for(int i=0;i<mist.Length;i++){
                var puff=mist[i];
                puff.enabled=(zone==1||zone==2||zone==4) && (Journey.Quality==2 || Journey.Quality==1 && i%2==0);
                if(!puff.enabled)continue;
                float f=Mathf.Repeat(t*.22f+(i%9)/9f,1);
                float x=(i<9?-1:1)*w*.29f+Mathf.Sin(t*.8f+f*6)*f;
                puff.transform.position=new Vector3(eye.x+x,eye.y-6+f*11,0);
                Size(puff,1+6*f,2+5*f);
                puff.color=Tint(Color.Lerp(c,Color.white,.65f),.19f*Mathf.Sin(Mathf.PI*f));
            }
        }
        void OnDestroy()
        {
            foreach(var s in new[]{soft,cone,ring})if(s){Destroy(s.texture);Destroy(s);}
        }
    }
}
