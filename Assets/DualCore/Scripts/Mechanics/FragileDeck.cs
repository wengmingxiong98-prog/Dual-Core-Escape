using UnityEngine;
namespace DualCore
{
    public class FragileDeck:MonoBehaviour
    {
        Collider2D floor;
        SpriteRenderer[] parts;
        Color[] original;
        float breakAt,restore;
        void Start(){
            floor=GetComponent<Collider2D>();
            parts=GetComponentsInChildren<SpriteRenderer>();
            original=System.Array.ConvertAll(parts,s=>s.color);
            GameManager.I.OnRespawn+=ResetDeck;
            GameManager.I.OnPuzzleReset+=ResetDeck;
        }
        void ResetDeck(){
            restore=breakAt=0;
            floor.enabled=true;
            for(int i=0;i<parts.Length;i++){parts[i].enabled=true;parts[i].color=original[i];}
        }
        void Update(){
            var p=PlayerController.Instance;
            if(!p || HUD.Blocked)return;
            if(restore>0){
                if(Time.time>restore
                    && (Mathf.Abs(p.transform.position.x-transform.position.x)>1.9f || Mathf.Abs(p.transform.position.y-transform.position.y)>.85f))ResetDeck();
                return;
            }
            if(breakAt==0 && p.GroundCollider==floor){breakAt=Time.time+.72f;SoundManager.Play("click");}
            if(breakAt==0)return;
            for(int i=0;i<parts.Length;i++)parts[i].color=Color.Lerp(original[i],Color.red,Mathf.PingPong(Time.time*9,1));
            if(Time.time<breakAt)return;
            floor.enabled=false;
            foreach(var sr in parts)sr.enabled=false;
            FX.Burst(transform.position,new Color(1,.55f,.2f),14,4,.12f,.48f);
            SoundManager.Play("thud");restore=Time.time+2.4f;
        }
    }
}
