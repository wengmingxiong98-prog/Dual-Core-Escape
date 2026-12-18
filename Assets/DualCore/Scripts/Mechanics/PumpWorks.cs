using UnityEngine;
using Part=DualCore.FactoryArt.Part;

namespace DualCore
{
    public sealed class PumpWorks : Interactable
    {
        public bool Powered {get; private set;}
        public bool High {get; private set;}
        public float SurfaceY=>raft.position.y-.34f;
        public bool Pumping=>High?level<1:level>0;
        public bool Full => level>=1;
        public override string Prompt => High ? "[E] Lower water" : "[E] Raise water";
        SlidingDoor gate;
        Rigidbody2D raft;
        SpriteRenderer crate,beam,plate,glove;
        PumpFlow flow;
        Transform wheel,turbine;
        SpriteRenderer gauge;
        GameManager gm;
        float level;
        bool equipped,inWind;
        public bool RidingWind=>inWind;
        public bool Attracting=>equipped && !Powered && GameInput.MagnetHeld &&
            gm.energy.hero.transform.position.x>=85 && gm.energy.hero.transform.position.x<96;
        public float PullDirection=>crate.transform.position.x>=gm.energy.hero.transform.position.x?1:-1;
        SpriteRenderer field;
        void LateUpdate(){
            field.enabled=beam.enabled;
            if(!beam.enabled || HUD.Blocked)return;
            Vector2 start=gm.energy.hero.Palm;
            Vector2 delta=(Vector2)crate.transform.position-start;
            beam.transform.position=start+delta*.5f;
            beam.transform.right=delta;
            beam.size=new Vector2(delta.magnitude,.049f+.014f*Mathf.Sin(Time.time*36));
            float phase=Mathf.Repeat(Time.time*3.6f,1);
            field.transform.position=start+delta*(1-phase);
            field.transform.right=delta;
            field.transform.localScale=new Vector3(.095f,.18f+.31f*phase,1);
            field.color=new Color(.43f,1,1,Mathf.Sin(Mathf.PI*phase));
        }
        const float Target=88.5f;
        static readonly Color Aqua=new Color(.2f,1,.93f);

        public void Build(Transform root,FactoryArt art,SlidingDoor door,GameManager manager)
        {
            gm=manager;
            gate=door;
            gate.openMessage="Crate locked. Pump online.";
            radius=1.75f;
            promptOffset=Vector2.up*1.4f;
            glove=art.Place(root,Part.Glove,85.8f,1.4f,.87f,.87f,5);
            art.Place(root,Part.Spring,Target,-2.04f,1.8f,.26f,2);
            plate=art.Place(root,Part.Plate,Target,-1.83f,1.8f,.2f,3);
            plate.color=Color.yellow;
            crate=art.Place(root,Part.Iron,94,-1.13f,1.36f,1.36f,4);
            beam=Art.Quad("Field",root,Vector2.zero,Vector2.one,Aqua,6);
            field=Art.Dot("Induction pulse",root,Vector2.zero,.1f,Aqua,13);
            field.enabled=beam.enabled=false;
            art.Place(root,Part.Pump,99,.78f,1.91f,1.54f,2);
            wheel=art.Place(root,Part.Wheel,99,.69f,1.08f,1.08f,4).transform;
            gauge=Art.Quad("Pressure",root,new Vector2(98.9f,1.13f),new Vector2(.2f,.045f),Aqua,3);
            art.Place(root,Part.Casing,113.5f,2.57f,3.34f,3.34f,2);
            turbine=art.Place(root,Part.Rotor,113.5f,2.57f,2.06f,2.06f,3).transform;
            var deck=new GameObject("Buoyant crates");
            deck.transform.SetParent(root,false);
            deck.transform.position=new Vector3(104,-.14f);
            raft=deck.AddComponent<Rigidbody2D>();
            raft.bodyType=RigidbodyType2D.Kinematic;
            var box=deck.AddComponent<BoxCollider2D>();
            box.size=new Vector2(2.7f,.28f);
            box.usedByEffector=true;
            deck.AddComponent<PlatformEffector2D>().surfaceArc=170;
            deck.AddComponent<OneWayPlatform>();
            for(int i=-1;i<=1;i+=2)art.Place(deck.transform,Part.Wood,.675f*i,-.49f,1.35f,1.26f,3);
            art.Place(deck.transform,Part.Grate,0,.09f,2.7f,.1f,4);
            art.Place(root,Part.Grate,113.5f,4.41f,3.4f,.16f,3);
            flow=root.gameObject.AddComponent<PumpFlow>();
            gm.OnPuzzleReset+=ResetWorks;
        }

        void ResetWorks()
        {
            if(!Powered)crate.transform.position=new Vector3(94,-1.13f);
            if(gm.energy.hero.transform.position.x<108)High=false;
        }

        public override bool CanInteract(PlayerController p)=>Powered && base.CanInteract(p);
        public override void Interact(PlayerController p)
        {
            High=!High;
            SoundManager.Play("valve",.83f,High?1.04f:.88f);
        }

        void FixedUpdate()
        {
            level=Mathf.MoveTowards(level,High?1:0,Time.fixedDeltaTime*.62f);
            raft.MovePosition(new Vector2(104,-.14f+level*2.35f+.038f*Mathf.Sin(Time.fixedTime*3.2f)));
        }

        public void Lift(Vector2 pos,ref Vector2 velocity)
        {
            bool stabilize=Powered && GameInput.MagnetHeld && pos.y>=9.4f && pos.y<12.8f;
            bool inside=Mathf.Abs(pos.x-113.5f)<1.7f && pos.y>=4.3f && (pos.y<10.3f || stabilize);
            if(inside){
                if(!inWind)SoundManager.Play("lift",.83f);
                if(stabilize){
                    // Counter gravity while calling the car without altering the regular updraft.
                    float target=Mathf.Clamp((11.32f-pos.y)*7f,-5f,10f);
                    velocity.y=target-Physics2D.gravity.y*gm.energy.hero.gravityScale*Time.fixedDeltaTime;
                }else velocity.y=Mathf.Max(velocity.y,Mathf.Min(10,velocity.y+Time.fixedDeltaTime*105));
            }
            inWind=inside;
        }

        void Update()
        {
            if(HUD.Blocked || gm.Finished)return;
            var hero=gm.energy.hero;
            Vector2 pos=hero.transform.position;
            beam.enabled=false;
            if(hero.IsDead || DialogueSystem.BlocksInput)return;
            if(!equipped && pos.x>=84){
                equipped=true;
                glove.enabled=false;
                HUD.Award(HUD.Skill.Pull);
                SoundManager.Play("powerup");
            }
            if(Attracting){
                var t=crate.transform;
                float x=Mathf.MoveTowards(t.position.x,Mathf.Clamp(pos.x,86.8f,95.2f),4*Time.deltaTime);
                if(x<=Target+.35f){
                    Powered=true;
                    x=Target;
                    plate.color=Aqua;
                    gate.SetOpen(true);
                }
                t.position=new Vector3(x,-1.13f);
                beam.enabled=true;
            }
            wheel.localRotation=Quaternion.Euler(0,0,-level*240);
            turbine.localRotation=Quaternion.Euler(0,0,-Time.time*252);
            gauge.color=Powered?Color.Lerp(new Color(1,.55f,.1f),Aqua,level):Color.red;
            plate.transform.position=Vector3.MoveTowards(plate.transform.position,
                new Vector3(Target,Powered?-1.91f:-1.83f),Time.deltaTime*.8f);
            flow.Draw(pos,SurfaceY);
        }
    }
}
