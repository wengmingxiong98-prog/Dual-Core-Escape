using UnityEngine;

namespace DualCore
{
    /// <summary>
    /// 定时激光：亮 onTime 秒、灭 (period - onTime) 秒；熄灭的最后 warnTime 秒闪烁预警。
    /// 多道激光用 offset 错开节奏。
    /// </summary>
    public class LaserGate : MonoBehaviour
    {
        public float period = 3f;
        public float onTime = 1.3f;
        public float warnTime = 0.45f;
        public float offset;
        public float height = 5f;
        public SpriteRenderer beam;
        public Collider2D hurt;
        bool wasOn;

        void Update()
        {
            float t = Mathf.Repeat(Time.time + offset, period);
            bool on = t < onTime;
            bool warn = !on && t > period - warnTime;
            if (hurt != null) hurt.enabled = on;

            if (beam != null)
            {
                if (on)
                {
                    beam.color = new Color(1f, 0.15f, 0.2f, 0.95f);
                    beam.size = new Vector2(0.22f * (1f + 0.15f * Mathf.Sin(Time.time * 40f)), height);
                }
                else if (warn)
                {
                    bool flick = Mathf.Repeat(Time.time * 14f, 1f) < 0.5f;
                    beam.color = new Color(1f, 0.3f, 0.3f, flick ? 0.5f : 0.1f);
                    beam.size = new Vector2(0.05f, height);
                }
                else
                {
                    beam.color = new Color(1f, 0.3f, 0.3f, 0.07f);
                    beam.size = new Vector2(0.04f, height);
                }
            }

            if (on && !wasOn)
            {
                var p = PlayerController.Instance;
                if (p != null && Mathf.Abs(p.transform.position.x - transform.position.x) < 14f)
                    SoundManager.Near("laser",transform.position,14,.64f);
            }
            wasOn = on;
        }
    }
}
