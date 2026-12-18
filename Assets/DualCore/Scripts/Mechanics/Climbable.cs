using UnityEngine;

namespace DualCore
{
    public enum ClimbKind { Ladder, Rope }

    /// <summary>
    /// 可攀爬区域（触发器）。梯子：连接固定楼层，按左右键离开；
    /// 绳子：可以停在任意高度，按住方向键 + 空格向侧面跳出。
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Climbable : MonoBehaviour
    {
        public ClimbKind kind = ClimbKind.Ladder;
        public float bottom;
        public float top;
        public RopeVisual rope;
    }
}
