using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    /// <summary>传送带：站在上面会被带着走（负数 = 向左）。条纹动画表示方向。</summary>
    public class ConveyorBelt : MonoBehaviour
    {
        public float speed = -2.6f;
        public float width = 7f;
        public readonly List<Transform> stripes = new List<Transform>();

        void Update()
        {
            float half = width * 0.5f;
            foreach (var s in stripes)
            {
                if (s == null) continue;
                var p = s.localPosition;
                p.x += speed * Time.deltaTime;
                if (p.x < -half) p.x += width;
                if (p.x > half) p.x -= width;
                s.localPosition = p;
            }
        }
    }
}
