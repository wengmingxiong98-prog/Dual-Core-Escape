using UnityEngine;

namespace DualCore
{
    /// <summary>压力板：只认箱子（玩家站上去不算），压下/松开时广播 Changed 事件。</summary>
    public class PressurePlate : MonoBehaviour
    {
        public Vector2 detectSize = new Vector2(2.5f, 0.8f);
        public SpriteRenderer top;
        public SpriteRenderer lamp;
        public event System.Action<bool> Changed;
        public bool Pressed { get; private set; }

        /// <summary>锁定：被箱子压下一次后就一直保持压下（箱子推过头也不会松开），按 R 重置时解除。</summary>
        public bool latch = true;
        bool latched;

        float topY0;

        void Start()
        {
            if (top != null) topY0 = top.transform.localPosition.y;
            if (lamp != null) lamp.color = new Color(1f, 0.3f, 0.3f);
            if (GameManager.I != null) GameManager.I.OnPuzzleReset += Unlatch;
        }

        void OnDestroy()
        {
            if (GameManager.I != null) GameManager.I.OnPuzzleReset -= Unlatch;
        }

        void Unlatch()
        {
            latched = false;
        }

        void Update()
        {
            if(!top)return;
            float y=Mathf.MoveTowards(top.transform.localPosition.y,topY0-(Pressed?.14f:0),Time.deltaTime*1.35f);
            top.transform.localPosition=new Vector3(0,y);
            top.color=Color.Lerp(Color.white,new Color(.39f,1,.87f),Mathf.InverseLerp(topY0,topY0-.14f,y));
        }

        void FixedUpdate()
        {
            Vector2 c = (Vector2)transform.position + new Vector2(0f, detectSize.y * 0.5f);
            var hits = Physics2D.OverlapBoxAll(c, detectSize, 0f);
            bool now = false;
            foreach (var h in hits)
            {
                if (!h.isTrigger && h.GetComponent<PushBox>() != null) { now = true; break; }
            }
            if (now && latch) latched = true;
            if (latched) now = true;
            if (now == Pressed) return;
            Pressed = now;
            SoundManager.Play("click", 1f, now ? 1f : 0.8f);
            if (lamp != null) lamp.color = now ? new Color(0.35f, 1f, 0.5f) : new Color(1f, 0.3f, 0.3f);
            if (Changed != null) Changed(now);
        }
    }
}
