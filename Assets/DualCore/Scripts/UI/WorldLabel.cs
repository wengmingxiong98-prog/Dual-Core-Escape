using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    /// <summary>挂在场景物体上的文字（教学提示牌、NPC 名字、头顶“!”），由 HUD 统一绘制。</summary>
    public class WorldLabel : MonoBehaviour
    {
        public static readonly List<WorldLabel> All = new List<WorldLabel>();

        public string text = "";
        public Color color = Color.white;
        public int fontSize = 15;
        public bool visible = true;
        public bool bob;

        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() { All.Remove(this); }
    }
}
