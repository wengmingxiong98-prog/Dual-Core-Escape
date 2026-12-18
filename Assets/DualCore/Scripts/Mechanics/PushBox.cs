using UnityEngine;

namespace DualCore
{
    /// <summary>
    /// 可推动的箱子。木箱随时能推；重型铁箱（heavy）要拿到动力手套后才会解锁水平移动。
    /// 按 R 会回到初始位置。
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PushBox : MonoBehaviour
    {
        public bool heavy;
        Rigidbody2D rb;
        Vector3 startPos;

        public bool CanPush => !heavy || (GameManager.I != null && GameManager.I.HasGloves);

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            startPos = transform.position;
        }

        void Start()
        {
            ApplyConstraints();
            if (GameManager.I != null)
            {
                GameManager.I.OnPuzzleReset += ResetBox;
                GameManager.I.OnAbilityChanged += ApplyConstraints;
            }
        }

        void OnDestroy()
        {
            if (GameManager.I != null)
            {
                GameManager.I.OnPuzzleReset -= ResetBox;
                GameManager.I.OnAbilityChanged -= ApplyConstraints;
            }
        }

        void ApplyConstraints()
        {
            rb.constraints = CanPush
                ? RigidbodyConstraints2D.FreezeRotation
                : RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
        }

        public void Push(float vx)
        {
            var v = rb.Vel();
            v.x = vx;
            rb.SetVel(v);
        }

        void ResetBox()
        {
            rb.SetVel(Vector2.zero);
            rb.position = startPos;
            transform.position = startPos;
        }

        void OnCollisionEnter2D(Collision2D c)
        {
            if (c.relativeVelocity.magnitude > 4f)
                SoundManager.Play("thud", Mathf.Clamp01(c.relativeVelocity.magnitude / 12f) + 0.2f);
        }
    }
}
