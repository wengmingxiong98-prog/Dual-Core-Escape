using UnityEngine;

namespace DualCore
{
    /// <summary>绳子的摆动动画（纯视觉，不影响碰撞）。</summary>
    public class RopeVisual : MonoBehaviour
    {
        public Transform[] segments;
        float amp = 0.04f;
        float t;

        public void Kick(float amount)
        {
            amp = Mathf.Max(amp, amount);
        }

        void Update()
        {
            if (segments == null || segments.Length == 0) return;
            t += Time.deltaTime;
            amp = Mathf.Lerp(amp, 0.04f, Time.deltaTime * 0.8f);
            int n = segments.Length;
            for (int i = 0; i < n; i++)
            {
                if (segments[i] == null) continue;
                float frac = n > 1 ? i / (float)(n - 1) : 0f; // 0 = 顶端，1 = 底端
                var p = segments[i].localPosition;
                p.x = Mathf.Sin(t * 2.2f) * amp * frac;
                segments[i].localPosition = p;
            }
        }
    }
}
