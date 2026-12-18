using UnityEngine;

namespace DualCore
{
    /// <summary>进入新区域时显示区域名称横幅，并切换背景色。</summary>
    public class ZoneTrigger : MonoBehaviour
    {
        public int zone;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() != null && GameManager.I != null)
                GameManager.I.EnterZone(zone);
        }
    }
}
