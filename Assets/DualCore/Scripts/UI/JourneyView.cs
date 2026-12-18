using UnityEngine;
using static UnityEngine.Mathf;

namespace DualCore
{
    public partial class HUD
    {
        float entered;
        bool skipFilm;
        Texture2D backdrop,runner,deck,portal;
        static readonly int[] footX={177,538,913,1272,185,546,906,1269};
        static readonly int[] footY={309,310,310,310,632,632,632,632};
        static readonly int[] split={0,350,721,1075,1448};
        const float Duration=3.35f;
        void PrepareFilm(){
            skipFilm=false;
            backdrop=Resources.Load<Texture2D>(LevelBuilder.Second?"EnergyVista":"Vista");
            runner=Resources.Load<Texture2D>("Motion/NovaSprint");
            deck=Resources.Load<Texture2D>("Steel");
            portal=Resources.Load<Texture2D>("Mechanisms");
        }
        bool StoryInput(){
            if(page==Page.Play && GameManager.I && GameManager.I.Finished && !DialogueSystem.IsActive){
                Open(Page.Ending);return true;
            }
            if(page==Page.Opening || page==Page.Ending){
                if(skipFilm || Time.unscaledTime-entered>=Duration){
                    Open(page==Page.Opening?Page.Play:Page.Result);
                }else if(GameInput.BackPressed || GameInput.JumpPressed || GameInput.ConfirmPressed)skipFilm=true;
                return true;
            }
            if(page!=Page.Result)return false;
            if(GameInput.ResetPressed)Replay();
            else if(GameInput.BackPressed || GameInput.ConfirmPressed)LevelBuilder.Restart();
            return true;
        }
        void Replay(){
            LevelBuilder.Load(LevelBuilder.Second);
            owner.Open(Page.Play);
        }
        bool LevelCard(float x,float y,int index){
            bool second=index==1,active=choice==index;
            var r=new Rect(x,y,392,89);
            int stars=Journey.Stars(second);
            bool hover=r.Contains(Event.current.mousePosition);
            Card(r,active?Gold:Ice);
            if(active || hover)Panel(new Rect(x+5,y+2,385,85),new Color(.12f,.64f,.8f,active?.29f:.14f));
            Text(new Rect(x+18,y+6,255,39),second?"02    Energy Crisis":"01    Dual Core Escape",19,active?Color.white:Ice,true);
            for(int j=0;j<3;j++)Text(new Rect(x+273+31*j,y+5,30,40),"★",24,j<stars?Gold:new Color(.31f,.44f,.52f),true,TextAnchor.MiddleCenter);
            Text(new Rect(x+18,y+45,212,32),"Best  "+Journey.Stamp(Journey.Best(second)),16,Mist);
            Text(new Rect(x+217,y+45,152,32),$"Gems  {Journey.Found(second)} / {Journey.Total(second)}",16,Mist,false,TextAnchor.MiddleRight);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void Results(float w,float h,GameManager gm){
            float x=w/2-369,y=h/2-284;
            bool second=gm.energy!=null;
            Panel(new Rect(0,0,w,h),new Color(.005f,.02f,.05f,.78f));
            Card(new Rect(x,y,738,568),Ice);
            void Mid(string t,float top,int size,Color c)=>Text(new Rect(x,y+top,738,42),t,size,c,true,TextAnchor.MiddleCenter);
            Mid(second?"02    /    Energy Crisis":"01    /    Dual Core Escape",20,17,Ice);
            Mid(second && gm.energy.Rescued==3?"All Aboard!":"Escaped!",68,36,Color.white);
            for(int j=0;j<3;j++){
                float left=x+51+j*216;
                bool earned=j==0 || (j==1?gm.Deaths<=3:gm.GemStar);
                float pop=SmoothStep(0,1,(Time.unscaledTime-entered-j*.14f)/.21f);
                Panel(new Rect(left,y+135,204,110),new Color(.067f,.15f,.22f));
                Text(new Rect(left,y+134,204,66),"★",RoundToInt(32+16*pop),earned?Gold:Line,true,TextAnchor.MiddleCenter);
                Text(new Rect(left,y+199,204,34),j==0?"Reach the exit":j==1?$"Respawns: {gm.Deaths} (max 3)":$"Gems: {gm.Gems} (need {gm.TotalGems/2})",15,earned?Color.white:Mist,false,TextAnchor.MiddleCenter);
            }
            Mid($"Time  {Journey.Stamp(gm.ClearTime)}      Best  {Journey.Stamp(Journey.Best(second))}",263,23,Color.white);
            Mid((gm.PersonalBest?"New best    ·    ":"")+$"Stars {gm.RunStars}/3    /    Rank {gm.Rank()}",307,19,Gold);
            Mid(second?$"Files {gm.energy.rooms.Count}/2     Drones {gm.energy.Rescued}/3     Left {gm.energy.Seconds:0.0}s":$"Chips {gm.Chips}/3     Gems {gm.Gems}/{gm.TotalGems}",350,17,Ice);
            Mid(second?(gm.energy.Rescued==3?"Mia: All three drones made it! The last train can run again.":"Rescue all three drones for the All Aboard ending."):
                gm.LinQuestDone?"Secret ending   /   Dr. Lin escaped with you.":"Give all three chips to Dr. Lin for the secret ending.",392,16,Mist);
            for(int i=0;i<2;i++){
                var r=new Rect(x+51+i*326,y+466,310,63);
                bool lit=i==0 || r.Contains(Event.current.mousePosition);
                Panel(r,lit?Ice:Line);
                Text(r,i==0?"Replay    R":"Main Menu    Enter",20,lit?Ink:Color.white,true,TextAnchor.MiddleCenter);
                if(!GUI.Button(r,GUIContent.none,GUIStyle.none))continue;
                if(i==0)Replay();else LevelBuilder.Restart();
                return;
            }
        }
        static void Region(Texture2D tex,Rect dest,int x,int y,int w,int h,Color tint){
            GUI.color=tint;
            GUI.DrawTextureWithTexCoords(dest,tex,new Rect(x/(float)tex.width,1-(y+h)/(float)tex.height,w/(float)tex.width,h/(float)tex.height));
            GUI.color=Color.white;
        }
        void Film(float w,float h){
            bool end=page==Page.Ending,second=LevelBuilder.Second;
            float t=Time.unscaledTime-entered,k=Clamp01(t/Duration);
            float floor=h*.75f;
            Color glow=end?Gold:Ice;
            Panel(new Rect(0,0,w,h),Color.black);
            // The warehouse, laboratory and roof use the same atlas cuts as the playable level.
            Color tone=new Color(.55f,.64f,.78f);
            var vista=new Rect(-k*w*.26f,0,w*1.3f,h);
            if(second && !end)Region(backdrop,vista,3,373,1248,360,tone);
            else if(second)Region(backdrop,vista,3,745,1248,504,tone);
            else Region(backdrop,vista,end?890:3,end?595:3,880,288,tone);
            Panel(new Rect(0,0,w,h),new Color(.01f,.04f,.09f,.25f));
            for(int i=0;i<42;i++){
                float sx=Repeat(i*193-t*(41+i%7*24),w),sy=Repeat(79*i-t*23,h);
                Panel(new Rect(sx,sy,2+i%4,2),new Color(glow.r,glow.g,glow.b,.57f));
            }
            for(float x=-Repeat(t*232,400);x<w;x+=400)
                Region(deck,new Rect(x,floor,401,96),0,3,1254,310,Color.white);
            float gate=w*.79f;
            if(end){
                Region(portal,new Rect(gate-88,floor-224,176,224),22,30,590,743,Color.white);
                float aperture=SmoothStep(0,1,(k-.35f)*3);
                Panel(new Rect(gate-56*aperture,floor-184,112*aperture,184),new Color(.72f,1,1,.9f));
            }
            float px=w*Lerp(-.08f,end?.8f:1.14f,k*1.23f);
            int frame=FloorToInt(t*14)%8,row=frame/4,col=frame%4;
            int left=split[col],top=row*325,sw=split[col+1]-left,sh=row==0?325:323;
            float a=end?Clamp01((.84f-k)*12):1;
            Region(runner,new Rect(px-(footX[frame]-left)*.51f,floor-(footY[frame]-top)*.51f,sw*.51f,sh*.51f),left,top,sw,sh,new Color(1,1,1,a));
            float slide=SmoothStep(0,1,k*4);
            float tx=w*.09f-82*(1-slide),ty=h*.21f;
            Panel(new Rect(tx-14,ty,546,133),new Color(.01f,.04f,.09f,.87f));
            Panel(new Rect(tx-14,ty,5,133),glow);
            Text(new Rect(tx+12,ty+4,480,35),end?"E V A C U A T I O N    /    COMPLETE":second?"L E V E L    0 2":"L E V E L    0 1",16,glow,true);
            Text(new Rect(tx+10,ty+32,500,58),end?(second?"Out of the Reactor":"Under the Stars"):(second?"Energy Crisis":"Dual Core Escape"),35,Color.white,true);
            Text(new Rect(tx+12,ty+90,500,32),end?(second?"The reactor dims. The city lights up.":"Zero: Nova, we're finally free."):(second?"Mia: Reactor overheating! Get a dash cell!":"Nova wakes in a warehouse. Find Wrench."),17,Mist);
            Panel(new Rect(0,0,w,h*.106f),Color.black);
            Panel(new Rect(0,h*.894f,w,h*.106f),Color.black);
            Panel(new Rect(0,h*.894f,w*k,3),glow);
            Panel(new Rect(0,0,w,h),new Color(0,0,0,1-Clamp01(Min(k,1-k)*7)));
            var skip=new Rect(w-242,h*.9f,210,h*.09f);
            Text(skip,"Space / Enter   Skip  ›",16,Mist,false,TextAnchor.MiddleCenter);
            if(GUI.Button(skip,GUIContent.none,GUIStyle.none))skipFilm=true;
        }
    }
}




