using UnityEngine;

namespace DualCore
{
    /// <summary>在 A、B 两点之间往返的平台，两端停顿。玩家站上去会被带着走。</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovingPlatform : MonoBehaviour
    {
        public Vector2 a, b;
        public float speed = 2f;
        public float pause = 0.6f;
        Rigidbody2D rb;
        int toward = 1;
        float wait;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            if (wait > 0f)
            {
                wait -= dt;
                rb.SetVel(Vector2.zero);
                return;
            }
            Vector2 target = toward == 1 ? b : a;
            Vector2 d = target - rb.position;
            float step = speed * dt;
            if (d.magnitude <= step)
            {
                rb.SetVel(Vector2.zero);
                rb.MovePosition(target);
                toward = 1 - toward;
                wait = pause;
            }
            else
            {
                rb.SetVel(d.normalized * speed);
            }
        }
    }
}
