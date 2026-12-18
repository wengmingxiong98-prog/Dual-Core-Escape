using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using Part=DualCore.FactoryArt.Part;

namespace DualCore
{
    [DefaultExecutionOrder(270)]
    public sealed class SceneLighting : MonoBehaviour
    {
        const float Pitch=13.5f;
        readonly Color[] factory={new Color(1,.71f,.41f),new Color(.24f,1,.86f),
            new Color(1,.47f,.2f),new Color(.42f,.78f,1),new Color(1,.76f,.45f),new Color(.56f,.74f,1)};
        readonly Color[] energy={new Color(1,.68f,.34f),new Color(.78f,.49f,1),
            new Color(.25f,.92f,1),new Color(1,.48f,.22f)};
        readonly float[] bounds={34,52,85,104,138},reactor={34,83,119};
        readonly RaycastHit2D[] hits=new RaycastHit2D[16];
        readonly ContactFilter2D filter=new ContactFilter2D{useTriggers=false};
        readonly List<System.Action<Vector3>> render=new List<System.Action<Vector3>>();
        Sprite bloom,shaft;
        FactoryArt art;
        Camera eye;
        bool second;
        Transform focus;
        Color ambient;
        float street;
        static Color Fade(Color c,float a){c.a=a;return c;}
        static Vector3 At(float x,float y)=>new Vector3(x,y,0);
        static void Scale(Transform tr,float w,float h)=>tr.localScale=new Vector3(w,h,1);
        Transform Group(string label){
            var tr=new GameObject(label).transform;
            tr.SetParent(transform,false);
            return tr;
        }
        SpriteRenderer Glow(Transform parent,Sprite shape,float x,float y,float w,float h,int order){
            var tr=new GameObject("Falloff").transform;
            tr.SetParent(parent,false);
            tr.localPosition=At(x,y);
            Scale(tr,w,h);
            return Art.AddSprite(tr.gameObject,shape,Color.clear,order);
        }
        Color Palette(float x){
            var swatch=second?energy:factory;
            var edges=second?reactor:bounds;
            for(int i=0;i<edges.Length;i++){
                float d=x-edges[i];
                if(d<4)return Color.Lerp(swatch[i],swatch[i+1],SmoothStep(0,1,(d+4)/8));
            }
            return swatch[swatch.Length-1];
        }
        public void Build(Sprite soft,Sprite cone){
            bloom=soft;shaft=cone;
            eye=Camera.main;second=LevelBuilder.Second;
            art=GetComponent<FactoryArt>();
            var fog=Glow(transform,bloom,0,0,1,1,-87);
            render.Add(p=>{
                fog.transform.position=At(p.x,p.y-3.2f);
                Scale(fog.transform,eye.orthographicSize*eye.aspect*4.6f,eye.orthographicSize*2.3f);
                fog.color=Fade(Color.Lerp(ambient,new Color(.16f,.21f,.33f),.78f),.27f);
            });
            for(int i=0;i<5;i++){
                Structure(i);
                Pendant(i);
                Rail(i);
            }
            var hero=GetComponentInChildren<PlayerController>();
            if(hero)focus=hero.transform;
            if(hero)Actor(hero.transform,hero.transform.Find("Visual").GetChild(0).GetComponent<SpriteRenderer>(),hero);
            foreach(var npc in GetComponentsInChildren<NPC>())
                Actor(npc.transform,npc.visual.GetComponentInChildren<SpriteRenderer>(),null);
        }
        void Structure(int i){
            var bay=Group("Service gantry");
            var dark=new Color(.16f,.21f,.32f,.64f);
            var post=art.Place(bay,Part.Pipe,0,0,19,1.02f,-81);
            post.transform.localRotation=Quaternion.Euler(0,0,90);
            post.color=dark;
            for(int k=-1;k<=1;k+=2){
                var brace=art.Place(bay,Part.Deck,k*1.55f,4.4f,4.95f,.38f,-82);
                brace.transform.localRotation=Quaternion.Euler(0,0,45*k);
                brace.color=dark;
            }
            art.Place(bay,Part.Grate,0,6.2f,10.5f,.53f,-80).color=dark;
            // A slack lead spans one bay. Both ends meet the next truss at the same elevation.
            var wires=new Transform[2];
            for(int wire=0;wire<2;wire++){
                wires[wire]=Group("Cable span");
                wires[wire].SetParent(bay,false);
                wires[wire].localPosition=At(0,6.65f);
                Vector2 End(float u)=>new Vector2(u*16,-(1.65f+wire*.68f)*4*u*(1-u));
                for(int j=0;j<14;j++){
                    var a=End(j/14f);
                    var b=End((j+1)/14f);
                    var span=b-a;
                    var cord=Art.Quad("Suspended line",wires[wire],(a+b)*.5f,new Vector2(span.magnitude+.015f,wire==0?.063f:.033f),
                        new Color(.024f,.044f,.082f,.83f),-83);
                    cord.transform.localRotation=Quaternion.Euler(0,0,Atan2(span.y,span.x)*Rad2Deg);
                }
            }
            Transform fan=null;
            if(i%2==0){
                float fx=3.3f,fy=2.35f;
                var mount=new Color(.24f,.31f,.42f,.9f);
                for(int side=-1;side<=1;side+=2){
                    float anchor=fx+side*.94f;
                    var strut=art.Place(bay,Part.Deck,anchor,4.8f,2.6f,.22f,-79);
                    strut.transform.localRotation=Quaternion.Euler(0,0,90);
                    strut.color=mount;
                    art.Place(bay,Part.Deck,1.66f,fy+side*.86f,3.4f,.31f,-79).color=mount;
                }
                art.Place(bay,Part.Casing,fx,fy,3.3f,3.3f,-78).color=new Color(.35f,.42f,.54f,.8f);
                var rotor=art.Place(bay,Part.Rotor,fx,fy,2.02f,2.02f,-77);
                rotor.color=new Color(.34f,.41f,.52f,.74f);
                fan=rotor.transform;
            }
            var beacon=Glow(bay,bloom,0,2.4f,2.5f,2.5f,-75);
            var slit=Art.Quad("Status",bay,At(0,2.4f),new Vector2(.34f,.065f),Color.white,-74);
            render.Add(p=>{
                float x=Repeat(i*16+5-p.x*.57f,80)-40;
                bay.position=At(p.x+x,p.y-Clamp((p.y-9)*.29f,-1.2f,1.2f));
                for(int j=0;j<2;j++)
                    Scale(wires[j],1,1+.043f*Sin(Time.time*(1.23f+j*.27f)+i*2+j));
                if(fan)fan.localRotation=Quaternion.Euler(0,0,Time.time*(i==2?37:-53));
                float a=street*(.76f+.2f*Sin(Time.time*1.8f+i));
                beacon.color=Fade(ambient,a*.44f);
                slit.color=Fade(ambient,a);
                bay.gameObject.SetActive(Journey.Quality>0 && street>.02f && x>-eye.aspect*eye.orthographicSize-16 && x<eye.aspect*eye.orthographicSize+6);
            });
        }
        void Rail(int i){
            var near=Group("Near guardrail");
            var steel=new Color(.065f,.095f,.16f,.96f);
            for(int k=0;k<3;k++){
                float x=(k-1)*2.9f;
                art.Place(near,Part.Deck,x,0,2.94f,.21f,4).color=steel;
                var post=art.Place(near,Part.Pipe,x,-.94f,2.1f,.38f,3);
                post.transform.localRotation=Quaternion.Euler(0,0,90);
                post.color=steel;
            }
            art.Place(near,Part.Pipe,0,-.97f,8.8f,.63f,4).color=steel;
            var metal=near.GetComponentsInChildren<SpriteRenderer>();
            var rim=Art.Quad("Edge",near,At(0,.09f),new Vector2(8.7f,.026f),Color.clear,5);
            render.Add(p=>{
                float x=Repeat(i*14+8-p.x*1.27f,70)-35;
                near.position=At(p.x+x,p.y-eye.orthographicSize+.77f+.16f*Sin(i*19+p.y*.45f));
                float fade=focus?SmoothStep(.08f,.87f,Clamp01((focus.position.y-near.position.y-.46f)/1.35f)):.87f;
                foreach(var piece in metal)piece.color=Fade(steel,fade);
                rim.color=Fade(ambient,.28f*fade);
                near.gameObject.SetActive(Journey.Quality==2 && Abs(x)<eye.aspect*eye.orthographicSize+5);
            });
        }
        static float LampX(float index)=>4.4f+index*Pitch;
        bool Floor(Vector2 start,float distance,out RaycastHit2D floor){
            int n=Physics2D.Raycast(start,Vector2.down,filter,hits,distance);
            for(int i=0;i<n;i++){
                var h=hits[i];
                if(h.fraction<=0 || h.normal.y<.52f || h.collider.TryGetComponent<PlayerController>(out _))continue;
                floor=h;return true;
            }
            floor=default;return false;
        }
        void Pendant(int i){
            var tr=Group("Work lamp");
            for(int k=-1;k<=1;k+=2)
                Art.Quad("Suspension",tr,At(k*.38f,2),new Vector2(.046f,4),new Color(.035f,.055f,.09f),-38);
            art.Place(tr,Part.Deck,0,.11f,1.54f,.33f,-37).color=new Color(.38f,.42f,.52f);
            var bulb=Art.Quad("Bulb",tr,At(0,-.07f),new Vector2(1.13f,.1f),Color.white,-35);
            var lamp=Glow(tr,bloom,0,0,5,2.9f,-33);
            var ray=Glow(tr,shaft,0,-5.5f,7,11,-36);
            var wash=Glow(tr,bloom,0,0,6.6f,1.08f,5);
            render.Add(p=>{
                float id=i+5*Round(((p.x-4.4f)/Pitch-i)/5);
                float x=LampX(id);
                bool visible=Abs(x-p.x)<eye.aspect*eye.orthographicSize+4 && x>=0 && (second || x<138);
                tr.gameObject.SetActive(visible);
                if(!visible)return;
                float y=p.y+eye.orthographicSize-2.07f+.47f*Sin(id*4.5f)-.6f*Sin(p.y*.32f);
                tr.position=At(x,y);
                Color hue=Palette(x);
                float power=.94f+.06f*Sin(Time.time*2+id);
                bulb.color=Color.Lerp(hue,Color.white,.59f);
                lamp.color=Fade(hue,.86f*power);
                ray.color=Fade(hue,.23f*power);
                wash.enabled=Floor(tr.position,12,out var ground);
                if(wash.enabled){
                    wash.transform.position=ground.point;
                    wash.transform.up=ground.normal;
                    float width=Min(7,ground.collider.bounds.size.x*1.45f);
                    Scale(wash.transform,width,.95f);
                    wash.color=Fade(hue,.46f*power);
                }
            });
        }
        void Actor(Transform actor,SpriteRenderer body,PlayerController player){
            var touch=Glow(transform,bloom,0,0,1,.2f,6);
            var shade=Glow(transform,bloom,0,0,1,.2f,5);
            var rim=Glow(body.transform,body.sprite,0,0,1,1,body.sortingOrder-1);
            var bounce=Glow(transform,bloom,0,0,2.45f,2.65f,-5);
            render.Add(p=>{
                Vector3 feet=actor.position-Vector3.up*(player?.55f:0);
                bool visible=body.enabled && body.gameObject.activeInHierarchy && Abs(feet.x-p.x)<eye.orthographicSize*eye.aspect+2
                    && Abs(feet.y-p.y)<eye.orthographicSize+2;
                rim.enabled=bounce.enabled=visible;
                touch.enabled=shade.enabled=false;
                if(!visible)return;
                float dx=feet.x-LampX(Round((feet.x-4.4f)/Pitch));
                float sky=second?0:SmoothStep(0,1,(feet.x-134)/8);
                float light=Lerp(Exp(-dx*dx*.105f),.73f,sky);
                // Cross-fade between the two nearest lamps, including the last indoor bay.
                float dir=Lerp(Sin(dx*2*PI/Pitch)*.88f,-.78f,sky);
                Color tint=Palette(feet.x);
                body.color=Color.Lerp(new Color(.82f,.88f,.98f),Color.white,light)
                    *Color.Lerp(Color.white,tint,.14f);
                rim.sprite=body.sprite;
                rim.flipX=body.flipX;
                rim.transform.position=body.transform.position+At(-dir*.045f,.026f);
                rim.color=Fade(Color.Lerp(tint,Color.white,.24f),.29f+light*.42f);
                bounce.transform.position=feet+At(-dir*.36f,.78f);
                bounce.color=Fade(tint,.14f+light*.23f);
                if(!Floor(feet+Vector3.up*.15f,4.65f,out var hit))return;
                float gap=Max(0,hit.distance-.15f);
                float weight=Clamp01(1-gap/4.5f);
                var platform=hit.collider.bounds;
                float span=Min(platform.size.x,1.88f+.66f*gap);
                float offset=Clamp(hit.point.x+dir*(.6f+gap*.24f),platform.min.x+.25f*span,platform.max.x-.25f*span)-hit.point.x;
                touch.enabled=shade.enabled=true;
                shade.transform.up=touch.transform.up=hit.normal;
                touch.transform.position=hit.point+hit.normal*.017f;
                shade.transform.position=hit.point+new Vector2(hit.normal.y,-hit.normal.x)*offset;
                Scale(touch.transform,player?1.25f:1.56f,.27f);
                Scale(shade.transform,span,.39f+.077f*gap);
                touch.color=Fade(Color.black,.97f*Exp(-gap*5));
                shade.color=Fade(new Color(.016f,.019f,.055f),(.72f+.21f*light)*weight);
            });
        }
        void LateUpdate(){
            if(!eye)return;
            var p=eye.transform.position;
            ambient=Palette(p.x);
            street=second?1:1-SmoothStep(0,1,(p.x-134)/8);
            foreach(var draw in render)draw(p);
        }
    }
}


