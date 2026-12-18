using UnityEngine;

namespace DualCore
{
    /// <summary>向上滑开的门（运动学刚体）。</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class SlidingDoor : MonoBehaviour
    {
        public float openHeight = 6f;
        public float speed = 7f;
        public string openMessage = "Gate open!";
        Rigidbody2D rb;
        Vector2 closedPos;
        bool open;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        void Start()
        {
            closedPos = rb.position;
        }

        public void SetOpen(bool value)
        {
            if (value == open) return;
            open = value;
            FX.Burst((Vector2)transform.position-Vector2.up*(openHeight-.1f)*.5f,new Color(1,.7f,.28f),12,3,.075f,.35f);
            SoundManager.Near("door", transform.position, 22, .85f, value ? 1f : .85f);
            if (value && GameManager.I != null && !string.IsNullOrEmpty(openMessage))
                GameManager.I.ShowToast(openMessage);
        }

        void FixedUpdate()
        {
            Vector2 target = closedPos + (open ? Vector2.up * openHeight : Vector2.zero);
            if ((rb.position - target).sqrMagnitude < 0.00001f) return;
            rb.MovePosition(Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime));
        }
    }
}
