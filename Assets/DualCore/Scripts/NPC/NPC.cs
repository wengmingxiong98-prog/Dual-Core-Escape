using UnityEngine;

namespace DualCore
{
    /// <summary>
    /// 可对话的 NPC。对话内容由 lines(对话次数) 动态生成，所以能根据任务进度说不同的话；
    /// 头顶的“!”表示有新内容（attention 返回 true 时显示）。
    /// </summary>
    public class NPC : Interactable
    {
        public string displayName = "NPC";
        public Transform visual;
        public WorldLabel mark;
        public System.Func<int, Line[]> lines;
        public System.Action onDone;
        public System.Func<bool> attention;

        public int TalkCount { get; private set; }
        CastMotion motion;
        void OnDestroy() => motion?.Dispose();

        void Start()
        {
            if (visual) motion = new CastMotion(visual.GetComponentInChildren<SpriteRenderer>(), Random.value * 5f);
        }

        public override string Prompt => "[E] Talk to " + displayName + "";

        public override void Interact(PlayerController p)
        {
            var l = lines != null ? lines(TalkCount) : null;
            TalkCount++;
            DialogueSystem.I.Play(l, onDone);
        }

        void Update()
        {
            if (visual != null)
            {
                
                var p = PlayerController.Instance;
                if (p != null && Mathf.Abs(p.transform.position.x - transform.position.x) < 6f)
                {
                    float dir = Mathf.Sign(p.transform.position.x - transform.position.x);
                    visual.localScale = new Vector3(dir, 1f, 1f);
                }
            }
            motion?.Idle(Time.time);
            if (mark != null) mark.visible = attention != null ? attention() : TalkCount == 0;
        }
    }
}
