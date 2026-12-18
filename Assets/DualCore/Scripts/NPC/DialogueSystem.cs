using UnityEngine;

namespace DualCore
{
    [System.Serializable]
    public struct Line
    {
        public string speaker;
        public string text;
        public Line(string speaker, string text) { this.speaker = speaker; this.text = text; }
    }

    /// <summary>
    /// 对话框：打字机效果 + 每个角色不同音高的“哔哔”说话声。
    /// E 或 空格：文字没显示完就先显示完，显示完了就下一句。对话期间玩家不能移动。
    /// </summary>
    public class DialogueSystem : MonoBehaviour
    {
        public static DialogueSystem I { get; private set; }

        public float charsPerSecond = 30f;

        Line[] lines;
        int index;
        float shown;
        int lastBlip;
        System.Action onDone;
        bool active;
        int startFrame;
        float endTime = -10f;

        public static bool IsActive => I != null && I.active;
        public static bool BlocksInput => I != null && (I.active || Time.time - I.endTime < 0.2f);

        public Line Current => lines[index];
        public bool LineComplete => shown >= lines[index].text.Length;
        public string VisibleText
        {
            get
            {
                var t = lines[index].text;
                int n = Mathf.Clamp(Mathf.FloorToInt(shown), 0, t.Length);
                return t.Substring(0, n);
            }
        }

        void Awake() { I = this; }
        void OnDestroy() { if (I == this) I = null; }

        public void Play(Line[] newLines, System.Action done)
        {
            if (newLines == null || newLines.Length == 0)
            {
                if (done != null) done();
                return;
            }
            lines = newLines;
            index = 0;
            shown = 0f;
            lastBlip = 0;
            onDone = done;
            active = true;
            startFrame = Time.frameCount;
            SoundManager.Play("talk");
        }

        void Update()
        {
            if (HUD.Blocked) return;
            if (!active) return;
            var text = lines[index].text;
            if (shown < text.Length)
            {
                shown += charsPerSecond * Time.deltaTime;
                int c = Mathf.FloorToInt(shown);
                if (c - lastBlip >= 2)
                {
                    lastBlip = c;
                    SoundManager.Play("blip", 0.6f, PitchOf(lines[index].speaker) * Random.Range(0.94f, 1.06f));
                }
            }

            if (Time.frameCount == startFrame) return;
            if (GameInput.InteractPressed || GameInput.JumpPressed)
            {
                if (shown < text.Length)
                {
                    shown = text.Length;
                }
                else
                {
                    index++;
                    shown = 0f;
                    lastBlip = 0;
                    if (index >= lines.Length)
                    {
                        active = false;
                        endTime = Time.time;
                        var d = onDone;
                        onDone = null;
                        if (d != null) d();
                    }
                }
            }
        }

        public static Color ColorOf(string speaker)
        {
            switch (speaker)
            {
                case "Nova": return new Color(0.45f, 0.85f, 1f);
                case "Wrench": return new Color(1f, 0.7f, 0.3f);
                case "Dr. Lin": return new Color(0.55f, 1f, 0.6f);
                case "B-07": return new Color(1f, 0.92f, 0.35f);
                case "Dispatcher Q": return new Color(0.8f, 0.6f, 1f);
                case "Zero": return new Color(1f, 0.55f, 0.75f);
                default: return new Color(0.8f, 0.8f, 0.85f);
            }
        }

        public static float PitchOf(string speaker)
        {
            switch (speaker)
            {
                case "Nova": return 1.25f;
                case "Wrench": return 0.8f;
                case "Dr. Lin": return 1.1f;
                case "B-07": return 1.5f;
                case "Dispatcher Q": return 0.95f;
                case "Zero": return 1.35f;
                default: return 0.7f;
            }
        }
    }
}
