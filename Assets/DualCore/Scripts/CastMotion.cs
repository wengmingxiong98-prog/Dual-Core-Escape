using UnityEngine;

namespace DualCore
{
    public sealed class CastMotion
    {
        readonly SpriteRenderer body, core;
        readonly Sprite[] frames;
        readonly Vector2[] lights = new Vector2[12];
        readonly Sprite open, blink;
        readonly float phase;
        float step, grip, rest, landing;
        float effort, pushStep, reach;
        readonly Sprite[] pushes = new Sprite[6];
        readonly Vector3 neutral;
        bool airborne, running, hardLanding;
        float launch, brake, pushFacing;
        readonly Sprite[] action=new Sprite[9];
        readonly Vector2[] actionLights=new Vector2[9];
        readonly Vector2[] hands=new Vector2[3];
        float windClock,magnetClock;
        public Vector3 Palm{get;private set;}
        readonly Sprite[] sprint;
        readonly Vector2[] sprintLights = new Vector2[12];

        // Coordinates measured from the top left of the drawn atlas.
        static Sprite Cut(Texture2D sheet, int x, int top, int w, int h, int cx, int cy, int ppu)
        {
            return Sprite.Create(sheet, new Rect(x, sheet.height-top-h,w,h),
                new Vector2((cx-x)/(float)w, (top+h-cy)/(float)h), ppu, 0, SpriteMeshType.FullRect);
        }

        public CastMotion(SpriteRenderer renderer, SpriteRenderer light)
        {
            body=renderer;
            core=light;
            var sheet=Resources.Load<Texture2D>("Motion/NovaMotion");
            neutral=body.transform.localPosition;
            var push=Resources.Load<Texture2D>("Motion/NovaPush");
            int[] palms={387,960,1442,460,949,1477};
            int[] soles={486,480,480,998,998,998};
            for(int i=0;i<6;i++)
                pushes[i]=Cut(push,i%3*512,i/3*512,512,512,palms[i],soles[i],398);
            // Feet share a baseline. Anchor the jump around the hips instead.
            var run=Resources.Load<Texture2D>("Motion/NovaSprint");
            sprint=new Sprite[12];
            int[] centers={177,538,913,1272,185,546,906,1269,179,548,905,1257};
            int[] bottom={309,310,310,310,632,632,632,632,1019,1018,978,1018};
            int[] cuts={0,350,721,1075,1448};
            int[] edges={0,325,648,1086};
            int[] lightX={219,582,943,1309,226,0,945,0,0,560,935,1280};
            int[] lightY={151,150,150,145,471,0,473,0,0,838,782,920};
            for(int i=0;i<12;i++){
                int col=i%4,row=i/4;
                int left=cuts[col],top=edges[row];
                sprint[i]=Cut(run,left,top,cuts[col+1]-left,edges[row+1]-top,centers[i],bottom[i],250);
                if(lightX[i]!=0)sprintLights[i]=new Vector2(lightX[i]-centers[i],bottom[i]-lightY[i])/250f;
            }
            var extra=Resources.Load<Texture2D>("Motion/NovaAction");
            // Dash and glove frames share a sole line. Wind frames pivot at the belt.
            int[] ax={185,621,1058,230,647,1066,203,587,1048};
            int[] ay={366,324,366,658,646,632,1216,1213,1214};
            int[] cx={240,688,1096,261,681,1098,221,614,1056};
            int[] cy={244,246,231,623,612,593,1055,1073,1029};
            int[] px={345,751,1107},py={1007,1114,996};
            for(int i=0;i<9;i++){
                int x=i%3*418,y=i/3*418;
                action[i]=Cut(extra,x,y,418,418,ax[i],ay[i],304);
                actionLights[i]=new Vector2(cx[i]-ax[i],ay[i]-cy[i])/304;
                if(i>=6)hands[i-6]=new Vector2(px[i-6]-ax[i],ay[i]-py[i-6])/304;
            }
            frames=new Sprite[16];
            int[] xs={181,498,809,1122,171,485,796,1108,164,489,800,1096,166,472,791,1101};
            int[] ys={158,157,157,158,467,469,467,469,774,761,753,774,1085,1085,1085,1085};
            int[] rows={0,301,604,916,1254};
            int[] cols={0,315,630,945,1254};
            int[] lx={203,520,829,1135,195,508,819,1134,185,512,804,1105};
            int[] ly={127,121,124,132,442,435,441,438,797,736,741,804};
            for(int i=0;i<16;i++){
                int c=i%4, r=i/4;
                frames[i]=Cut(sheet,cols[c],rows[r],cols[c+1]-cols[c],rows[r+1]-rows[r],xs[i],ys[i],230);
                if(i<12) lights[i]=new Vector2(lx[i]-xs[i],ys[i]-ly[i])/230f;
            }
        }

