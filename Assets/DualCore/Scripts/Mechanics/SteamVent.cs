using UnityEngine;
namespace DualCore
{
    public class SteamVent:MonoBehaviour
    {
        public float offset;
        bool warned,venting;
        public Sprite Soft;
        BoxCollider2D jet;
        SpriteRenderer lamp;
        readonly SpriteRenderer[] clouds=new SpriteRenderer[22];
        void Start(){
            jet=gameObject.AddComponent<BoxCollider2D>();
            jet.isTrigger=true;jet.offset=new Vector2(0,1.6f);jet.size=new Vector2(.93f,3.2f);
            jet.enabled=false;
            gameObject.AddComponent<Hazard>();
            lamp=Art.Quad("Valve",transform,new Vector2(0,.15f),new Vector2(.95f,.08f),Color.white,4);
            for(int i=0;i<clouds.Length;i++)clouds[i]=Art.Dot("Steam",transform,Vector2.zero,.5f,Color.white,4);
        }
        void Update(){
            float t=Mathf.Repeat(Time.time+offset,3.6f);
            bool warn=t>1.8f && t<2.55f;
            jet.enabled=t>=2.55f;
            if(!HUD.Blocked){
                if(warn && !warned)SoundManager.Near("warn",transform.position,9,.5f);
                if(jet.enabled && !venting)SoundManager.Near("jet",transform.position,10,.62f);
                warned=warn;venting=jet.enabled;
            }
            lamp.color=jet.enabled?Color.red:warn?Color.Lerp(Color.red,Color.yellow,Mathf.PingPong(t*8,1)):Color.cyan;
            for(int i=0;i<clouds.Length;i++){
                var sr=clouds[i];sr.enabled=warn||jet.enabled;
                if(Soft && sr.sprite!=Soft)sr.sprite=Soft;
                float u=Mathf.Repeat(t*(1.65f+i%3*.18f)+i*.618f,1);
                float width=warn?.62f:1.23f+u*1.34f;
                sr.transform.localScale=new Vector3(width,width*1.58f,1);
                sr.transform.localPosition=new Vector3((.12f+.26f*u)*Mathf.Sin(i*9+t*7),.19f+u*(warn?.65f:3f),0);
                sr.color=warn?new Color(1,.63f,.23f,.5f*(1-u)):new Color(.84f,.95f,1,.96f-.4f*u);
            }
        }
    }
}
