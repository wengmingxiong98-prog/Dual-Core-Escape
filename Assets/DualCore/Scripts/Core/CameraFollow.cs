using UnityEngine;

namespace DualCore
{
    // Follow the interpolated player. Keep short jumps inside the frame and lead long falls.
    [RequireComponent(typeof(Camera))]
    public class CameraFollow : MonoBehaviour
    {
        public static CameraFollow Instance { get; private set; }
        public Transform target;
        public float smoothTime=.14f, lookAhead=2.45f;
        public float minX=0, maxX=178, minY=3.5f;
        Camera cam;
        PlayerController hero;
        Rigidbody2D body;
        Vector3 centre,lastTarget;
        float vx,vy,ahead,shake,zoomRate,normalSize,anchor,fallTime;

        void Awake(){Instance=this;cam=GetComponent<Camera>();}
        void OnDestroy(){if(Instance==this)Instance=null;}

        Vector3 Bounds(Vector3 p){
            float half=cam.orthographicSize*cam.aspect;
            p.x=2*half>=maxX-minX?(maxX+minX)*.5f:Mathf.Clamp(p.x,minX+half,maxX-half);
            p.y=Mathf.Max(minY+cam.orthographicSize-normalSize,p.y);
            p.z=-10;
            return p;
        }
        public void Snap(){
            if(!target)return;
            hero=target.GetComponent<PlayerController>();
            body=target.GetComponent<Rigidbody2D>();
            if(normalSize==0)normalSize=cam.orthographicSize;
            cam.orthographicSize=normalSize;
            vx=vy=ahead=shake=zoomRate=fallTime=0;
            lastTarget=target.position;
            anchor=target.position.y;
            transform.position=centre=Bounds(target.position+Vector3.up*1.2f);
            if(GameManager.I && GameManager.I.Zone>=0)cam.backgroundColor=GameManager.ZoneColors[GameManager.I.Zone];
        }
        public void Shake(float amount){shake=Mathf.Max(shake,amount);}
        void LateUpdate(){
            float dt=Time.deltaTime;
            if(!target || dt<=0 || HUD.Blocked)return;
            var gm=GameManager.I;
            bool dash=gm && gm.energy && gm.energy.Dashing;
            bool locked=DialogueSystem.BlocksInput || (gm && gm.Finished) || (hero && hero.IsDead);
            Vector2 speed=body?body.Vel():Vector2.zero;
            var pos=target.position;
            // Teleports should never pan through intervening rooms.
            if((pos-lastTarget).sqrMagnitude>cam.orthographicSize*cam.orthographicSize){
                Snap();
                return;
            }
            lastTarget=pos;
            float intent=locked?0:dash?Mathf.Sign(speed.x):GameInput.Horizontal;
            float lead=intent*(dash?3.05f:lookAhead*Mathf.Lerp(.35f,1,Mathf.Clamp01(Mathf.Abs(speed.x)/7)));
            ahead=Mathf.Lerp(ahead,lead,1-Mathf.Exp(-(intent==0?3.7f:dash?10:6)*dt));
            bool supported=hero && (hero.IsGrounded || hero.IsClimbing);
            bool falling=!supported && speed.y < -6 && !locked;
            fallTime=falling?fallTime+dt:0;
            float drop=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.18f,.43f,fallTime));
            bool rising=gm && gm.energy && gm.energy.works.RidingWind && speed.y>0;
            if(supported || locked || rising)anchor=pos.y;
            else anchor=Mathf.Clamp(anchor,pos.y-1.85f,pos.y+.62f);
            float framing=anchor+1.2f-1.85f*drop;
            if(hero && hero.IsClimbing)framing+=Mathf.Clamp(speed.y*.19f,-.8f,.8f);
            float zoom=normalSize+(dash?.41f:.27f*drop);
            cam.orthographicSize=Mathf.SmoothDamp(cam.orthographicSize,zoom,ref zoomRate,dash?.105f:.32f);
            var goal=Bounds(new Vector3(pos.x+ahead,framing,-10));
            centre.x=Mathf.SmoothDamp(centre.x,goal.x,ref vx,dash?.085f:smoothTime);
            centre.y=Mathf.SmoothDamp(centre.y,goal.y,ref vy,falling?.11f:rising?.10f:supported?.185f:.145f);
            centre=Bounds(centre);
            Vector3 jolt=Vector3.zero;
            if(shake>0){
                jolt=new Vector3(Mathf.Sin(Time.time*97)*.45f,Mathf.Cos(Time.time*82),0)*shake*Journey.Shake;
                shake=Mathf.MoveTowards(shake,0,dt*1.65f);
            }
            transform.position=Bounds(centre+jolt);
            if(gm && gm.Zone>=0)
                cam.backgroundColor=Color.Lerp(cam.backgroundColor,GameManager.ZoneColors[gm.Zone],1-Mathf.Exp(-dt*1.5f));
        }
    }
}
