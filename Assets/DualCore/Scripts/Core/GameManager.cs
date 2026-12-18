using UnityEngine;

namespace DualCore
{
    /// <summary>
    /// 全局状态：收集数量、能力、检查点、区域、提示消息、结局。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager I { get; private set; }

        public EnergyRun energy;
        public const int TotalChips = 3;

        [Header("Loot")]
        public int Gems;
        internal int pickupsTaken, pickupCount;
        internal bool runActive;
        void OnApplicationPause(bool paused){if(paused)RunSlot.Save(this);}
        void OnApplicationQuit(){RunSlot.Save(this);}
        public int TotalGems;
        public int Chips;

        [Header("Abilities")]
        public bool HasDoubleJump;
        public bool HasGloves;

        [Header("Progress")]
        public int Deaths;
        public float PlayTime;
        public bool Finished,AtExit,PersonalBest;
        public int ClearTime {get;private set;}
        public bool GemStar=>TotalGems>0 && Gems*2>=TotalGems;
        public int RunStars=>1+(GemStar?1:0)+(Deaths<=3?1:0);
        public bool LinQuestAccepted;
        public bool LinQuestDone;
        public Vector2 CheckpointPos;

        public int Zone = -1;
        public float ZoneBannerTime = -10f;

        public event System.Action OnRespawn;
        public event System.Action OnPuzzleReset;
        public event System.Action OnAbilityChanged;

        public static readonly string[] ZoneNames =
        {
            "01   Warehouse",
            "02   Service Shaft",
            "03   Scrap Yard",
            "04   Launch Lab",
            "05   Freight Bay",
            "06   Rooftop",
        };

        public static readonly string[] ZoneHints =
        {
            "Push crates and climb to the exit",
            "Grab the rope and choose a landing",
            "Jump when the board creaks",
            "Bounce up to the test deck",
            "Get the gloves and power the lift",
            "Dodge the lasers and reach the exit",
        };

        public static readonly Color[] ZoneColors =
        {
            new Color(0.10f, 0.11f, 0.15f),
            new Color(0.06f, 0.12f, 0.14f),
            new Color(0.14f, 0.11f, 0.09f),
            new Color(0.09f, 0.09f, 0.18f),
            new Color(0.13f, 0.10f, 0.10f),
            new Color(0.04f, 0.06f, 0.15f),
        };

        string toast;
        float toastUntil;

        public string Toast => Time.time < toastUntil ? toast : null;

        void Awake()
        {
            Journey.Read();
            I = this;
        }

        void OnDestroy()
        {
            if (I == this) I = null;
        }

        void Update()
        {
            if (HUD.Blocked) return;
            if (!Finished && !AtExit) PlayTime += Time.deltaTime;

            if (!Finished && GameInput.ResetPressed && !DialogueSystem.BlocksInput)
                ResetPuzzles();


        }

        public void ShowToast(string msg, float duration = 2.6f)
        {
            toast = msg;
            toastUntil = Time.time + duration;
        }

        public void SetCheckpoint(Vector2 pos)
        {
            CheckpointPos = pos;
            RunSlot.Save(this);
        }

        public void RaiseRespawn()
        {
            if (OnRespawn != null) OnRespawn();
        }

        public void ResetPuzzles()
        {
            if (OnPuzzleReset != null) OnPuzzleReset();
            SoundManager.Play("reset");
            ShowToast("Mechanisms reset");
        }

        public void EnterZone(int zone)
        {
            if (zone == Zone) return;
            Zone = zone;
            ZoneBannerTime = Time.time;
        }

        public void Collect(PickupKind kind, Vector2 pos)
        {
            switch (kind)
            {
                case PickupKind.Gem:
                    Gems++;
                    HUD.PingAt(pos,"+1",Pickup.ColorOf(kind));
                    SoundManager.Play("gem", 1f, Random.Range(0.97f, 1.04f));
                    break;

                case PickupKind.DataChip:
                    Chips++;
                    HUD.PingAt(pos,"+1",Pickup.ColorOf(kind));
                    SoundManager.Play("chip");
                    if (Chips >= TotalChips)
                        ShowToast("Data chip " + Chips + "/" + TotalChips + "  All found! Meet Dr. Lin on the roof.", 4f);
                    else
                        ShowToast("Data chip " + Chips + "/" + TotalChips, 2.6f);
                    break;

                case PickupKind.DoubleJumpCore:
                    HasDoubleJump = true;
                    SoundManager.Play("powerup");
                    HUD.Award(HUD.Skill.Jump);
                    SetCheckpoint(pos);
                    if (OnAbilityChanged != null) OnAbilityChanged();
                    break;

                case PickupKind.PowerGlove:
                    HasGloves = true;
                    SoundManager.Play("powerup");
                    HUD.Award(HUD.Skill.Push);
                    if (OnAbilityChanged != null) OnAbilityChanged();
                    break;
            }
        }

        public void Finish()
        {
            if (Finished) return;
            Finished = true;
            RunSlot.Complete(energy!=null);
            ClearTime=Mathf.Max(1,Mathf.RoundToInt(PlayTime*100));
            PersonalBest=Journey.Clear(energy!=null,ClearTime,RunStars);
            SoundManager.Play("win");
        }

        public string Rank()
        {
            int score = 0;
            if (energy ? energy.Secret : Chips >= TotalChips) score += 2;
            if (TotalGems > 0 && Gems >= TotalGems * 0.8f) score += 2;
            else if (TotalGems > 0 && Gems >= TotalGems * 0.5f) score += 1;
            if (Deaths <= 3) score += 2;
            else if (Deaths <= 10) score += 1;
            if (score >= 6) return "S";
            if (score >= 4) return "A";
            if (score >= 2) return "B";
            return "C";
        }
    }
}
