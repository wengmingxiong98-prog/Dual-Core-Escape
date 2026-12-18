using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    /// <summary>单向平台（可从下方穿过、站在上面）。攀爬时玩家会临时忽略它们，方便穿过楼板。</summary>
    public class OneWayPlatform : MonoBehaviour
    {
        static readonly List<Collider2D> all = new List<Collider2D>();
        Collider2D col;

        void OnEnable()
        {
            col = GetComponent<Collider2D>();
            if (col != null && !all.Contains(col)) all.Add(col);
        }

        void OnDisable()
        {
            if (col != null) all.Remove(col);
        }

        public static bool IsOneWay(Collider2D c)
        {
            return c != null && all.Contains(c);
        }

        public static void SetIgnore(Collider2D player, bool ignore)
        {
            for (int i = all.Count - 1; i >= 0; i--)
            {
                if (all[i] == null) { all.RemoveAt(i); continue; }
                Physics2D.IgnoreCollision(player, all[i], ignore);
            }
        }
    }
}
