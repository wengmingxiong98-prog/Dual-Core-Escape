using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    /// <summary>主线任务的一步。</summary>
    public class QuestStep
    {
        public string title;
        public string hint;
        public int zone;
        public System.Func<bool> done;
        public bool completed;

        public QuestStep(int zone, string title, string hint, System.Func<bool> done)
        {
            this.zone = zone;
            this.title = title;
            this.hint = hint;
            this.done = done;
        }
    }

    /// <summary>支线任务：显示进度文字，可选择何时出现。</summary>
    public class SideQuest
    {
        public string title;
        public System.Func<string> progress;
        public System.Func<string> completionText;
        public System.Func<bool> visible;
        public System.Func<bool> done;
        public bool completed;
        public bool announced;
    }

    /// <summary>
    /// 任务系统：主线按顺序推进（越过某一步时，前面没做的步骤自动算完成，避免卡任务），
    /// 支线单独显示进度。完成时有提示音和横幅。按 J 打开完整任务日志。
    /// </summary>
    public class QuestSystem : MonoBehaviour
    {
        public static QuestSystem I { get; private set; }

        public readonly List<QuestStep> main = new List<QuestStep>();
        public readonly List<SideQuest> side = new List<SideQuest>();
        public int Current { get; private set; }
        public bool ShowLog => HUD.JournalOpen;
        public float ChangedAt { get; private set; } = -10f;

        void Awake() { I = this; }
        void OnDestroy() { if (I == this) I = null; }

        public QuestStep CurrentStep => Current < main.Count ? main[Current] : null;

        void Update()
        {
            if (HUD.Blocked) return;


            var gm = GameManager.I;
            if (gm == null || main.Count == 0) return;

            // 找到最靠后的已完成步骤（或玩家已经离开了它所在的区域）
            int furthest = -1;
            for (int i = main.Count - 1; i >= Current; i--)
            {
                var s = main[i];
                bool ok = s.completed || SafeCheck(s.done) || (gm.Zone > s.zone && s.zone >= 0);
                if (ok) { furthest = i; break; }
            }
            if (furthest >= Current)
            {
                var finished = main[furthest];
                for (int i = Current; i <= furthest; i++) main[i].completed = true;
                Current = furthest + 1;
                ChangedAt = Time.time;
                if (!gm.Finished)
                {
                    SoundManager.Play("quest");
                    var next = CurrentStep;
                    gm.ShowToast("Done: " + finished.title + (next != null ? "\nNext: " + next.title : ""), 3.5f);
                }
            }

            foreach (var q in side)
            {
                bool vis = q.visible == null || SafeCheck(q.visible);
                if (vis && !q.announced)
                {
                    q.announced = true;
                    SoundManager.Play("newquest");
                    gm.ShowToast("New side quest: " + q.title, 3f);
                }
                if (!q.completed && q.done != null && SafeCheck(q.done))
                {
                    q.completed = true;
                    SoundManager.Play("quest");
                    gm.ShowToast(q.completionText==null?"Side quest complete: " + q.title:SafeText(q.completionText), 3f);
                }
            }
        }

        static bool SafeCheck(System.Func<bool> f)
        {
            if (f == null) return false;
            try { return f(); }
            catch { return false; }
        }

        public static string SafeText(System.Func<string> f)
        {
            if (f == null) return "";
            try { return f(); }
            catch { return ""; }
        }
    }
}
