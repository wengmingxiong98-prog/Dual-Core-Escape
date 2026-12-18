using UnityEngine;

namespace DualCore
{
    /// <summary>蹦床：玩家落上去自动获得向上速度（在 PlayerController 里处理），这里负责动画和音效。</summary>
    public class Trampoline : MonoBehaviour
    {
        public float bounceVelocity = 24f;
        public Transform pad;
        float squash;

        public void Boing()
        {
            squash = 1f;
            GetComponentInParent<FactoryEffects>()?.Pulse(pad.position,new Color(.22f,1f,.76f));
            FX.Burst(pad.position,new Color(.28f,1f,.8f),10,3f,.07f,.34f);
            SoundManager.Play("bounce");
        }

        void Update()
        {
            if (pad == null) return;
            squash = Mathf.MoveTowards(squash, 0f, Time.deltaTime * 4f);
            float wobble = Mathf.Sin(squash * 20f) * squash;
            pad.localScale = new Vector3(1f + 0.15f * wobble, 1f - 0.5f * wobble, 1f);
        }
    }
}
