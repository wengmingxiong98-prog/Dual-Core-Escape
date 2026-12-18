using UnityEngine;

namespace DualCore
{
    /// <summary>
    /// 地刺上方的倾斜木板（左端铰链，右端悬空）。
    /// 未踩上：水平；刚落地：抖动 + 咯吱声（warnTime 秒稳定起跳时间）；
    /// 之后右端向下转，玩家会顺着板面往右滑；玩家离开后 returnDelay 秒回正；玩家重生时复位。
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class TiltPlank : MonoBehaviour
    {
        public float warnTime = 0.5f;
        public float maxAngle = 35f;
        public float tiltSpeed = 55f;
        public float returnDelay = 0.6f;
        public float returnSpeed = 90f;
        public float slideFactor = 9f;

        enum State { Idle, Warning, Tilting, Returning }
        State state;
        float angle;
        float timer;
        float offTime;
        Rigidbody2D rb;

        /// <summary>玩家是否踩上来过（任务系统用）。</summary>
        public bool Triggered { get; private set; }

        public float SlideSpeed
        {
            get
            {
                if ((state == State.Tilting || state == State.Returning) && angle < -6f)
                    return slideFactor * Mathf.Sin(-angle * Mathf.Deg2Rad);
                return 0f;
            }
        }

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        void Start()
        {
            if (GameManager.I != null) GameManager.I.OnRespawn += ResetPlank;
        }

        void OnDestroy()
        {
            if (GameManager.I != null) GameManager.I.OnRespawn -= ResetPlank;
        }

        bool PlayerOn()
        {
            var p = PlayerController.Instance;
            if (p == null || p.IsDead) return false;
            var g = p.GroundCollider;
            return g != null && g.attachedRigidbody == rb;
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            bool on = PlayerOn();
            if (on) offTime = 0f; else offTime += dt;
            float shake = 0f;

            switch (state)
            {
                case State.Idle:
                    if (on)
                    {
                        state = State.Warning;
                        timer = 0f;
                        Triggered = true;
                        SoundManager.Play("creak");
                    }
                    break;

                case State.Warning:
                    timer += dt;
                    shake = Mathf.Sin(timer * 70f) * 1.4f;
                    if (timer >= warnTime)
                    {
                        state = State.Tilting;
                        SoundManager.Play("creak", 0.8f, 0.75f);
                    }
                    break;

                case State.Tilting:
                    angle = Mathf.MoveTowards(angle, -maxAngle, tiltSpeed * dt);
                    if (!on && offTime >= returnDelay) state = State.Returning;
                    break;

                case State.Returning:
                    if (on) { state = State.Tilting; break; }
                    angle = Mathf.MoveTowards(angle, 0f, returnSpeed * dt);
                    if (angle >= -0.01f) { angle = 0f; state = State.Idle; }
                    break;
            }

            rb.MoveRotation(angle + shake);
        }

        public void ResetPlank()
        {
            state = State.Idle;
            angle = 0f;
            timer = 0f;
            offTime = 0f;
            rb.rotation = 0f;
            transform.rotation = Quaternion.identity;
        }
    }
}