        public void Reset()
        {
            windClock=magnetClock=0;
            running=airborne=false;
            step=grip=rest=landing=launch=brake=effort=pushStep=0;
            body.flipX=false;
            body.sprite=frames[0];
            body.transform.localPosition=neutral;
        }

        public void ActionPose(float dash,bool wind,bool magnet,float dt)
        {
            windClock=wind?windClock+dt:0;
            magnetClock=magnet?magnetClock+dt:0;
            Palm=body.transform.parent.TransformPoint(new Vector3(.28f,.05f,0));
            if(dash<=0 && !wind && !magnet)return;
            int index;
            Vector3 origin=Vector3.down*.55f;
            if(dash>0){
                index=dash>.119f?0:dash>.046f?1:2;
                if(index==1)origin.y+=.15f;
            }else if(wind){
                int cycle=(int)(windClock*9)%4;
                index=3+(cycle==3?1:cycle);
                origin=Vector3.up*(.025f*Mathf.Sin(windClock*11));
            }else{
                index=magnetClock<.095f?6:Mathf.Repeat(magnetClock-.095f,.54f)<.37f?7:8;
            }
            body.sprite=action[index];
            body.flipX=false;
            body.transform.localPosition=origin;
            core.enabled=true;
            core.transform.localPosition=origin+(Vector3)actionLights[index];
            if(index>=6)Palm=body.transform.parent.TransformPoint(origin+(Vector3)hands[index-6]);
        }

        void Sprint(int index)
        {
            body.sprite=sprint[index];
            body.flipX=false;
            body.transform.localPosition=Vector3.down*.55f;
            core.enabled=sprintLights[index]!=Vector2.zero;
            if(core.enabled)core.transform.localPosition=body.transform.localPosition+(Vector3)sprintLights[index];
        }

