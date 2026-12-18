using UnityEngine;

namespace DualCore
{
    public sealed class EnergyRun:MonoBehaviour
    {
        public static readonly string[] Names={"Old Tunnel","Energy Lab","Pump Station","Reactor Exit"};
        public static readonly string[] Hints={"Get a dash cell from Mia","Orange steam signals a blast","Hold F to pull steel onto the lit plate","Cross the line and escape in 30s"};
        public PlayerController hero;
        public PressurePlate plate;
        public SlidingDoor gate;
        public PumpWorks works;
        public HiddenRooms rooms;
        public int Rescued;
        public bool Unlocked,Passed,Secret,Started;
        public float GateTime,Seconds;
        public bool Dashing => remaining>0;
        public float DashRemaining=>remaining;
        public float DashFacing=>dir;
        public float Charge => Mathf.Clamp01(1-(ready-Time.time)/.8f);
        public bool AirSpent => airSpent;
        bool airSpent,gateOpen;
        float remaining,ready,dir,savedY,request=-10,gateStart=-10;
        Rigidbody2D rb;
        SpriteRenderer actor;
        GameManager gm;
        readonly SpriteRenderer[] echoes=new SpriteRenderer[6];
        int cursor;

        void Start(){
            gm=GetComponent<GameManager>();
            rb=hero.GetComponent<Rigidbody2D>();
            actor=hero.transform.Find("Visual").GetChild(0).GetComponent<SpriteRenderer>();
            for(int i=0;i<echoes.Length;i++){
                var go=new GameObject("Dash echo");
                go.transform.SetParent(transform,false);
                echoes[i]=Art.AddSprite(go,actor.sprite,Color.clear,8);
            }
            gm.OnRespawn+=ResetRun;
            gm.OnPuzzleReset+=()=>{gateStart=-10;};
        }
        void ResetRun(){
            airSpent=false;remaining=ready=0;request=-10;
            Seconds=0;
            rb.gravityScale=hero.gravityScale;
        }
        public bool DashStep(float facing,float input,bool grounded,bool locked)
        {
            if(grounded && !Dashing)airSpent=false;
            if(locked||hero.IsClimbing){request=-10;if(Dashing){remaining=0;rb.gravityScale=hero.gravityScale;}return false;}
            if(!Dashing && !airSpent && Time.time>=ready && Time.time-request<.12f){
                remaining=.16f;ready=Time.time+.8f;request=-10;
                dir=Mathf.Abs(input)>.1f?Mathf.Sign(input):facing;
                savedY=grounded?0:rb.Vel().y;
                airSpent=true;
                SoundManager.Play("dash",.94f);
                GetComponent<FactoryEffects>().Pulse(rb.position,rooms.Count==2?new Color(1,.72f,.13f):Color.cyan);
            }
            if(!Dashing)return false;
            if(remaining<=.0001f){
                remaining=0;rb.gravityScale=hero.gravityScale;
                rb.SetVel(new Vector2(input*hero.moveSpeed,savedY));
                return false;
            }
            rb.gravityScale=0;
            rb.SetVel(new Vector2(dir*26,0));
            remaining=Mathf.Max(.00005f,remaining-Time.fixedDeltaTime);
            var echo=echoes[cursor++%echoes.Length];
            echo.sprite=actor.sprite;echo.transform.position=actor.transform.position;
            echo.transform.rotation=actor.transform.rotation;
            echo.transform.localScale=new Vector3(dir*Mathf.Abs(actor.transform.lossyScale.x),actor.transform.lossyScale.y,1);
            echo.color=rooms.Count==2?new Color(1,.76f,.23f,.82f):new Color(.14f,.85f,1,.62f);
            return true;
        }
        void Update(){
            if(!gm || HUD.Blocked || gm.Finished)return;
            foreach(var echo in echoes){
                Color c=echo.color;c.a=Mathf.Max(0,c.a-Time.deltaTime*4.3f);echo.color=c;
            }
            if(hero.IsDead){remaining=0;return;}
            if(Unlocked && !DialogueSystem.BlocksInput && GameInput.DashPressed)request=Time.time;
            Vector2 pos=hero.transform.position;
            gm.EnterZone(pos.x<34?0:pos.x<83?1:pos.x<119?2:3);
            if(pos.x<30 && pos.x>24 && pos.y>6 && pos.y<9)Secret=true;
            if(pos.x>61.45f)Passed=true;
            if(!plate.Pressed)gateStart=-10;
            else if(!Passed && Time.time-gateStart>=7)gateStart=Time.time;
            GateTime=plate.Pressed?Mathf.Max(0,5-(Time.time-gateStart)):0;
            gateOpen=Passed || GateTime>0 || (gateOpen && Mathf.Abs(pos.x-60.5f)<.88f);
            gate.SetOpen(gateOpen);
            if(pos.x>=126 && Seconds<=0){
                Started=true;Seconds=30;gm.SetCheckpoint(new Vector2(121,.65f));
                SoundManager.Play("powerup");
            }
            if(Seconds>0){
                Seconds=Mathf.Max(0,Seconds-Time.deltaTime);
                if(Seconds==0){gm.ShowToast("Time up! Back to the reactor");hero.Die();}
            }
        }
    }
}
