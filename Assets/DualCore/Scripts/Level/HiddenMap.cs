using UnityEngine;
using Part=DualCore.FactoryArt.Part;

namespace DualCore
{
    public partial class LevelBuilder
    {
        void HiddenRooms(EnergyRun run)
        {
            var control=new GameObject("Archive release");
            control.transform.SetParent(root,false);
            control.transform.position=new Vector3(64.25f,10.96f);
            var rooms=run.rooms=control.AddComponent<HiddenRooms>();
            rooms.run=run;
            rooms.radius=1.12f;
            rooms.promptOffset=Vector2.up*1.37f;
            factory.Place(control.transform,Part.Pump,0,-.08f,1.05f,1.02f,-2);
            rooms.lockLamp=Art.Dot("Lock",control.transform,Vector2.zero,.26f,Warn,5);

            // The lift and rail car are pass-through from below, clear of the main path.
            Rigidbody2D Carrier(string name,Vector2 pos,float width,Color tint)
            {
                var go=new GameObject(name);
                go.transform.SetParent(root,false);
                go.transform.position=pos;
                var rb=go.AddComponent<Rigidbody2D>();
                rb.bodyType=RigidbodyType2D.Kinematic;
                rb.interpolation=RigidbodyInterpolation2D.Interpolate;
                var box=go.AddComponent<BoxCollider2D>();
                box.size=new Vector2(width,.36f);box.usedByEffector=true;
                go.AddComponent<PlatformEffector2D>().surfaceArc=170;
                go.AddComponent<OneWayPlatform>();
                factory.Deck(go.transform,width,.36f,true);
                Art.Quad("Trim",go.transform,new Vector2(0,-.12f),new Vector2(width-.18f,.065f),tint,3);
                for(int j=-1;j<=1;j+=2)
                    factory.Place(go.transform,Part.Grate,j*(width*.5f-.26f),-.22f,.42f,.22f,2);
                return rb;
            }
            void Recess(float x,float y,float w,float h,Color tint)
            {
                Art.Quad("Lining",root,new Vector2(x,y),new Vector2(w,h),new Color(.025f,.065f,.13f,.94f),-20);
                for(int j=-1;j<=1;j+=2){
                    factory.Place(root,Part.Pipe,x+j*w*.27f,y,h,.38f,-18).transform.localRotation=Quaternion.Euler(0,0,90);
                    Art.Quad("Strip",root,new Vector2(x,y+j*(h*.5f-.14f)),new Vector2(w-.15f,.045f),tint,-15);
                }
                factory.Place(root,Part.Casing,x,y,2.16f,2.16f,-17).color=new Color(.48f,.58f,.68f);
            }
            var lift=Carrier("Freight shuttle",new Vector2(66.85f,3.83f),2.56f,Warn);
            var track=lift.gameObject.AddComponent<MovingPlatform>();
            track.a=lift.position;track.b=new Vector2(66.85f,10.24f);
            track.speed=3.45f;track.pause=1.65f;

            for(int j=-1;j<=1;j+=2)
                Art.Quad("Lift rail",root,new Vector2(66.85f+.72f*j,7),new Vector2(.094f,7.3f),new Color(.18f,.26f,.36f),-9);
            Sign(66.95f,5.35f,"↑  Freight spur",Warn);
            Recess(63.1f,8.34f,4.2f,3.36f,Warn);
            Solid(61,63,6.2f,6.65f,S2);
            rooms.hatch=Solid(63,65.4f,6.2f,6.65f,S2);
            Solid(65,65.4f,6.65f,10.35f,S2);
            Solid(63.46f,65,9.95f,10.35f,S2);
            rooms.floor=Solid(61,63.46f,9.95f,10.35f,S2);
            foreach(var part in rooms.floor.GetComponentsInChildren<SpriteRenderer>())part.color=Warn;
            for(int i=0;i<4;i++)
                Art.Quad("Fault",rooms.floor.transform,new Vector2((i-1.5f)*.45f,0),new Vector2(.085f,.4f),Color.black,3)
                    .transform.localRotation=Quaternion.Euler(0,0,i%2==0?27:-27);
            rooms.weight=factory.Place(root,Part.Iron,62.13f,13.46f,1.35f,1.35f,4).transform;
            factory.Place(root,Part.Deck,62.15f,14.55f,2.25f,.38f,1);
            var cap=new GameObject("Landed weight");
            cap.transform.SetParent(root,false);
            cap.transform.position=new Vector3(62.13f,7.91f);
            rooms.landed=cap.AddComponent<BoxCollider2D>();
            rooms.landed.size=new Vector2(1.32f,.18f);
            rooms.landed.usedByEffector=true;
            cap.AddComponent<PlatformEffector2D>().surfaceArc=170;
            cap.AddComponent<OneWayPlatform>();
            rooms.landed.enabled=false;
            rooms.hook=factory.Place(root,Part.Rope,62.13f,14.2f,.16f,.7f,2);
            Sign(63,8.92f,"01   /   Archives",Warn);
            rooms.first=factory.Place(root,Part.Chip,64,7.46f,.83f,.68f,5);

            // Ride the wind, pull the car to the lower stop and let go to travel back.
            var home=new Vector2(102.8f,14.1f);
            var dock=new Vector2(110.15f,9.13f);
            rooms.home=home;rooms.dock=dock;
            rooms.car=Carrier("Magnetic carrier",home,3.08f,Color.cyan);
            rooms.coil=factory.Place(rooms.car.transform,Part.Core,0,-.33f,.57f,.57f,3);
            var line=Art.Quad("Guide",root,(home+dock)*.5f,new Vector2(Vector2.Distance(home,dock),.065f),new Color(.12f,.37f,.48f),-7);
            line.transform.right=dock-home;
            for(int i=0;i<=8;i++)
                Art.Dot("Track",root,Vector2.Lerp(home,dock,i/8f),.097f,Color.cyan,-6);
            Recess(99,17.58f,4,3.5f,Color.cyan);
            // Pipe couplings join the pool drains to the observation room.
            factory.Place(root,Part.Pipe,104.05f,16.55f,6.98f,.28f,-11).color=new Color(.54f,.64f,.76f);
            factory.Place(root,Part.Pipe,107.35f,17.15f,1.4f,.29f,-11).transform.localRotation=Quaternion.Euler(0,0,90);
            factory.Place(root,Part.Pump,107.35f,17.8f,1.08f,.85f,-10);
            factory.Place(root,Part.Pump,101.2f,16.55f,.65f,.53f,-10);
            factory.Place(root,Part.Deck,107.35f,16.55f,.48f,.21f,-9);
            Solid(97,101,15.45f,15.85f,S3);
            Solid(96,97,15,19.85f,S3);
            Solid(97,101,19.35f,19.85f,S3);
            Art.Quad("Diagnostic display",root,new Vector2(99.18f,17.48f),new Vector2(2.61f,.95f),new Color(.02f,.13f,.19f),-14);
            for(int i=0;i<23;i++){
                float h=.13f+.5f*Mathf.Abs(Mathf.Sin(i*.6f)*Mathf.Cos(i*.22f));
                Art.Quad("Wave",root,new Vector2(98.02f+i*.105f,17.48f),new Vector2(.057f,h),Color.cyan,-13);
            }
            rooms.last=factory.Place(root,Part.Chip,98.08f,16.64f,.83f,.68f,5);
            Sign(99,18.32f,"02   /   Observatory",Color.cyan);
            rooms.hint=Art.Quad("Call pad",root,dock,new Vector2(2.9f,.07f),new Color(.2f,.94f,1,.52f),-5);
            Sign(108.5f,11.35f,"Hold F to call the lift. Release to ride.",Color.cyan);
        }
    }
}


