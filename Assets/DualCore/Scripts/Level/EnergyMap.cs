using UnityEngine;
using Part=DualCore.FactoryArt.Part;

namespace DualCore
{
    public partial class LevelBuilder
    {
        void BuildEnergy()
        {
            var run=gameObject.AddComponent<EnergyRun>();
            gm.energy=run;
            BuildBackground();
            Solid(-2,0,-4,16,S1);
            Solid(184,186,-4,16,S1);
            Solid(0,12,-4,0,S1);
            Solid(20,66,-4,0,S2);
            gm.SetCheckpoint(new Vector2(2,.65f));
            var mia=MakeNPC("Mia",new Vector2(5,0));
            mia.lines=n=>run.Unlocked ? new[]{new Line("Mia","Hold a direction and press Shift in midair. Land to recharge your dash.")} :
                new[]{new Line("Mia","Nova, the reactor is overheating! Take this dash cell."),
                      new Line("Mia","Jump at the broken bridge, then press Shift. Dash through lasers, but watch out for steam.")};
            mia.onDone=()=>{if(!run.Unlocked){run.Unlocked=true;HUD.Award(HUD.Skill.Dash);SoundManager.Play("powerup");}};
            Sign(10,2.2f,"Jump, then Shift",Color.cyan);
            Sign(26,3.5f,"Dash through lasers");
            Laser(26,0,4,0);
            Gem(9,1);Gem(16,2.6f);Gem(30,1);
            Checkpoint(35,0,false);
            // Optional upper maintenance gallery.
            OneWay(36,39,2.1f,S2); OneWay(31,34,4.1f,S2);
            OneWay(24,30,6.1f,S2);
            Solid(23.5f,24,5.6f,9,S2);
            Solid(24,30,9,9.5f,S2);
            Gem(25,7); Gem(26.4f,7);
            Sign(25.7f,8.2f,"Spare cells",Good);
            Box(42.35f,0,1.2f,false);
            run.plate=Plate(45,0,2.1f);
            run.plate.latch=false;
            Solid(45.8f,46.3f,0,.75f,S2);
            Sign(43,2.4f,"Power plate  /  5s gate",Warn);
            run.gate=Door(60,61,0,5,S2);
            run.gate.openMessage="Gate open! Dash right!";
            Solid(60,61,5,15,S2);
            Steam(51,0,.2f); Steam(56,0,1.8f);
            Gem(48,1);Gem(58,1);
            Sign(66.8f,2.8f,"Orange decks collapse",Warn);
            Crumble(69,72,1); Crumble(75,78,1.65f);
            Gem(76.5f,2.55f);
            Solid(81,86,-4,0,S3);
            Solid(86,96,-.35f,0,S3);
            Solid(86,96,-4,-2,S3);
            Solid(96,100,-4,0,S3);
            Solid(96,97,5,15,S3);
            Solid(100,108,-4,-1.55f,S3);
            Solid(108,117,-4,4.35f,S3);
            Solid(117,120,-4,9,S3);
            Solid(120,135,-4,0,S3);
            var pump=new GameObject("Pump station");
            pump.transform.SetParent(root,false);
            pump.transform.position=new Vector3(99,.72f);
            run.works=pump.AddComponent<PumpWorks>();
            run.works.Build(root,factory,Door(96,97,0,5,S3),gm);
            Sign(88.5f,2.65f,"Hold F over the plate",Color.cyan);
            Sign(104,4.6f,"Raise water and ride the crate");
            Sign(110.5f,6.4f,"Vent   →",Color.cyan);
            Checkpoint(121,0,false,16);
            Checkpoint(85,0,false,8);
            void Station(float x,float y,int index,string name)
            {
                var go=new GameObject(name);
                go.transform.SetParent(root,false);
                go.transform.position=new Vector3(x,y,0);
                var station=go.AddComponent<RelayStation>();
                station.callSign=name;
                station.radius=1.42f;
                station.promptOffset=Vector2.up*1.12f;
                station.Skin(index);
            }
            Station(28,7.03f,0,"Ratchet");
            OneWay(62,65,2.1f,S2);
            Station(63.5f,3.02f,1,"Mint");
            OneWay(176,179,2.1f,S3);
            Station(177.5f,3.02f,2,"Spark");
            Sign(128,2.55f,"30s past the line",Warn);
            Art.Quad("Start",root,new Vector2(126,.04f),new Vector2(.6f,.08f),Warn,2);
            Steam(131,0,1);
            Solid(143,151,-4,0,S3);
            Gem(146,1);Laser(148,0,4,1);
            Crumble(154,157,1.3f); Crumble(160,163,2);
            Solid(166,184,-4,0,S3);
            Steam(169,0,.1f);Laser(174,0,4,0);
            Gem(177,1);
            var exit=new GameObject("Evacuation");
            exit.transform.SetParent(root,false);
            exit.transform.position=new Vector3(181,0);
            var door=exit.AddComponent<EscapeDoor>();
            door.panel=factory.Place(exit.transform,Part.Exit,0,1.7f,2.6f,3.4f,-4);
            door.radius=1.9f;door.promptOffset=new Vector2(0,3.9f);
            Sign(181,4.6f,"EXIT STATION",Good);
            var player=CreatePlayer(new Vector2(2,.65f));
            run.hero=player;
            HiddenRooms(run);
            var qs=QuestSystem.I;
            float X()=>player.transform.position.x;
            qs.main.Add(new QuestStep(0,"Get the dash cell","Press E near Mia. Look for green hair.",()=>run.Unlocked));
            qs.main.Add(new QuestStep(0,"Cross the bridge","Jump with D + Space, then press Shift.",()=>X()>20 && player.IsGrounded));
            qs.main.Add(new QuestStep(0,"Dodge the laser","Wait or dash through to the checkpoint.",()=>X()>=34));
            qs.main.Add(new QuestStep(1,"Power the lab","Push the crate onto the plate. Jump the stop. R resets.",()=>run.plate.Pressed));
            qs.main.Add(new QuestStep(1,"Beat the 5s gate","Dodge steam and dash right. The gate cycles while powered.",()=>run.Passed));
            qs.main.Add(new QuestStep(1,"Cross the catwalk","Jump off each orange panel before it falls.",()=>X()>=83));
            qs.main.Add(new QuestStep(2,"Magnetic Gloves","Stand over the lit plate. Hold F to pull the crate.",()=>run.works.Powered));
            qs.main.Add(new QuestStep(2,"Start the pump","Press E at the red valve. Ride the floating crate.",()=>X()>=108 && player.transform.position.y>4));
            qs.main.Add(new QuestStep(2,"Ride the updraft","Enter the blue air stream. Move right at the top.",()=>X()>=117));
            qs.main.Add(new QuestStep(3,"Start evacuation","Cross the yellow line to start the 30s timer.",()=>run.Started));
            qs.main.Add(new QuestStep(3,"Reach the station","Dash across the gaps. Press E at the green door.",()=>gm.Finished));
            qs.side.Add(new SideQuest{title="Spare cells",visible=()=>true,done=()=>run.Secret,progress=()=>run.Secret?"Found":"Look above the lab entrance."});
            qs.side.Add(new SideQuest{title="All Aboard",visible=()=>run.Unlocked,done=()=>run.Rescued==3,
                progress=()=>"E to rescue drones  "+run.Rescued+"/3"});
            qs.side.Add(new SideQuest{title="Lost Files",visible=()=>run.Passed,
                done=()=>run.rooms.Count==2,progress=run.rooms.Progress,completionText=()=>run.rooms.Reward});
            gm.EnterZone(0);
            SetupCamera(player.transform);
            Camera.main.GetComponent<CameraFollow>().maxX=184;
            gameObject.AddComponent<FactoryEffects>();
        }

        void Crumble(float a,float b,float y)
        {
            var go=Solid(a,b,y-.42f,y,S3,"Brittle");
            foreach(var sr in go.GetComponentsInChildren<SpriteRenderer>())sr.color=new Color(1,.52f,.15f);
            for(int i=0;i<3;i++)
                Art.Quad("Crack",go.transform,new Vector2((i-1)*.75f,0),new Vector2(.07f,.44f),Warn,2).transform.localRotation=Quaternion.Euler(0,0,i==1?30:-30);
            go.AddComponent<FragileDeck>();
        }
        void Steam(float x,float y,float phase)
        {
            var go=new GameObject("Steam vent");
            go.transform.SetParent(root,false);
            go.transform.position=new Vector3(x,y);
            factory.Place(go.transform,Part.Grate,0,.04f,1.28f,.17f,2);
            go.AddComponent<SteamVent>().offset=phase;
        }
    }
}
