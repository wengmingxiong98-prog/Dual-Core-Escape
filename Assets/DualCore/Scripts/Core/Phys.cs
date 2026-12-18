using UnityEngine;

namespace DualCore
{
    /// <summary>Unity 6 把 Rigidbody2D.velocity 改名为 linearVelocity，这里做一层兼容。</summary>
    public static class Phys
    {
        public static Vector2 Vel(this Rigidbody2D rb)
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }

        public static void SetVel(this Rigidbody2D rb, Vector2 v)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = v;
#else
            rb.velocity = v;
#endif
        }
    }
}
