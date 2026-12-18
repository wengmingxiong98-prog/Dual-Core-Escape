using Part = DualCore.FactoryArt.Part;
using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    /// <summary>
    /// 用代码搭出整张《双核逃脱》地图（6 个区域，约 176 格宽）。
    /// 所有坐标都写在 BuildZoneX() 里，单位 = 1 个 Unity 格；改数字即可调关卡。
    /// 地面高度：区域1 y=0 → 区域3 y=7 → 区域4 平台 y=10.2 → 区域5 y=8/20 → 屋顶 y=20。
    ///
    /// 跳跃参考（默认手感）：普通跳约 2.8 格高、水平约 6 格；二段跳合计约 4.9 格高；蹦床约 8.9 格高。
    /// </summary>
    public partial class LevelBuilder : MonoBehaviour
    {
        public static LevelBuilder Instance { get; private set; }

        public const float LevelMinX = 0f;
        public const float LevelMaxX = 178f;

        Transform root;
        PhysicsMaterial2D noFriction, boxMat;
        GameManager gm;
        bool abanHintGiven;

        // 任务系统需要引用的关卡物体
        PressurePlate plate1;
        TiltPlank practicePlank;
        NPC aban, lin3, b07, dispatcherQ, zero, linRoof;
        Elevator cargoElevator;
        bool foundSecretLedge;

        // 各区域墙体颜色
        static readonly Color S1 = new Color(0.30f, 0.32f, 0.38f);
        static readonly Color S2 = new Color(0.24f, 0.34f, 0.36f);
        static readonly Color S3 = new Color(0.40f, 0.33f, 0.26f);
        static readonly Color S4 = new Color(0.30f, 0.31f, 0.48f);
        static readonly Color S5 = new Color(0.40f, 0.31f, 0.28f);
        static readonly Color S6 = new Color(0.26f, 0.28f, 0.38f);
        static readonly Color Wood = new Color(0.66f, 0.45f, 0.25f);
        static readonly Color Iron = new Color(0.45f, 0.48f, 0.55f);
        static readonly Color Warn = new Color(1f, 0.75f, 0.2f);
        static readonly Color Good = new Color(0.35f, 1f, 0.5f);
        static readonly Color Bad = new Color(1f, 0.35f, 0.35f);
        static readonly Color SignCol = new Color(0.85f, 0.9f, 1f, 0.92f);

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            root = transform;
            Build();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>结算后按 Enter：销毁整关并重新生成。</summary>
        public static bool Second {get;private set;}
        public static bool Direct {get;private set;}
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSelection(){Second=Direct=false;}
        public static void Restart()=>Load(false,false);
        public static void Load(bool second,bool direct=true)
        {
            Second=second;Direct=direct;
            var old = Instance;
            Instance = null;
            if(old){old.gameObject.SetActive(false);Destroy(old.gameObject);}
            new GameObject("[DualCore]").AddComponent<LevelBuilder>();
        }

        // ================================================================== 总装

        void Build()
        {
            noFriction = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
            boxMat = new PhysicsMaterial2D("Box") { friction = 0.6f, bounciness = 0f };

            gm = gameObject.AddComponent<GameManager>();
            gameObject.AddComponent<SoundManager>();
            gameObject.AddComponent<DialogueSystem>();
            gameObject.AddComponent<HUD>();
            gameObject.AddComponent<QuestSystem>();

            if(Second){BuildEnergy();return;}
            BuildBackground();
            BuildZone1();
            BuildZone2();
            BuildZone3();
            BuildZone4();
            BuildZone5();
            BuildZone6();
            BuildZoneTriggers();

            gm.TotalGems += 5; // 林博士的谢礼
            var player = CreatePlayer(new Vector2(2f, 0.65f));
            BuildQuests(player);
            gm.EnterZone(0);
            SetupCamera(player.transform);
            gameObject.AddComponent<FactoryEffects>();
        }

        // ================================================================== 区域 1：仓储入口
        // 出口门要靠压力板打开：一楼木箱可以直接推到压力板上；
        // 也可以把木箱推到梯子下垫脚爬上二楼（那里有数据芯片和宝石），再把二楼的箱子从缺口推下去压板。

        void BuildZone1()
        {
            Color c = S1;
            Solid(-2f, 42f, -3f, 0f, c, "Ground");
            Solid(-2f, 0f, 0f, 24f, c, "LeftWall");

            OneWay(9f, 20f, 6.5f, c);      // 二楼左段（梯子穿过这里）
            OneWay(21.5f, 27f, 6.5f, c);   // 二楼右段；中间 20~21.5 是推箱缺口
            Ladder(14f, 4.6f, 7.7f);       // 梯子底端偏高，必须踩箱子才够得着

            plate1 = Plate(20.75f, 0f, 2.5f);
            var door = Door(28.5f, 29.3f, 0f, 6.1f, c);
            Solid(28.5f, 29.3f, 6.1f, 24f, c, "DoorWall");
            plate1.Changed += door.SetOpen;

            Box(8f, 0f, 1.2f, false);
            Box(17f, 6.5f, 1.2f, false);

            Checkpoint(2f, 0f, true);
            Gem(11f, 2.6f);
            Gem(24.5f, 7.4f);
            Pick(PickupKind.DataChip, 10f, 7.3f);

            Sign(3.5f, 3.4f, "A / D  Move    Space  Jump");
            Sign(8f, 2.4f, "Walk into crates to push");
            Sign(14f, 3.9f, "Hold W to climb");
            Sign(20.75f, 1.7f, "Crate required");
            Sign(23.5f, 9.4f, "Drop a crate from above");
            Sign(31.5f, 2.6f, "R resets crates");

            aban = MakeNPC("Wrench", new Vector2(5.2f, 0f));
            aban.lines = n =>
            {
                if (n == 0)
                    return new[]
                    {
                        new Line("Wrench", "Nova! You're awake! The lab seals at dawn. We need to reach the roof."),
                        new Line("Wrench", "See the yellow plate on the right? A crate has to stay on it to open the door."),
                        new Line("Wrench", "Walk into this wooden crate to push it all the way to the plate."),
                        new Line("Nova", "What about upstairs? I can't reach the ladder."),
                        new Line("Wrench", "Push the crate under it. Stand on top, hold W and jump. A researcher lost a chip up there."),
                        new Line("Wrench", "Drop the other crate through the gap onto the plate. Press R if it gets stuck. Zero is on the roof."),
                    };
                if (gm.Chips == 0 && !abanHintGiven)
                {
                    abanHintGiven = true;
                    return new[] { new Line("Wrench", "Look for a green chip upstairs on the left. The researchers need it.") };
                }
                return new[] { new Line("Wrench", "Go on! See you on the roof.") };
            };
            aban.attention = () => aban.TalkCount == 0;
        }

        // ================================================================== 区域 2：维修竖井
        // 高墙挡路 → 抓绳爬到中段向右跳上维修平台；爬到绳顶拿宝石；从绳顶向左跳到隐藏平台拿芯片

        void BuildZone2()
        {
            Color c = S2;
            Solid(42f, 57f, 0f, 7f, c, "TallWall");           // 墙 + 区域 3 的地面
            Solid(34f, 44f, 13f, 15f, c, "ShaftCeiling");
            Solid(35.5f, 38.5f, 10f, 10.5f, c, "SecretLedge");
            Rope(40.5f, 0.4f, 13f);

            Gem(40.5f, 12.35f);
            Pick(PickupKind.DataChip, 36.8f, 11.2f);
            Gem(48f, 8.2f);

            Sign(38.2f, 3.2f, "W  Grab    W / S  Climb\nD + Space  Jump right");
            Sign(37f, 7.6f, "Look left at the top", new Color(0.7f, 0.75f, 0.85f, 0.7f));
        }

        // ================================================================== 区域 3：废料处理区
        // 林博士 → 浅坑上的练习木板 → 逆向传送带 → 检查点 → 真正的地刺 + 倾斜木板

        void BuildZone3()
        {
            Color c = S3;
            Solid(57f, 61f, 0f, 5.5f, c, "PracticePit");
            Solid(61f, 63f, 0f, 7f, c);
            Solid(63f, 70f, 0f, 6.6f, c);
            Conveyor(63f, 70f, 7f, -2.6f);
            Solid(70f, 74f, 0f, 7f, c);
            Solid(74f, 81f, 0f, 3f, c, "SpikePitFloor");
            Spikes(74f, 81f, 3f);
            Solid(81f, 86f, 0f, 7f, c, "RightBank");

            practicePlank = Plank(57f, 7f, 3.2f);   // 练习木板：下面是安全浅坑
            Plank(75f, 7f, 4f);     // 地刺木板：左岸要跳上去，右岸在 81
            Checkpoint(72f, 7f, false);

            Gem(65f, 9.4f);
            Gem(68.5f, 9.4f);

            Sign(59f, 9.4f, "Practice: tilting board");
            Sign(66.5f, 8.3f, "Belt runs left");
            Sign(77.5f, 10.4f, "Jump on the creak!");
            Sign(77.5f, 4.8f, "Spikes", Bad);

            var lin = lin3 = MakeNPC("Dr. Lin", new Vector2(54.5f, 7f));
            lin.lines = n =>
            {
                var list = new List<Line>();
                if (!gm.LinQuestAccepted)
                {
                    list.Add(new Line("Dr. Lin", "Wait! Are you Core A? Thank goodness something still works."));
                    list.Add(new Line("Dr. Lin", "The old boards over the scrap pit tip toward the spikes when you step on them."));
                    list.Add(new Line("Dr. Lin", "Jump the instant you hear a creak. Try it over the shallow pit on the left."));
                    list.Add(new Line("Dr. Lin", "Five years of research are on three chips scattered around this building."));
                    list.Add(new Line("Dr. Lin", "Could you find them for me? I'll take the vent to the roof and wait there."));
                    list.Add(new Line("Nova", "Count on me!"));
                }
                else
                {
                    list.Add(new Line("Dr. Lin", "You found " + gm.Chips + "/3 chips. Check high ledges and the top of the rope. See you on the roof!"));
                }
                return list.ToArray();
            };
            lin.onDone = () =>
            {
                if (gm.LinQuestAccepted) return;
                gm.LinQuestAccepted = true;
                gm.ShowToast("Find 3 chips for Dr. Lin on the roof", 4f);
                SoundManager.Play("checkpoint");
            };
            lin.attention = () => !gm.LinQuestAccepted;
        }

        // ================================================================== 区域 4：弹射测试室
        // 落进测试室 → 蹦床把人弹上宽平台 → 拿二段跳核心 → 马上用二段跳越过断口

        void BuildZone4()
        {
            Color c = S4;
            Solid(86f, 103f, 0f, 2f, c, "RoomFloor");
            Solid(103f, 104f, 0f, 13.5f, c, "RoomRightWall");
            Solid(86f, 104f, 19f, 21f, c, "RoomCeiling");
            Solid(103f, 112f, 13.5f, 14f, c, "UpperDeck");
            OneWay(88.5f, 100f, 10.2f, c); // 宽平台：可以从下面穿上去

            Trampoline(89.5f, 92f, 2f);
            Pick(PickupKind.DoubleJumpCore, 96f, 10.95f);

            Gem(90.75f, 5.5f);
            Gem(91.5f, 8f);
            Gem(93f, 11f);

            Sign(90.75f, 4.3f, "Land here to bounce");
            Sign(101.5f, 12.8f, "Space again in midair");
            Sign(94.5f, 17.5f, "Launch Lab  B", new Color(0.6f, 0.6f, 0.8f, 0.6f));

            b07 = MakeNPC("B-07", new Vector2(98.6f, 10.2f));
            bool djExplained = false;
            b07.lines = n =>
            {
                if (!gm.HasDoubleJump)
                    return new[]
                    {
                        new Line("B-07", "Beep! Welcome to the Launch Lab!"),
                        new Line("B-07", "Take the Double Jump Core in the middle of this deck. I've tested it three hundred times."),
                    };
                djExplained = true;
                return new[]
                {
                    new Line("B-07", "Double Jump Core installed!"),
                    new Line("B-07", "Press Space again in midair. Save the second jump for when you need it."),
                    new Line("B-07", "Try the gap to your right. The bounce pad will catch you if you fall."),
                };
            };
            b07.attention = () => b07.TalkCount == 0 || (gm.HasDoubleJump && !djExplained);
        }

        // ================================================================== 区域 5：货运机房
        // 推不动的铁箱 → 二段跳上维修台拿动力手套 → 推铁箱压电源板 → 进轿厢按 E 上升
        // 支线：二段跳上移动平台 → 再二段跳到高处拿第 3 枚芯片

        void BuildZone5()
        {
            Color c = S5;
            Solid(104f, 134f, 0f, 8f, c, "CargoFloor");
            Solid(104f, 133f, 19.5f, 21.5f, c, "CargoCeiling");
            Solid(134f, 137f, 0f, 7.6f, c, "ShaftBase");
            Solid(137f, 138f, 0f, 16f, c, "ShaftRightWall");
            Solid(124f, 126.5f, 11.9f, 12.3f, c, "GloveStand");
            Solid(115f, 118f, 15.9f, 16.3f, c, "ChipLedge");

            Box(118f, 8f, 1.6f, true);
            var plate = Plate(128.25f, 8f, 2.5f);
            Pick(PickupKind.PowerGlove, 125.25f, 12.9f);
            Pick(PickupKind.DataChip, 116.5f, 17.0f);
            MovingPlat(new Vector2(114.5f, 11.8f), new Vector2(121f, 11.8f), 2.5f);

            var elevator = cargoElevator = MakeElevator(135.5f, 7.8f, 19.8f, 3f);
            plate.Changed += elevator.SetPowered;
            ElevatorCallButton(elevator, new Vector2(132.4f, 8f), 0);
            ElevatorCallButton(elevator, new Vector2(139.5f, 20f), 1);

            Checkpoint(113.5f, 8f, false);
            Gem(108f, 15.5f);
            Gem(120f, 14.6f);

            Sign(118f, 10.8f, "Power Gloves required");
            Sign(128.25f, 9.5f, "Power plate");
            Sign(125.25f, 14.4f, "Workshop");
            Sign(131f, 12f, "Power up, then E inside");
            Sign(107.5f, 10.2f, "R resets crates and lift");

            var q = dispatcherQ = MakeNPC("Dispatcher Q", new Vector2(110f, 8f));
            q.lines = n =>
            {
                if (!gm.HasGloves)
                    return new[]
                    {
                        new Line("Dispatcher Q", "The lift is down. Push that heavy steel crate onto the plate to restore power."),
                        new Line("Nova", "But it won't budge!"),
                        new Line("Dispatcher Q", "You'll need Power Gloves. Double jump to the workshop above you on the right."),
                        new Line("Dispatcher Q", "When the light turns green, press E inside. Use the call button below if you jump out."),
                        new Line("Dispatcher Q", "I saw a chip on the ledge above the moving platform."),
                    };
                if (!elevator.Powered)
                    return new[] { new Line("Dispatcher Q", "Got the gloves? Push the steel crate onto the power plate.") };
                return new[] { new Line("Dispatcher Q", "Green light! Press E inside the lift to reach the roof.") };
            };
        }

        // ================================================================== 区域 6：屋顶逃生通道
        // 观察两道错开的激光 → 安全平台 → 最后一块地刺木板（可以补二段跳）→ 林博士交芯片 → 零号 → 逃生门

        void BuildZone6()
        {
            Color c = S6;
            Solid(137f, 154f, 16f, 20f, c, "Roof");
            Solid(143f, 151f, 25f, 27f, c, "LaserHousing");
            Solid(154f, 164f, 13f, 15f, c, "RoofPitFloor");
            Spikes(154f, 164f, 15f);
            Solid(164f, 176f, 13f, 21f, c, "EscapeDeck");
            Solid(176f, 178f, 13f, 40f, c, "RightWall");

            Checkpoint(140f, 20f, false);
            Laser(145f, 20f, 25f, 0f);
            Laser(148.5f, 20f, 25f, 1.5f);
            Checkpoint(152f, 20f, false);
            Plank(155f, 20f, 4f);

            Gem(146.75f, 21.3f);
            Gem(160.5f, 23.2f);

            Sign(141.5f, 23.4f, "Wait for the lasers to fade");
            Sign(157f, 23.8f, "Jump again as it tips");

            // 逃生门
            var doorGo = new GameObject("EscapeDoor");
            doorGo.transform.SetParent(root, false);
            doorGo.transform.position = new Vector3(172.5f, 21f, 0f);
            var panel=factory.Place(doorGo.transform,Part.Exit,0,1.7f,2.56f,3.4f,-4);
            var escape = doorGo.AddComponent<EscapeDoor>();
            escape.panel = panel;
            escape.radius = 1.8f;
            escape.promptOffset = new Vector2(0f, 3.9f);
            Sign(172.5f, 25.3f, "EXIT", Good);

            // 零号（B 号核心）
            zero = MakeNPC("Zero", new Vector2(168.8f, 21f));
            zero.lines = n =>
            {
                if (n == 0)
                    return new[]
                    {
                        new Line("Zero", "Core A! You made it. I'm Core B. Call me Zero."),
                        new Line("Zero", "The lock needs both cores. That's why I waited here."),
                        new Line("Zero", "Lasers, spikes, rotten boards... You got past all of them?"),
                        new Line("Zero", "Open the door when you're ready."),
                    };
                return new[] { new Line("Zero", "The exit is right behind me.") };
            };

            // 林博士（交芯片）
            var lin = linRoof = MakeNPC("Dr. Lin", new Vector2(166.4f, 21f));
            lin.lines = n =>
            {
                if (gm.LinQuestDone)
                    return new[] { new Line("Dr. Lin", "My research is safe. Thank you. Let's go!") };
                if (gm.Chips >= GameManager.TotalChips)
                    return new[]
                    {
                        new Line("Dr. Lin", "All three chips... Five years of work, right here."),
                        new Line("Dr. Lin", "Thank you, Nova. I found these gems on my way up. They're yours."),
                        new Line("Dr. Lin", "Take me with you when the door opens!"),
                    };
                return new[]
                {
                    new Line("Dr. Lin", "You made it! You found " + gm.Chips + "/3 chips..."),
                    new Line("Dr. Lin", "Getting out alive comes first. Next time, check above the ladder, the rope and the freight bay."),
                };
            };
            lin.onDone = () =>
            {
                if (gm.LinQuestDone || gm.Chips < GameManager.TotalChips) return;
                gm.LinQuestDone = true;
                gm.Gems += 5;
                Journey.Remember(false,gm.TotalGems-5,5);
                gm.ShowToast("Dr. Lin: +5 gems    Secret ending unlocked", 4f);
                SoundManager.Play("powerup");
                FX.Burst(lin.transform.position + Vector3.up, new Color(1f, 0.35f, 0.85f), 20, 4f, 0.14f, 0.7f);
            };
            lin.attention = () => !gm.LinQuestDone && (lin.TalkCount == 0 || gm.Chips >= GameManager.TotalChips);
        }

        // ================================================================== 区域触发器 / 背景

        void BuildZoneTriggers()
        {
            float[] edges = { -2f, 34f, 52f, 85f, 104f, 138f, 178f };
            for (int i = 0; i < 6; i++)
            {
                var go = new GameObject("Zone" + (i + 1));
                go.transform.SetParent(root, false);
                go.transform.position = new Vector3((edges[i] + edges[i + 1]) / 2f, 15f, 0f);
                var bc = go.AddComponent<BoxCollider2D>();
                bc.isTrigger = true;
                bc.size = new Vector2(edges[i + 1] - edges[i], 50f);
                go.AddComponent<ZoneTrigger>().zone = i;
            }
        }

        FactoryArt factory;
        void BuildBackground()
        {
            factory=gameObject.AddComponent<FactoryArt>();
        }

        void BuildQuests(PlayerController player)
        {
            var qs = QuestSystem.I;
            var p = player.transform;
            System.Func<float> px = () => p.position.x;
            System.Func<float> py = () => p.position.y;

            // 区域 1
            qs.main.Add(new QuestStep(0, "Talk to Wrench", "Press E near the mechanic in orange.", () => aban.TalkCount > 0));
            qs.main.Add(new QuestStep(0, "Weigh down the plate", "Push the crate right onto the plate or drop one from upstairs.", () => plate1.Pressed));
            qs.main.Add(new QuestStep(0, "Pass the gate", "Keep a crate on the plate and walk under the door.", () => px() > 29.8f));
            // 区域 2
            qs.main.Add(new QuestStep(1, "Climb the rope", "Hold W to grab and climb. Jump right with D + Space.", () => px() > 42.3f && py() > 7.3f));
            // 区域 3
            qs.main.Add(new QuestStep(2, "Talk to Dr. Lin", "Find the researcher in a white coat.", () => gm.LinQuestAccepted));
            qs.main.Add(new QuestStep(2, "Try the tilt board", "Step on the board over the shallow pit. Listen for a creak.", () => practicePlank.Triggered));
            qs.main.Add(new QuestStep(2, "Cross the belt", "Hold D against the belt to reach the checkpoint.", () => px() > 71.5f));
            qs.main.Add(new QuestStep(2, "Clear the spikes", "Land on the board. Jump right when it creaks.", () => px() > 81.3f && py() > 6.5f));
            // 区域 4
            qs.main.Add(new QuestStep(3, "Reach the test deck", "Land on the green pad. Steer in midair.", () => py() > 10.4f && px() > 88f && px() < 101f));
            qs.main.Add(new QuestStep(3, "Get Double Jump", "Grab the orange core in the middle.", () => gm.HasDoubleJump));
            qs.main.Add(new QuestStep(3, "Jump the gap", "Press Space again near the top of your jump.", () => px() > 103.2f && py() > 13.8f));
            // 区域 5
            qs.main.Add(new QuestStep(4, "Talk to Q", "Find the purple headset at the freight bay entrance.", () => dispatcherQ.TalkCount > 0));
            qs.main.Add(new QuestStep(4, "Get Power Gloves", "Double jump up and right from the steel crate.", () => gm.HasGloves));
            qs.main.Add(new QuestStep(4, "Power the lift", "Push steel onto the plate. Look for a green light. R resets.", () => cargoElevator.Powered));
            qs.main.Add(new QuestStep(4, "Ride to the roof", "Press E inside. Use the call button if the lift is away.", () => py() > 19.5f && px() > 133.5f));
            // 区域 6
            qs.main.Add(new QuestStep(5, "Pass both lasers", "Wait for each beam to fade. Rest in the safe gap.", () => px() > 150f));
            qs.main.Add(new QuestStep(5, "Cross the last board", "Double jump if the board starts to sink.", () => px() > 164.2f && py() > 20.5f));
            qs.main.Add(new QuestStep(5, "Meet Zero", "Look for a red scarf at the exit.", () => zero.TalkCount > 0));
            qs.main.Add(new QuestStep(5, "Open the exit", "Press E by the door.", () => gm.Finished));

            // 支线
            qs.side.Add(new SideQuest
            {
                title = "Dr. Lin's Research",
                progress = () => gm.LinQuestDone ? "Delivered to Dr. Lin" :
                    (gm.Chips >= GameManager.TotalChips ? "3/3  Meet Dr. Lin on the roof" : "Data chip " + gm.Chips + "/3"),
                visible = () => gm.LinQuestAccepted || gm.Chips > 0,
                done = () => gm.LinQuestDone,
            });
            qs.side.Add(new SideQuest
            {
                title = "Shaft Secret",
                progress = () => foundSecretLedge ? "Hidden ledge found" : "Look left at the top of the rope",
                visible = () => gm.Zone >= 1,
                done = () =>
                {
                    if (!foundSecretLedge && px() > 35.3f && px() < 38.7f && py() > 10.3f && py() < 12.5f) foundSecretLedge = true;
                    return foundSecretLedge;
                },
            });
            qs.side.Add(new SideQuest
            {
                title = "Gem Hunt",
                progress = () => "Gems " + gm.Gems + "/" + gm.TotalGems,
                visible = () => gm.Gems > 0,
                done = () => gm.Gems >= gm.TotalGems,
            });
        }

        // ================================================================== 玩家与相机

        PlayerController CreatePlayer(Vector2 pos)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
            var bc = go.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(0.6f, 1.0f);
            bc.edgeRadius = 0.05f;          // 圆角，避免卡在地块接缝
            bc.sharedMaterial = noFriction;
            return go.AddComponent<PlayerController>();
        }

        void SetupCamera(Transform player)
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var cg = new GameObject("Main Camera");
                cg.tag = "MainCamera";
                cam = cg.AddComponent<Camera>();
                cg.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 7f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            var follow = cam.GetComponent<CameraFollow>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
            follow.target = player;
            follow.minX = LevelMinX;
            follow.maxX = LevelMaxX;
            follow.Snap();
        }

        // ================================================================== 搭建工具

        GameObject Solid(float x0, float x1, float y0, float y1, Color c, string name = "Solid")
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, 0f);
            var size = new Vector2(x1 - x0, y1 - y0);
            factory.Deck(go.transform,size.x,size.y);
            go.AddComponent<BoxCollider2D>().size=size;
            return go;
        }

        void OneWay(float x0, float x1, float yTop, Color c)
        {
            const float t = 0.4f;
            var go = new GameObject("OneWay");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3((x0 + x1) / 2f, yTop - t / 2f, 0f);
            var size = new Vector2(x1 - x0, t);
            factory.Deck(go.transform,size.x,t,true);
            var bc = go.AddComponent<BoxCollider2D>();
            bc.size = size;
            bc.usedByEffector = true;
            var eff = go.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true;
            eff.surfaceArc = 170f;
            go.AddComponent<OneWayPlatform>();
        }

        void Box(float x, float floorY, float size, bool heavy)
        {
            var go = new GameObject(heavy ? "HeavyIronBox" : "WoodBox");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, floorY + size / 2f, 0f);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.mass = heavy ? 8f : 3f;
            rb.gravityScale = 3f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            var bc = go.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(size - 0.04f, size - 0.04f);
            bc.edgeRadius = 0.02f;
            bc.sharedMaterial = boxMat;
            factory.Place(go.transform,heavy?Part.Iron:Part.Wood,0,0,size,size,3);
            go.AddComponent<PushBox>().heavy = heavy;
        }

        PressurePlate Plate(float x, float floorY, float width)
        {
            var go = new GameObject("PressurePlate");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, floorY, 0f);
            factory.Place(go.transform,Part.Spring,0,-.018f,width+.22f,.28f,2);
            var top=factory.Place(go.transform,Part.Plate,0,.23f,width+.22f,.24f,3);
            var lamp = Art.Quad("Plate indicator",go.transform,new Vector2(0,-.035f),new Vector2(.36f,.09f),Bad,4);
            var p = go.AddComponent<PressurePlate>();
            p.detectSize = new Vector2(width, 0.8f);
            p.top = top;
            p.lamp = lamp;
            return p;
        }

        SlidingDoor Door(float x0, float x1, float y0, float y1, Color c)
        {
            var go = new GameObject("ExitDoor");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, 0f);
            var size = new Vector2(x1 - x0, y1 - y0);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            go.AddComponent<BoxCollider2D>().size = size;
            // Separate hydraulic sections move together with the existing collision body.
            int sections=Mathf.Max(1,Mathf.RoundToInt(size.y/(size.x*1.95f)));
            float step=size.y/sections;
            for(int i=0;i<sections;i++)
                factory.Place(go.transform,Part.Gate,0,(i+.5f)*step-size.y*.5f,size.x,step+.012f,-1);
            var d = go.AddComponent<SlidingDoor>();
            d.openHeight = size.y + 0.1f;
            return d;
        }

        void Ladder(float x, float y0, float y1)
        {
            var go = new GameObject("Ladder");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, (y0 + y1) / 2f, 0f);
            float h = y1 - y0;
            var bc = go.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(0.8f, h);
            var cl = go.AddComponent<Climbable>();
            cl.kind = ClimbKind.Ladder;
            cl.bottom = y0;
            cl.top = y1;
            int count=Mathf.Max(1,Mathf.RoundToInt(h/1.27f));
            float length=h/count;
            for(int i=0;i<count;i++)
                factory.Place(go.transform,Part.Ladder,0,-h/2+(i+.5f)*length,.82f,length+.012f,-2);
        }

        void Rope(float x, float y0, float y1)
        {
            var go = new GameObject("Rope");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, (y0 + y1) / 2f, 0f);
            float h = y1 - y0;
            var bc = go.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(0.7f, h);
            var cl = go.AddComponent<Climbable>();
            cl.kind = ClimbKind.Rope;
            cl.bottom = y0;
            cl.top = y1;
            var rv = go.AddComponent<RopeVisual>();
            int n = Mathf.CeilToInt(h / 0.4f);
            var segs = new Transform[n];
            for (int i = 0; i < n; i++)
            {
                float y = h / 2f - 0.2f - i * 0.4f;
                segs[i]=factory.Place(go.transform,Part.Rope,0,y,.16f,.433f,-2).transform;
            }
            rv.segments = segs;
            cl.rope = rv;
            Art.Quad("Hook", go.transform, new Vector2(0f, h / 2f + 0.05f), new Vector2(0.5f, 0.15f), Iron, -1);
        }

        void Spikes(float x0, float x1, float baseY)
        {
            var go = new GameObject("Spikes");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3((x0 + x1) / 2f, baseY + 0.3f, 0f);
            float w = x1 - x0;
            var bc = go.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(w, 0.55f);
            go.AddComponent<Hazard>();
            int count=Mathf.Max(1,Mathf.RoundToInt(w/1.6f));
            for(int i=0;i<count;i++)
                factory.Place(go.transform,Part.Spikes,-w/2+(i+.5f)*w/count,0,w/count,.6f,2);
        }

        TiltPlank Plank(float hingeX, float topY, float length)
        {
            var go = new GameObject("TiltPlank");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(hingeX, topY - 0.15f, 0f);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            var board = new GameObject("Board");
            board.transform.SetParent(go.transform, false);
            board.transform.localPosition = new Vector3(length / 2f, 0f, 0f);
            board.AddComponent<BoxCollider2D>().size = new Vector2(length, 0.3f);
            var plankSprite = Art.Load("plank", 64f, new Vector2(0.5f, 0.5f));
            if (plankSprite != null)
            {
                Art.AddSprite(board, plankSprite, Color.white, 2, new Vector2(length, 0.3f));
            }
            else
            {
                Art.AddSprite(board, Art.Square, Wood, 2, new Vector2(length, 0.3f));
                Art.Quad("Grain", board.transform, new Vector2(0f, 0.02f), new Vector2(length - 0.2f, 0.04f), Art.Darken(Wood, 0.25f), 3);
            }
            Art.Quad("Crack", board.transform, new Vector2(length / 2f - 0.5f, 0f), new Vector2(0.06f, 0.3f), Art.Darken(Wood, 0.6f), 3).transform.localRotation = Quaternion.Euler(0, 0, 25f);
            Art.Quad("Crack2", board.transform, new Vector2(length / 2f - 0.8f, 0.03f), new Vector2(0.05f, 0.22f), Art.Darken(Wood, 0.6f), 3).transform.localRotation = Quaternion.Euler(0, 0, -20f);

            Art.Dot("Hinge", go.transform, Vector2.zero, 0.3f, Iron, 4);
            return go.AddComponent<TiltPlank>();
        }

        void Trampoline(float x0, float x1, float floorY)
        {
            var go = new GameObject("Trampoline");
            go.transform.SetParent(root, false);
            float w = x1 - x0;
            go.transform.position = new Vector3((x0 + x1) / 2f, floorY + 0.2f, 0f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(w, 0.4f);
            Art.AddSprite(go, Art.Square, new Color(0.25f, 0.25f, 0.3f), 2, new Vector2(w, 0.4f));
            var pad = new GameObject("PadPivot").transform;
            pad.SetParent(go.transform, false);
            pad.localPosition = new Vector3(0f, 0.2f, 0f);
            Art.Quad("Pad", pad, new Vector2(0f, 0.05f), new Vector2(w - 0.2f, 0.12f), new Color(0.3f, 0.95f, 0.6f), 3);
            var t = go.AddComponent<Trampoline>();
            t.pad = pad;
            t.bounceVelocity = 24f;
        }

        void Conveyor(float x0, float x1, float topY, float speed)
        {
            var go = new GameObject("Conveyor");
            go.transform.SetParent(root, false);
            float w = x1 - x0;
            go.transform.position = new Vector3((x0 + x1) / 2f, topY - 0.2f, 0f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(w, 0.4f);
            Art.AddSprite(go, Art.Square, new Color(0.15f, 0.15f, 0.17f), 1, new Vector2(w, 0.4f));
            var belt = go.AddComponent<ConveyorBelt>();
            belt.speed = speed;
            belt.width = w;
            for (float x = -w / 2f; x < w / 2f; x += 0.6f)
                belt.stripes.Add(Art.Quad("Stripe", go.transform, new Vector2(x, 0.12f), new Vector2(0.25f, 0.1f), Warn, 2).transform);
            Art.Dot("RollerL", go.transform, new Vector2(-w / 2f, 0f), 0.4f, Iron, 3);
            Art.Dot("RollerR", go.transform, new Vector2(w / 2f, 0f), 0.4f, Iron, 3);
        }

        void MovingPlat(Vector2 a, Vector2 b, float width)
        {
            var go = new GameObject("MovingPlatform");
            go.transform.SetParent(root, false);
            go.transform.position = a;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            go.AddComponent<BoxCollider2D>().size = new Vector2(width, 0.4f);
            factory.Deck(go.transform,width,.4f,true);
            var mp = go.AddComponent<MovingPlatform>();
            mp.a = a;
            mp.b = b;
            mp.speed = 2f;
        }

        Elevator MakeElevator(float x, float bottomY, float topY, float width)
        {
            // 竖井背景 + 钢缆
            Art.Quad("ShaftBack", root, new Vector2(x, (bottomY + topY) / 2f + 1f), new Vector2(width, topY - bottomY + 4f), new Color(0f, 0f, 0f, 0.25f), -60);
            Art.Quad("Cable", root, new Vector2(x, (bottomY + 24f) / 2f), new Vector2(0.08f, 24f - bottomY), new Color(0.5f, 0.5f, 0.55f), -59);

            var go = new GameObject("ElevatorCar");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, bottomY, 0f);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            go.AddComponent<BoxCollider2D>().size = new Vector2(width, 0.4f);
            Art.AddSprite(go, Art.Square, Iron, 2, new Vector2(width, 0.4f));
            Art.Quad("PostL", go.transform, new Vector2(-width / 2f + 0.06f, 1.3f), new Vector2(0.12f, 2.4f), Art.Darken(Iron, 0.2f), -3);
            Art.Quad("PostR", go.transform, new Vector2(width / 2f - 0.06f, 1.3f), new Vector2(0.12f, 2.4f), Art.Darken(Iron, 0.2f), -3);
            Art.Quad("Roof", go.transform, new Vector2(0f, 2.5f), new Vector2(width, 0.12f), Art.Darken(Iron, 0.2f), -3);
            var lamp = Art.Dot("Lamp", go.transform, new Vector2(0f, 2.25f), 0.25f, Bad, -2);

            var e = go.AddComponent<Elevator>();
            e.bottomY = bottomY;
            e.topY = topY;
            e.speed = 3f;
            e.lamps.Add(lamp);

            var car = go.AddComponent<ElevatorCar>();
            car.elevator = e;
            car.promptOffset = new Vector2(0f, 3.1f);
            return e;
        }

        void ElevatorCallButton(Elevator e, Vector2 pos, int stop)
        {
            var go = new GameObject("ElevatorButton");
            go.transform.SetParent(root, false);
            go.transform.position = pos;
            Art.Quad("Post", go.transform, new Vector2(0f, 0.55f), new Vector2(0.12f, 1.1f), Iron, -2);
            Art.Quad("Box", go.transform, new Vector2(0f, 1.2f), new Vector2(0.5f, 0.5f), Art.Darken(Iron, 0.3f), -2);
            var lamp = Art.Dot("Lamp", go.transform, new Vector2(0f, 1.2f), 0.25f, Bad, -1);
            e.lamps.Add(lamp);
            var b = go.AddComponent<ElevatorButton>();
            b.elevator = e;
            b.stop = stop;
            b.radius = 1.4f;
            b.promptOffset = new Vector2(0f, 2f);
        }

        void Laser(float x, float y0, float y1, float offset)
        {
            var root2 = new GameObject("Laser");
            root2.transform.SetParent(root, false);
            root2.transform.position = new Vector3(x, (y0 + y1) / 2f, 0f);
            float h = y1 - y0;
            Art.Quad("EmitterTop", root2.transform, new Vector2(0f, h / 2f - 0.15f), new Vector2(0.6f, 0.3f), new Color(0.3f, 0.3f, 0.35f), 3);
            Art.Quad("EmitterBottom", root2.transform, new Vector2(0f, -h / 2f + 0.12f), new Vector2(0.6f, 0.24f), new Color(0.3f, 0.3f, 0.35f), 3);
            var beam = Art.AddSprite(root2, Art.Square, Bad, 2, new Vector2(0.22f, h));
            var bc = root2.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(0.3f, h);
            root2.AddComponent<Hazard>();
            var lg = root2.AddComponent<LaserGate>();
            lg.beam = beam;
            lg.hurt = bc;
            lg.height = h;
            lg.offset = offset;
        }

        void Checkpoint(float x, float floorY, bool activateNow, float triggerHeight=3f)
        {
            var go = new GameObject("Checkpoint");
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, floorY, 0f);
            factory.Place(go.transform,Part.Beacon,0,1.06f,1.02f,2.12f,-2);
            var lamp=Art.Dot("Lamp",go.transform,new Vector2(0,1.68f),.29f,new Color(.22f,.29f,.38f),-1);
            var bc = go.AddComponent<BoxCollider2D>();
            bc.isTrigger = true;
            bc.size = new Vector2(1.2f, triggerHeight);
            bc.offset = new Vector2(0f, triggerHeight*.5f);
            var cp = go.AddComponent<Checkpoint>();
            cp.lamp = lamp;
            if (activateNow) cp.Activate(false);
        }

        void Gem(float x, float y)
        {
            var go = PickupBase("Gem", x, y, 0.35f);
            factory.Place(go.transform,Part.Gem,0,0,.46f,.59f,6);
            go.AddComponent<Pickup>().Init(PickupKind.Gem);
        }

        void Pick(PickupKind kind, float x, float y)
        {
            var go = PickupBase(kind.ToString(), x, y, 0.45f);

            switch (kind)
            {
                case PickupKind.DataChip:
                    factory.Place(go.transform,Part.Chip,0,0,.72f,.71f,6);
                    Sign(x, y + 0.75f, "Data Chip", new Color(0.5f, 1f, 0.6f, 0.8f), 13, go.transform);
                    break;
                case PickupKind.DoubleJumpCore:
                    factory.Place(go.transform,Part.Core,0,0,.85f,.84f,6);
                    Sign(x, y + 0.9f, "Double Jump Core", Warn, 14, go.transform);
                    break;
                case PickupKind.PowerGlove:
                    factory.Place(go.transform,Part.Glove,0,0,.64f,.83f,6);
                    Sign(x, y + 0.8f, "Power Gloves", Warn, 14, go.transform);
                    break;
            }
            go.AddComponent<Pickup>().Init(kind);
        }

        GameObject PickupBase(string name, float x, float y, float radius)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.position = new Vector3(x, y, 0f);
            var cc = go.AddComponent<CircleCollider2D>();
            cc.isTrigger = true;
            cc.radius = radius;
            return go;
        }

        void Sign(float x, float y, string text)
        {
            Sign(x, y, text, SignCol, 15, null);
        }

        void Sign(float x, float y, string text, Color color, int size = 15, Transform parent = null)
        {
            var go = new GameObject("Sign");
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.position = new Vector3(x, y, 0f);
            var wl = go.AddComponent<WorldLabel>();
            wl.text = text;
            wl.color = color;
            wl.fontSize = size;
        }

        NPC MakeNPC(string name, Vector2 feet)
        {
            var go = new GameObject("NPC_" + name);
            go.transform.SetParent(root, false);
            go.transform.position = feet;
            var vis = new GameObject("Visual").transform;
            vis.SetParent(go.transform, false);

            string prefab = name switch
            {
                "Mia" => "Nova",
                "Wrench" => "Torque",
                "Dr. Lin" => "Lin",
                "B-07" => "B07",
                "Dispatcher Q" => "DispatchQ",
                "Zero" => "Zero",
                _ => throw new System.ArgumentException(name)
            };
            var actor = Instantiate(Resources.Load<GameObject>("Cast/" + prefab), vis, false);
            actor.transform.localPosition = new Vector3(0f, 0.844f, 0f);
            if(name=="Mia"){
                var atlas=Resources.Load<Texture2D>("Mia");
                var pose=Sprite.Create(atlas,new Rect(0,0,608,1254),new Vector2(.53f,.51f),720,0,SpriteMeshType.FullRect);
                pose.name="Mia";
                actor.GetComponent<SpriteRenderer>().sprite=pose;
                actor.name="Mia";
            }
            var npc = go.AddComponent<NPC>();
            npc.displayName = name;
            npc.visual = vis;
            npc.radius = 1.9f;
            npc.promptOffset = new Vector2(0f, 2.75f);

            var markGo = new GameObject("Mark");
            markGo.transform.SetParent(go.transform, false);
            markGo.transform.localPosition = new Vector3(0f, 2.15f, 0f);
            var mark = markGo.AddComponent<WorldLabel>();
            mark.text = "!";
            mark.color = new Color(1f, 0.9f, 0.3f);
            mark.fontSize = 28;
            mark.bob = true;
            npc.mark = mark;

            var nameGo = new GameObject("Name");
            nameGo.transform.SetParent(go.transform, false);
            nameGo.transform.localPosition = new Vector3(0f, -0.3f, 0f);
            var nl = nameGo.AddComponent<WorldLabel>();
            nl.text = name;
            nl.color = DialogueSystem.ColorOf(name);
            nl.fontSize = 13;
            return npc;
        }
    }
}