        public void Move(Vector2 velocity,bool grounded,bool climbing,float dt,float distance,float boxSpeed,
            float input,float facing,float impact,bool boosted)
        {
            bool turning=pushFacing!=facing;
            if(turning || (distance<=0 && Mathf.Abs(input)>.1f)) effort=pushStep=0;
            pushFacing=facing;
            if(grounded && !climbing && (distance>0 || effort>0))
            {
                running=false;
                launch=brake=0;
                int pose=0;
                float shake=0;
                if(distance>0){
                    reach=distance;
                    effort+=dt;
                    if(effort>=.09f){
                        if(boxSpeed<.06f){
                            pose=5;
                            shake=.012f*Mathf.Sin(effort*42);
                        }else{
                            pushStep=Mathf.Repeat(pushStep+boxSpeed*dt*2.6f,4);
                            pose=1+(int)pushStep;
                        }
                    }
                }else{
                    effort=Mathf.Min(effort,.09f)-dt;
                    reach=Mathf.Max(.24f,reach-dt*1.3f);
                }
                body.sprite=pushes[pose];
                body.flipX=false;
                body.transform.localPosition=new Vector3(reach,-.55f+shake,0);
                core.enabled=false;
                airborne=false;
                landing=0;
                return;
            }
            effort=pushStep=0;
            body.transform.localPosition=neutral;
            int frame;
            if(climbing || !grounded){
                running=false;
                launch=brake=landing=0;
                rest=0;
            }
            if(climbing){
                grip=Mathf.Repeat(grip+velocity.y*dt*2.5f,4);
                frame=12+(int)grip;
                airborne=false;
                landing=0;
            }else if(!grounded){
                airborne=true;
                if(boosted && velocity.y>1f){Sprint(10);return;}
                frame=velocity.y>3 ? 9 : velocity.y > -3 ? 10 : 11;
            }else{
                if(impact>5f){hardLanding=impact>14f;landing=Mathf.Lerp(.038f,.102f,Mathf.InverseLerp(5,21,impact));}
                bool moving=Mathf.Abs(input)>.1f && Mathf.Abs(velocity.x)>.18f;
                if(moving && turning){step=0;launch=0;}
                if(moving && !running){
                    step=0;
                    launch=airborne || turning || Mathf.Abs(velocity.x)>4 ? 0 : .046f;
                    brake=0;
                }
                if(!moving && running && Mathf.Abs(input)<.1f)brake=.115f;
                running=moving;
                airborne=false;
                if(landing>0){
                    landing-=dt;
                    if(hardLanding){Sprint(11);return;}
                    frame=8;
                }else if(moving){
                    rest=0;
                    if(launch>0){launch-=dt;Sprint(8);return;}
                    step=Mathf.Repeat(step+Mathf.Abs(velocity.x)*dt*2.65f,8);
                    Sprint((int)step);
                    return;
                }else if(brake>0){
                    brake-=dt;
                    Sprint(9);
                    return;
                }else{
                    rest=Mathf.Repeat(rest+dt,3.6f);
                    float breath=rest%1.8f;
                    frame=rest>2.65f && rest<2.77f ? 2 : breath<.55f ? 0 : breath<1.15f ? 1 : 3;
                }
            }
            body.sprite=frames[frame];
            body.flipX=frame>=14;
            core.enabled=frame<12 && frame!=5 && frame!=6 && frame!=7;
            if(core.enabled) core.transform.localPosition=body.transform.localPosition+(Vector3)lights[frame];
        }

        public CastMotion(SpriteRenderer renderer,float offset)
        {
            body=renderer;
            phase=offset;
            open=body.sprite;
            var sheet=Resources.Load<Texture2D>("Motion/CastBlink");
            if(open.name=="Mia"){
                blink=Cut(open.texture,610,0,644,1254,890,614,720);
                return;
            }
            blink=open.name.Split('_')[0] switch {
                "Torque"=>Cut(sheet,512,0,512,512,782,253,300),
                "Lin"=>Cut(sheet,1024,0,512,512,1255,253,300),
                "B07"=>Cut(sheet,0,512,512,512,266,758,300),
                "DispatchQ"=>Cut(sheet,512,512,454,512,768,758,300),
                "Zero"=>Cut(sheet,966,512,570,512,1269,758,300),
                _=>open
            };
        }

        public void Idle(float time)
        {
            float cycle=time+phase;
            body.sprite=Mathf.Repeat(cycle,3.1f+.17f*phase)<.125f ? blink : open;
            float inhale=Mathf.Sin(cycle*(2.1f+.09f*phase));
            var root=body.transform.parent;
            root.localScale=new Vector3(Mathf.Sign(root.localScale.x)*(1-.005f*inhale),1+.012f*inhale,1);
        }

        public void Dispose()
        {
            foreach(var sprite in action)if(sprite)Object.Destroy(sprite);
            if(sprint!=null) foreach(var sprite in sprint) Object.Destroy(sprite);
            if(frames!=null) foreach(var sprite in pushes) Object.Destroy(sprite);
            if(frames!=null) foreach(var frame in frames) Object.Destroy(frame);
            if(blink && blink!=open) Object.Destroy(blink);
            if(open && open.name=="Mia")Object.Destroy(open);
        }
    }
}
