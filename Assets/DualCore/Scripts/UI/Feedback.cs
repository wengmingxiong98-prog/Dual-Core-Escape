using UnityEngine;
using static UnityEngine.Mathf;

namespace DualCore
{
    public partial class HUD
    {
        public enum Skill { Jump, Push, Dash, Pull }
        static readonly string[] names={"Double Jump","Power Gloves","Dash Cell","Magnetic Gloves"};
        static readonly string[] tips={"Press Space again in the air","Walk into steel crates to push","Press Shift to dash through lasers","Hold F to pull steel crates"};
        static readonly Color[] tones={new Color(1,.72f,.22f),new Color(1,.45f,.2f),new Color(.25f,.86f,1),new Color(.78f,.55f,1)};
        Skill skill;
        float reveal=10,fade,phase;
        int stage;
        Vector2 origin;
        struct Ping {public Vector2 pos; public float age; public string text; public Color tint;}
        readonly Ping[] pings=new Ping[6];
        int nextPing;
        public static void Award(Skill k){
            if(!owner)return;
            owner.skill=k;
            owner.reveal=0;
        }
        public static void PingAt(Vector2 p,string text,Color color){
            if(!owner)return;
            owner.pings[owner.nextPing++%6]=new Ping{pos=p,text=text,tint=color};
        }
        public static void Transition(int step,Vector2 pos){
            if(!owner)return;
            owner.stage=step;
            owner.phase=0;
            owner.origin=pos;
            owner.reveal=10;
            if(step==1)System.Array.Clear(owner.pings,0,6);
        }
        void FeedbackTick(){
            if(page!=Page.Play)return;
            if(reveal<3){
                reveal+=Time.unscaledDeltaTime;
                Time.timeScale=Lerp(.38f,1,SmoothStep(0,1,(reveal-.12f)/.33f));
            }else if(stage==1 && Time.timeScale>0 && Time.timeScale<1)Time.timeScale=1;
            phase+=Time.deltaTime;
            if(stage==1)fade=SmoothStep(0,1,(phase-.14f)/.27f);
            if(stage==2)fade=1-SmoothStep(0,1,phase/.33f);
            if(stage==3){fade=0;if(phase>.35f)stage=0;}
            for(int i=0;i<pings.Length;i++)if(pings[i].text!=null && (pings[i].age+=Time.deltaTime)>1)pings[i].text=null;
        }
        void Spark(Vector2 p,float size,Color c){
            Panel(new Rect(p.x-size*1.6f,p.y-size*1.6f,size*3.2f,size*3.2f),new Color(c.r,c.g,c.b,c.a*.13f));
            Panel(new Rect(p.x-size*.5f,p.y-size*.5f,size,size),c);
        }
        void Ripple(Vector2 p,float t,Color c,bool reverse=false){
            if(t>=1)return;
            int count=Journey.Quality==0?24:48;
            float u=reverse?1-t:t;
            c.a=Clamp01((1-u)*3);
            for(int i=0;i<count;i++){
                float angle=i*2*PI/count+u*.55f;
                var dir=new Vector2(Cos(angle),Sin(angle));
                float dist=stage==0?32+96*(1-Pow(1-u,3)):12+u*(72+52*Sin(i*71f));
                Spark(p+dir*dist,(i%3==0?7:4)*(1-u*.6f),c);
            }
        }
        void DrawFeedback(float w,float h){
            if(Event.current.type!=EventType.Repaint || !CameraFollow.Instance)return;
            var cam=CameraFollow.Instance.GetComponent<Camera>();
            Vector2 Point(Vector2 world){
                var v=cam.WorldToViewportPoint(world);
                return new Vector2(v.x*w,(1-v.y)*h);
            }
            if(stage!=0){
                Panel(new Rect(0,0,w,h),new Color(.006f,.03f,.09f,fade*.9f));
                Vector2 p=Point(origin);
                p.y=Clamp(p.y,40,h-42);
                Ripple(p,phase/(stage==1?.45f:stage==2?.39f:.35f),Ice,stage==2);
                if(stage==2)Spark(p,5+15*Clamp01(phase/.4f),Color.white);
                return;
            }
            foreach(var pulse in pings){
                if(pulse.text==null)continue;
                float t=pulse.age;
                var p=Point(pulse.pos);
                p.y-=43+46*(1-Pow(1-t,3));
                Color c=pulse.tint;c.a=Clamp01((1-t)*4);
                float width=pulse.text.Length>5?160:65;
                var rect=new Rect(p.x-width/2,p.y,width,32);
                Panel(rect,new Color(.02f,.05f,.1f,c.a*.88f));
                Text(rect,pulse.text,17,c,true,TextAnchor.MiddleCenter);
            }
            if(reveal>=2.65f || DialogueSystem.IsActive)return;
            int k=(int)skill;
            Color tint=tones[k];
            Ripple(Point(CameraFollow.Instance.target.position),reveal/.72f,tint);
            float enter=SmoothStep(0,1,reveal/.18f)*SmoothStep(0,1,(2.65f-reveal)/.32f);
            float x=w/2-217,y=h+4-165*enter;
            Card(new Rect(x,y,434,94),tint);
            var icon=new Rect(x+19,y+17,60,60);
            Panel(icon,new Color(tint.r,tint.g,tint.b,.14f));
            Text(icon,k==0?"↑↑":k==1?"▶|":k==2?"»":"→←",k==2?40:24,tint,true,TextAnchor.MiddleCenter);
            Text(new Rect(x+96,y+6,320,20),"A B I L I T Y    U N L O C K E D",12,tint,true);
            Text(new Rect(x+95,y+24,320,37),names[k],24,Color.white,true);
            Text(new Rect(x+96,y+60,330,27),tips[k],16,Mist);
            Panel(new Rect(x+4,y+91,430*(1-reveal/2.65f),3),tint);
        }
    }
}
