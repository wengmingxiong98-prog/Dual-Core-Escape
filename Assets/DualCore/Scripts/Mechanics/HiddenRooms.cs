using UnityEngine;

namespace DualCore
{
    public sealed class HiddenRooms : Interactable
    {
        public EnergyRun run;
        public Rigidbody2D car;
        public BoxCollider2D landed;
        public string Reward{get;private set;}
        public Vector2 home,dock;
        public SpriteRenderer lockLamp,hook,first,last,coil,hint;
        public Transform weight;
        public GameObject floor,hatch;
        public bool Opened {get;private set;}
        public bool Archive {get;private set;}
        public bool Observatory {get;private set;}
        internal void Restore(bool a,bool b){
            Archive=a;Observatory=b;
            if(a){first.enabled=false;hatch.SetActive(false);}
            if(b)last.enabled=false;
        }
        public int Count=>(Archive?1:0)+(Observatory?1:0);
        public override string Prompt=>"[E] Drop weight";
        float drop=-1,release=-1;
        bool pulling;
        public override bool CanInteract(PlayerController p)=>drop<0 && p.IsGrounded && base.CanInteract(p);
        public override void Interact(PlayerController p){
            if(!CanInteract(p))return;
            drop=Time.time;
            hook.enabled=false;
            SoundManager.Play("click");
        }
        public string Progress(){
            if(Count==2)return "2/2  Gold dash active";
            if(!Archive && run.hero.transform.position.x<81)
                return Opened?"Jump into the breach for the chip":"Ride up from the drone. E drops the weight.";
            if(Archive && run.hero.transform.position.x<96)return "1/2  Check above the pump vent";
            if(!Observatory)return Count+"/2  Hold F at the vent. Ride left.";
            return "1/2  Check above the timed gate";
        }
        void FixedUpdate(){
            Vector2 p=run.hero.transform.position;
            bool call=!run.hero.IsDead && !DialogueSystem.BlocksInput && p.x>100 && p.x<116.7f && p.y>7 &&
                GameInput.MagnetHeld && run.works.Powered;
            if(call!=pulling){
                pulling=call;
                SoundManager.Near("valve",car.position,16,.68f,call?1.24f:.9f);
            }
            var target=call?dock:home;
            var delta=target-car.position;
            car.SetVel(Vector2.ClampMagnitude(delta/Time.fixedDeltaTime,call?6.8f:4.4f));
            if(delta.sqrMagnitude>.0001f && delta.magnitude<=Time.fixedDeltaTime*(call?6.8f:4.4f))
                SoundManager.Near("ding",target,12,.51f);
        }
        void Update(){
            if(HUD.Blocked || GameManager.I.Finished)return;
            float t=Time.time;
            coil.color=pulling?Color.white:Color.cyan;
            hint.enabled=(car.position-dock).sqrMagnitude>.36f;
            hint.color=new Color(.1f,.96f,1,.44f+.27f*Mathf.Sin(5*t));
            if(drop>=0){
                float y=Mathf.Max(7.325f,13.46f-12*(t-drop)*(t-drop));
                weight.position=new Vector3(62.13f,y);
                if(y<=7.326f && !landed.enabled){
                    landed.enabled=true;
                    SoundManager.Near("thud",weight.position,12,.46f,.8f);
                }
                if(!Opened && y<=11.025f){
                    Opened=true;
                    floor.SetActive(false);
                    lockLamp.color=Color.green;
                    SoundManager.Near("thud",weight.position,15,.95f);
                    FX.Burst(weight.position+Vector3.down*.6f,new Color(1,.67f,.24f),22,4,.11f,.48f);
                    if(Mathf.Abs(run.hero.transform.position.x-62)<8)CameraFollow.Instance.Shake(.13f);
                }
            }
            if(release>=0 && t-release>.44f)hatch.SetActive(false);
            first.transform.position=new Vector3(64,7.46f+.085f*Mathf.Sin(3*t));
            last.transform.position=new Vector3(98.08f,16.64f+.085f*Mathf.Sin(3*t));
            if(run.hero.IsDead)return;
            if(Opened && !Archive && Near(first)){
                Archive=true;release=t;
                Read(first,"Manifest  /  Last shipment sent to the roof.");
            }
            if(!Observatory && Near(last)){
                Observatory=true;
                Read(last,"Log  /  The pumps still power the city.");
            }
        }
        bool Near(SpriteRenderer item)=>Vector2.Distance(item.transform.position,run.hero.transform.position)<.9f;
        void Read(SpriteRenderer item,string line){
            item.enabled=false;
            SoundManager.Play("chip");
            GetComponentInParent<FactoryEffects>().Pulse(item.transform.position,Color.yellow);
            if(Count==2){
                Reward=line+"\nBoth files found! Gold dash active this run.";
                return;
            }
            GameManager.I.ShowToast(line+"\nSecret files  "+Count+"/2",3);
        }
    }
}

