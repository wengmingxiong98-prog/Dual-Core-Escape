using UnityEngine;

namespace DualCore
{
    /// <summary>致命区域（地刺、激光）。碰到玩家就让他回到最近检查点。</summary>
    public class Hazard : MonoBehaviour
    {
        public bool active = true;

        void OnTriggerEnter2D(Collider2D other) { Hit(other); }
        void OnTriggerStay2D(Collider2D other) { Hit(other); }

        void Hit(Collider2D other)
        {
            if (!active) return;
            if(GameManager.I && GameManager.I.energy && GameManager.I.energy.Dashing && GetComponent<LaserGate>())return;
            var p = other.GetComponent<PlayerController>();
            if (p != null) p.Die();
        }
    }
}
