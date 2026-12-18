using UnityEngine;

namespace DualCore
{
    /// <summary>
    /// 所有界面都用 OnGUI 画，不依赖 Canvas / TextMeshPro，导入即可用：
    /// 左上状态栏、区域横幅、提示消息、互动提示、场景文字、对话框、操作说明、结算画面。
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public partial class HUD : MonoBehaviour
    {
        GUIStyle label, center, big, wrap;
        Font font;
        bool stylesReady;
        enum Page { Title, ResetProgress, Levels, Play, Pause, Guide, Journal, Audio, Opening, Ending, Result }
        Page page, back;
        int choice;
        float confirmUntil;
        Texture2D cover;
        static HUD owner;
        public static bool JournalOpen => owner && owner.page==Page.Journal;
        public static bool Blocked => owner && owner.page != Page.Play;
        static readonly Color Ice = new Color32(76,238,244,255);
        static readonly Color Gold = new Color32(255,186,75,255);
        static readonly Color Ink = new Color32(6,19,36,246);
        static readonly Color Mist = new Color32(181,206,224,255);
        static readonly Color Line = new Color32(53,90,111,255);
        static readonly string[] Keys={"A / D","Space","W / S","E","R","J / Tab","H","Esc"};
        static readonly string[] Tips={"Walk into a crate to push it.","Jump or release a rope. Tap for a short jump.","Climb ladders and ropes","Talk, operate a lift or open a door","Reset crates and lifts","Toggle the quest log","Show controls","Pause or go back"};

        void Awake()
        {
            owner=this;
            cover=Resources.Load<Texture2D>("TitleNight");
            Open(LevelBuilder.Direct?Page.Opening:Page.Title);
        }
        void OnDestroy()
        {
            if(owner!=this) return;
            owner=null;
            Time.timeScale=1;
        }
        void Open(Page next)
        {
            confirmUntil=0;
            page=next;
            entered=Time.unscaledTime;
            if(next==Page.Pause)RunSlot.Save(GameManager.I);
            if(next==Page.Play && GameManager.I && !GameManager.I.runActive){
                GameManager.I.runActive=true;
                RunSlot.Save(GameManager.I);
            }
            if(next==Page.Opening || next==Page.Ending)PrepareFilm();
            if(next==Page.Play && GameManager.I && GameManager.I.PlayTime==0)GameManager.I.ZoneBannerTime=Time.time;
            choice=0;
            Time.timeScale=page==Page.Play ? 1 : 0;
        }
        void SelectItem(int index)
        {
            if(page==Page.Title && index<2){
                continuing=index==1;
                if(!continuing){
                    if(RunSlot.HasProgress())Open(Page.ResetProgress);
                    else StartFresh();
                    return;
                }
                slots[0]=RunSlot.Read(0);slots[1]=RunSlot.Read(1);
                Open(Page.Levels);
                if(continuing)choice=RunSlot.Last;
                return;
            }
            if(index==0) Open(Page.Play);
            else if(index==1){
                if(Time.unscaledTime<confirmUntil)LevelBuilder.Restart();
                else confirmUntil=Time.unscaledTime+2.5f;
            }
            else if(index==2){back=page; Open(Page.Guide);}
            else {back=page; Open(Page.Audio);}
        }
        void Update()
        {
            FeedbackTick();
            if(StoryInput())return;
            bool esc=GameInput.BackPressed;
            if(page==Page.ResetProgress){
                if(esc)Open(Page.Title);
                else if(GameInput.NextPressed || GameInput.PrevPressed || GameInput.SelectRight || GameInput.SelectLeft)choice=1-choice;
                else if(GameInput.ConfirmPressed){if(choice==1)StartFresh();else Open(Page.Title);}
                return;
            }
            if(page==Page.Levels){
                if(esc){Open(Page.Title);choice=continuing?1:0;}
                else if(GameInput.NextPressed || GameInput.PrevPressed){choice=1-choice;confirmUntil=0;}
                else if(GameInput.ConfirmPressed)ChooseLevel(choice);
                return;
            }
            if(page==Page.Audio){
                if(esc){CloseAudio();return;}
                if(GameInput.NextPressed)choice=(choice+1)%6;
                if(GameInput.PrevPressed)choice=(choice+5)%6;
                if(GameInput.ConfirmPressed){SoundManager.I.Mute();return;}
                int delta=GameInput.SelectRight?1:GameInput.SelectLeft?-1:0;
                if(delta!=0){
                    if(choice==5)SoundManager.I.Mute();
                    else if(choice==4)Journey.Detail(Journey.Quality+delta);
                    else Adjust(choice,delta*.05f);
                }
                return;
            }
            if(page==Page.Guide || page==Page.Journal){
                if(esc || GameInput.ConfirmPressed || (page==Page.Guide ? GameInput.HelpPressed : GameInput.LogPressed)) Open(back);
                return;
            }
            if(page==Page.Title || page==Page.Pause){
                if(esc && page==Page.Pause) Open(Page.Play);
                else if(GameInput.HelpPressed) SelectItem(2);
                else if(GameInput.NextPressed) choice=(choice+1)%4;
                else if(GameInput.PrevPressed) choice=(choice+3)%4;
                else if(GameInput.ConfirmPressed) SelectItem(choice);
                return;
            }
            if(GameManager.I && GameManager.I.Finished && !DialogueSystem.IsActive) return;
            back=Page.Play;
            if(esc) Open(Page.Pause);
            else if(GameInput.HelpPressed) Open(Page.Guide);
            else if(GameInput.LogPressed) Open(Page.Journal);
        }
        void Text(Rect r,string t,int size,Color color,bool bold=false,TextAnchor align=TextAnchor.MiddleLeft)
        {
            var style=bold?big:label;
            style.fontSize=size;
            style.alignment=align;
            GUI.color=color;
            GUI.Label(r,t,style);
            GUI.color=Color.white;
            style.alignment=bold?TextAnchor.MiddleCenter:TextAnchor.UpperLeft;
        }
        static void Card(Rect r,Color accent)
        {
            Panel(new Rect(r.x+4,r.y+5,r.width,r.height),new Color(0,0,0,.34f));
            Panel(r,Line);
            Panel(new Rect(r.x+1,r.y+1,r.width-2,r.height-2),Ink);
            Panel(new Rect(r.x,r.y,4,r.height),accent);
        }
        void StartFresh(){
            RunSlot.NewGame();
            slots[0]=slots[1]=null;
            continuing=false;
            Open(Page.Levels);
        }
        void ResetPrompt(float w,float h){
            if(cover)GUI.DrawTexture(new Rect(0,0,w,h),cover,ScaleMode.ScaleAndCrop);
            Panel(new Rect(0,0,w,h),new Color(.01f,.03f,.08f,.72f));
            float x=w/2-300,y=h/2-149;
            Card(new Rect(x,y,600,298),Gold);
            Text(new Rect(x+32,y+22,535,50),"Start a new game?",31,Color.white,true);
            Text(new Rect(x+32,y+80,540,30),"Both levels will lose all checkpoints, gems, stars",19,Mist);
            Text(new Rect(x+32,y+110,540,30),"and best times. Settings will stay the same.",19,Mist);
            Text(new Rect(x+32,y+153,540,32),"This cannot be undone.",17,Gold,true);
            for(int i=0;i<2;i++){
                var r=new Rect(x+32+i*276,y+209,260,58);
                bool lit=choice==i || r.Contains(Event.current.mousePosition);
                Panel(r,lit?(i==0?Ice:Gold):Line);
                Text(r,i==0?"Cancel":"Erase & Start",20,lit?Ink:Color.white,true,TextAnchor.MiddleCenter);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){
                    if(i==1)StartFresh();else Open(Page.Title);
                    return;
                }
            }
        }
        bool continuing;
        readonly RunSlot[] slots=new RunSlot[2];
        void ChooseLevel(int id){
            var save=slots[id];
            LevelBuilder.Load(id==1);
            if(continuing && save!=null){
                save.Restore(GameManager.I);
                owner.Open(Page.Play);
            }
        }
        void Levels(float w,float h){
            if(cover)GUI.DrawTexture(new Rect(0,0,w,h),cover,ScaleMode.ScaleAndCrop);
            float x=w*.071f,y=h*.5f-226;
            Text(new Rect(x,y,400,36),continuing?"C O N T I N U E":"N E W   G A M E",17,Ice,true);
            Text(new Rect(x-3,y+32,450,68),"Select Level",44,Color.white,true);
            for(int i=0;i<2;i++){
                float top=y+118+i*130;
                var save=slots[i];
                if(LevelCard(x,top,i)){ChooseLevel(i);return;}
                var bar=new Rect(x,top+89,392,31);
                Panel(bar,Ink);
                string note=continuing && save!=null?
                    "Checkpoint    /    "+Journey.Stamp(Mathf.Max(1,Mathf.RoundToInt(save.seconds*100)))+"    /    "+save.gems+" gems":
                    "Start from beginning";
                Text(new Rect(x+18,bar.y-2,365,31),note,15,Ice);
                if(GUI.Button(bar,GUIContent.none,GUIStyle.none)){ChooseLevel(i);return;}
            }
            var backButton=new Rect(x,y+392,125,46);
            Panel(backButton,Ink);
            Text(backButton,"Esc   Back",17,Ice,true,TextAnchor.MiddleCenter);
            if(GUI.Button(backButton,GUIContent.none,GUIStyle.none)){Open(Page.Title);choice=continuing?1:0;}
            Text(new Rect(x+140,y+392,285,46),"W / S   Select     Enter   Play",16,Color.white);
        }

        void Menu(float w,float h)
        {
            bool title=page==Page.Title;
            var screen=new Rect(0,0,w,h);
            if(title && cover) GUI.DrawTexture(screen,cover,ScaleMode.ScaleAndCrop);
            else Panel(screen,new Color(.01f,.04f,.09f,.78f));
            float x=title?w*.071f:w/2-180, y=h/2-(title?270:239);
            if(!title) Card(new Rect(x-38,y-16,436,514),Ice);
            Panel(new Rect(x,y+11,34,4),Gold);
            Text(new Rect(x+45,y,340,26),"D U A L   C O R E    /    E S C A P E",15,Ice,true);
            Text(new Rect(x-5,y+23,440,124),title?"DUAL":"PAUSE",66,Color.white,true);
            Text(new Rect(x+213,y+23,238,124),title?"CORE":"",66,Ice,true);
            for(int i=0;i<4;i++){
                var r=new Rect(x,y+154+67*i,title?392:350,59);
                bool active=choice==i;
                if(!active && r.Contains(Event.current.mousePosition)) Panel(new Rect(r.x-7,r.y,4,59),Gold);
                Panel(r,active?Ice:Line);
                if(!active)Panel(new Rect(r.x+1,r.y+1,r.width-2,57),Ink);
                Color fg=active?Ink:Color.white;
                Text(new Rect(r.x+22,r.y,45,59),"0"+(i+1),15,active?Ink:Ice,true);
                Text(new Rect(r.x+74,r.y,220,59),i==0?(title?"New Game":"Resume"):i==1?(title?"Continue":Time.unscaledTime<confirmUntil?"Save and exit?":"Main Menu"):i==2?"Controls":SoundManager.I.Muted?"Settings  /  Muted":"Settings",22,fg,true);
                Text(new Rect(r.xMax-44,r.y,40,59),active?"››":"›",26,fg,true);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){SelectItem(i);return;}
            }
            Text(new Rect(x,y+424,420,30),"W / S   Select      Enter   Confirm",16,Mist);
        }
        static readonly string[] channel={"Music","Ambience","Effects","Screen shake"};
        void CloseAudio(){PlayerPrefs.Save();Open(back);choice=3;}
        void Adjust(int i,float amount){
            if(i==3){Journey.Vibration(Journey.Shake+amount);return;}
            var sound=SoundManager.I;
            sound.SetVolume(i,sound.Setting(i)+amount);
            if(i==2)SoundManager.Play("boot0",.68f);
            if(i==1)sound.PreviewAir();
        }
        void AudioPanel(float w,float h){
            Panel(new Rect(0,0,w,h),new Color(.01f,.04f,.09f,.82f));
            float x=w*.5f-310,y=h*.5f-293;
            var sound=SoundManager.I;
            Card(new Rect(x,y,620,586),Ice);
            Text(new Rect(x+34,y+21,320,54),"Settings",29,Color.white,true);
            var close=new Rect(x+468,y+30,118,36);
            Panel(close,Line);Text(close,"Esc  Back",16,Ice,true,TextAnchor.MiddleCenter);
            if(GUI.Button(close,GUIContent.none,GUIStyle.none)){CloseAudio();return;}
            for(int i=0;i<4;i++){
                float top=y+88+65*i;
                var row=new Rect(x+32,top,554,56);
                float value=i==3?Journey.Shake:sound.Setting(i);
                if(choice==i)Panel(row,Line);
                Text(new Rect(x+44,top,141,56),channel[i],17,Color.white,true);
                var track=new Rect(x+188,top+23,284,10);
                Panel(track,new Color(.08f,.23f,.3f));
                Panel(new Rect(track.x,track.y,track.width*value,10),sound.Muted && i!=3?Mist:Ice);
                Panel(new Rect(track.x+track.width*value-4,top+15,8,26),Gold);
                Text(new Rect(x+493,top,85,56),Mathf.RoundToInt(value*100)+"%",19,Gold,true,TextAnchor.MiddleCenter);
                var ev=Event.current;
                if((ev.type==EventType.MouseDown || ev.type==EventType.MouseDrag) && ev.button==0 && row.Contains(ev.mousePosition) && ev.mousePosition.x>=track.x-15){
                    choice=i;
                    float next=Mathf.Clamp01((ev.mousePosition.x-track.x)/track.width);
                    if(ev.type==EventType.MouseDown)Adjust(i,next-value);
                    else if(i==3)Journey.Vibration(next);
                    else sound.SetVolume(i,next);
                    ev.Use();
                }
            }
            if(choice==4)Panel(new Rect(x+32,y+348,554,56),Line);
            Text(new Rect(x+44,y+348,120,56),"Quality",19,Color.white,true);
            for(int i=0;i<3;i++){
                var button=new Rect(x+187+i*132,y+357,124,38);
                bool selected=Journey.Quality==i;
                Panel(button,selected?Ice:Ink);
                Text(button,i==0?"Low":i==1?"Medium":"High",17,selected?Ink:Mist,true,TextAnchor.MiddleCenter);
                if(GUI.Button(button,GUIContent.none,GUIStyle.none)){choice=4;Journey.Detail(i);}
            }
            Text(new Rect(x+44,y+407,510,29),"Adjusts particles, fog and scenery detail",15,Mist);
            var mute=new Rect(x+32,y+450,554,52);
            Panel(mute,choice==5?Ice:Line);
            Text(mute,sound.Muted?"Unmute    Enter":"Mute all    Enter",19,choice==5?Ink:Color.white,true,TextAnchor.MiddleCenter);
            if(GUI.Button(mute,GUIContent.none,GUIStyle.none)){choice=5;sound.Mute();}
            Text(new Rect(x+35,y+520,550,36),"W / S  Select    A / D  Adjust    Saves on exit",16,Mist);
        }
        void Guide(float w,float h)
        {
            float x=w/2-340,y=h/2-280;
            Card(new Rect(x,y,680,560),Ice);
            Text(new Rect(x+34,y+20,340,50),"Controls",30,Color.white,true);
            for(int i=0;i<Keys.Length;i++){
                float top=y+90+i*50;
                Panel(new Rect(x+34,top,110,36),Line);
                Text(new Rect(x+34,top,110,36),Keys[i],17,Ice,true,TextAnchor.MiddleCenter);
                Text(new Rect(x+169,top,480,36),Tips[i],17,Color.white);
            }
            Text(new Rect(x+34,y+500,570,37),"Level 2    Shift  Dash    F  Pull steel    E  Water level",16,Gold);
        }
        void Status(GameManager gm,float w,float h)
        {
            int secs=(int)gm.PlayTime;
            Card(new Rect(22,20,340,61),Ice);
            Text(new Rect(38,25,204,30),gm.Zone>=0?(gm.energy?EnergyRun.Names:GameManager.ZoneNames)[gm.Zone]:"Dual Core Escape",18,Color.white,true);
            Text(new Rect(38,52,220,22),$"{secs/60:00}:{secs%60:00}     Deaths  {gm.Deaths}",14,Mist);
            for(int i=0;i<(gm.energy?4:6);i++)Panel(new Rect(249+16*i,45,12,8),i<=gm.Zone?Ice:Line);
            Card(new Rect(w-312,20,290,61),Gold);
            if(gm.energy){
                var e=gm.energy;
                string state=!e.Unlocked?"Locked":e.AirSpent?"Land":e.Charge<1?"Wait":"Ready";
                Text(new Rect(w-296,24,277,30),$"Gems {gm.Gems}/10    Shift {(e.rooms.Count==2?"Gold":"Dash")}  {state}",15,Ice,true);
                Panel(new Rect(w-293,62,252,6),Line);
                if(e.Unlocked)Panel(new Rect(w-293,62,252*e.Charge,6),e.AirSpent?Mist:Ice);
                if(e.Seconds>0 || e.GateTime>0 && !e.Passed){
                    string timer=e.Seconds>0?$"Exit   {e.Seconds:00.0}s":$"Gate   {e.GateTime:0.0}s";
                    var box=new Rect(w/2-118,90,236,48);
                    Card(box,Gold);Text(box,timer,23,Gold,true,TextAnchor.MiddleCenter);
                }
            }else{
            Text(new Rect(w-295,24,280,30),$"Gems {gm.Gems}/{gm.TotalGems}    Chips {gm.Chips}/{GameManager.TotalChips}",18,Color.white,true);
            Text(new Rect(w-295,51,136,22),gm.HasDoubleJump?"Air jump ON":"Air jump OFF",14,gm.HasDoubleJump?Gold:Mist);
            Text(new Rect(w-165,51,142,22),gm.HasGloves?"Gloves ON":"Gloves OFF",14,gm.HasGloves?Gold:Mist);
            }
            if(!DialogueSystem.IsActive){
                var r=new Rect(w-354,h-54,332,36);
                Panel(r,Ink);
                Text(r,"J   Quests      H   Controls      Esc   Pause",15,Mist,false,TextAnchor.MiddleCenter);
            }
        }
        void EnsureStyles()
        {
            if (stylesReady) return;
            stylesReady = true;
            try
            {
                font = Font.CreateDynamicFontFromOSFont(new[]
                {
                    "Microsoft YaHei", "Microsoft YaHei UI", "PingFang SC", "Hiragino Sans GB",
                    "Noto Sans CJK SC", "Source Han Sans SC", "SimHei", "WenQuanYi Micro Hei", "Arial"
                }, 20);
            }
            catch { font = null; }

            label = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.UpperLeft, wordWrap = false };
            center = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter };
            big = new GUIStyle(center) { fontSize = 34, fontStyle = FontStyle.Bold };
            wrap = new GUIStyle(label) { wordWrap = true, fontSize = 21 };
            if (font != null) { label.font = font; center.font = font; big.font = font; wrap.font = font; }
            label.normal.textColor = center.normal.textColor = big.normal.textColor = wrap.normal.textColor = Color.white;
        }

        void OnGUI()
        {
            EnsureStyles();
            float s=Mathf.Min(Screen.height/720f,Screen.width/1040f);
            GUI.matrix=Matrix4x4.Scale(new Vector3(s,s,1));
            float W=Screen.width/s,H=Screen.height/s;
            var gm=GameManager.I;
            if(!gm)return;
            var qs=QuestSystem.I;
            if(page==Page.Opening || page==Page.Ending){Film(W,H);return;}
            if(page==Page.Result){Results(W,H,gm);return;}
            if(page==Page.Audio){AudioPanel(W,H);return;}
            if(page==Page.ResetProgress){ResetPrompt(W,H);return;}
            if(page==Page.Levels){Levels(W,H);return;}
            if(page==Page.Title || page==Page.Pause){Menu(W,H);return;}
            if(page==Page.Guide || page==Page.Journal){
                Panel(new Rect(0,0,W,H),new Color(.01f,.04f,.09f,.84f));
                if(page==Page.Guide)Guide(W,H);
                else if(qs)DrawQuestLog(qs,gm,W,H);
                var close=new Rect(W/2+(page==Page.Guide?208:318),H/2-(page==Page.Guide?252:280),99,34);
                Panel(close,Line);
                Text(close,"Esc  Back",15,Ice,true,TextAnchor.MiddleCenter);
                if(GUI.Button(close,GUIContent.none,GUIStyle.none))Open(back);
                return;
            }
            var cam = Camera.main;
            var player = PlayerController.Instance;

            // ---- 场景文字
            if (cam != null)
            {
                foreach (var wl in WorldLabel.All)
                {
                    if (wl == null || !wl.visible || string.IsNullOrEmpty(wl.text)) continue;
                    Vector3 wp = wl.transform.position;
                    if (wl.bob) wp.y += Mathf.Sin(Time.time * 3f) * 0.1f;
                    Vector2 g;
                    if (!WorldToGui(cam, wp, s, out g)) continue;
                    if (g.x < -200 || g.x > W + 200 || g.y < -50 || g.y > H + 50) continue;
                    center.fontSize = wl.fontSize;
                    Shadow(new Rect(g.x - 200, g.y - 30, 400, 60), wl.text, center, wl.color);
                }
            }

            // ---- 互动提示
            if (player != null && cam != null && !DialogueSystem.IsActive && !gm.Finished && !player.IsDead)
            {
                var it = Interactable.FindBest(player);
                if (it != null)
                {
                    Vector2 g;
                    if (WorldToGui(cam, (Vector2)it.transform.position + it.promptOffset, s, out g))
                    {
                        center.fontSize = 17;
                        string t = it.Prompt;
                        float w = center.CalcSize(new GUIContent(t)).x + 24;
                        Panel(new Rect(g.x - w / 2, g.y - 16, w, 32), new Color(0f, 0f, 0f, 0.65f));
                        Shadow(new Rect(g.x - w / 2, g.y - 16, w, 32), t, center, new Color(1f, 0.92f, 0.5f));
                    }
                }
            }

            // ---- 左上状态
            if(!gm.Finished){Status(gm,W,H);DrawFeedback(W,H);}
            if(qs && !gm.Finished && !DialogueSystem.IsActive) DrawQuestPanel(qs,gm);
            float bt = Time.time - gm.ZoneBannerTime;
            if (gm.Zone >= 0 && bt < 3.2f)
            {
                float a = Mathf.Clamp01(bt / 0.3f) * Mathf.Clamp01((3.2f - bt) / 0.6f);
                float mid=W/2+25;
                Panel(new Rect(mid-152,29,304,43),new Color(.02f,.08f,.14f,.94f*a));
                Text(new Rect(mid-152,29,304,43),(gm.energy?EnergyRun.Hints:GameManager.ZoneHints)[gm.Zone],16,new Color(.9f,1,1,a),false,TextAnchor.MiddleCenter);
            }
            string toast = gm.Toast;
            if (!string.IsNullOrEmpty(toast) && !gm.Finished)
            {
                center.fontSize = 20;
                var sz = center.CalcSize(new GUIContent(toast));
                float w = sz.x + 40;
                bool timed=gm.energy && (gm.energy.Seconds>0 || (gm.energy.GateTime>0 && !gm.energy.Passed));
                var r = new Rect(W / 2 - w / 2, timed?149:96, w, sz.y + 16);
                Card(r,Gold);
                Shadow(r, toast, center, new Color(1f, 0.95f, 0.7f));
            }

            // ---- 操作说明
            if (DialogueSystem.IsActive)
            {
                var d = DialogueSystem.I;
                var line = d.Current;
                float width=Mathf.Min(1040,W-80);
                var r=new Rect((W-width)/2,H-206,width,178);
                Color tone=DialogueSystem.ColorOf(line.speaker);
                Card(r,tone);
                string actor=line.speaker switch{"Nova"=>"Nova","Wrench"=>"Torque","Dr. Lin"=>"Lin","B-07"=>"B07","Dispatcher Q"=>"DispatchQ","Zero"=>"Zero",_=>null};
                float left=r.x+28;
                if(line.speaker=="Mia"){
                    GUI.DrawTextureWithTexCoords(new Rect(r.x+45,r.y+6,83,166),Resources.Load<Texture2D>("Mia"),new Rect(0,0,.485f,1));
                    left+=154;
                }
                if(actor!=null){
                    var portrait=Resources.Load<Texture2D>("Cast/"+actor);
                    if(portrait)GUI.DrawTexture(new Rect(r.x+12,r.y+6,166,166),portrait,ScaleMode.ScaleToFit);
                    left+=154;
                }
                Text(new Rect(left,r.y+12,350,36),line.speaker,23,tone,true);
                wrap.fontSize=20;
                GUI.Label(new Rect(left,r.y+55,r.xMax-left-26,96),d.VisibleText,wrap);
                if(d.LineComplete)Text(new Rect(r.xMax-161,r.yMax-35,158,28),"E / Space   Next  ›",16,Ice);
            }
        }

        void DrawQuestPanel(QuestSystem qs, GameManager gm)
        {
            float x = 22, y = 92, w = 340;
            var step = qs.CurrentStep;
            wrap.fontSize = 15;
            float hintH = step != null ? wrap.CalcHeight(new GUIContent(step.hint), w - 24) : 0f;

            int sideCount = 0;
            foreach (var q in qs.side) if (q.announced) sideCount++;
            float h = 34 + (step != null ? 28 + hintH : 24) + (sideCount > 0 ? 10 + sideCount * 22 : 0) + 8;

            // 新任务时面板闪一下
            float flash = Mathf.Clamp01(1f - (Time.time - qs.ChangedAt) / 1.2f);
            Card(new Rect(x,y,w,h),Gold);
            Panel(new Rect(x,y,w*Mathf.Clamp01((float)qs.Current/Mathf.Max(1,qs.main.Count)),3),Color.Lerp(Ice,Gold,flash));

            label.fontSize = 15;
            Shadow(new Rect(x + 14, y + 6, w, 22), "Quest  " + Mathf.Min(qs.Current + (step != null ? 1 : 0), qs.main.Count) + " / " + qs.main.Count + "      J   Log", label, new Color(1f, 0.8f, 0.35f));
            float cy = y + 30;
            if (step != null)
            {
                label.fontSize = 19;
                Shadow(new Rect(x + 14, cy, w - 20, 26), "> " + step.title, label, Color.white);
                cy += 28;
                Shadow(new Rect(x + 14, cy, w - 24, hintH + 4), step.hint, wrap, new Color(0.75f, 0.82f, 0.95f));
                cy += hintH;
            }
            else
            {
                label.fontSize = 18;
                Shadow(new Rect(x + 14, cy, w - 20, 24), "All done!", label, new Color(0.5f, 1f, 0.6f));
                cy += 24;
            }
            if (sideCount > 0)
            {
                cy += 10;
                label.fontSize = 13;
                foreach (var q in qs.side)
                {
                    if (!q.announced) continue;
                    var c = q.completed ? new Color(0.5f, 1f, 0.6f) : new Color(0.85f, 0.75f, 1f);
                    Shadow(new Rect(x + 14, cy, w - 20, 22), (q.completed ? "√ " : "◇ ") + q.title + ": " + QuestSystem.SafeText(q.progress), label, c);
                    cy += 22;
                }
            }
        }

        void DrawQuestLog(QuestSystem qs, GameManager gm, float W, float H)
        {
            float x=W/2-450,y=H/2-304;
            Card(new Rect(x,y,900,608),Ice);
            Text(new Rect(x+32,y+18,300,46),"Quest Log",30,Color.white,true);
            Text(new Rect(x+200,y+22,290,40),$"Story   {qs.Current} / {qs.main.Count}",17,Ice);
            Panel(new Rect(x+32,y+78,836,2),Line);
            Panel(new Rect(x+32,y+78,836f*qs.Current/Mathf.Max(1,qs.main.Count),2),Ice);
            for(int z=0;z<(gm.energy?4:6);z++){
                float left=x+32+z/3*425, top=y+96+z%3*122;
                int hidden=0,done=0,total=0;
                for(int i=0;i<qs.main.Count;i++){
                    var step=qs.main[i];
                    if(step.zone!=z)continue;
                    total++;
                    if(step.completed)done++;
                    if(i>qs.Current+1 && !step.completed){hidden++;continue;}
                    bool now=i==qs.Current;
                    string prefix=step.completed?"Done   ":now?"Now   ":"Next   ";
                    Text(new Rect(left,top+29,407,23),prefix+step.title,15,now?Ice:Mist);
                    top+=22;
                }
                if(hidden>0)Text(new Rect(left,top+29,395,23),$"{hidden} more to unlock",15,Mist);
                Text(new Rect(left,y+96+z%3*122,410,26),(gm.energy?EnergyRun.Names:GameManager.ZoneNames)[z]+$"    {done}/{total}",18,Gold,true);
            }
            Panel(new Rect(x+32,y+467,836,1),Line);
            Text(new Rect(x+32,y+480,180,32),"Side Quests",19,Ice,true);
            int row=0;
            foreach(var q in qs.side){
                if(!q.announced)continue;
                Text(new Rect(x+170,y+482+row++*31,690,29),q.title+"    "+QuestSystem.SafeText(q.progress),17,q.completed?Ice:Color.white);
            }
            if(row==0)Text(new Rect(x+170,y+480,690,32),"Explore and talk to people to find side quests.",16,Mist);
        }

        static bool WorldToGui(Camera cam, Vector3 world, float s, out Vector2 g)
        {
            Vector3 sp = cam.WorldToScreenPoint(world);
            g = new Vector2(sp.x / s, (Screen.height - sp.y) / s);
            return sp.z > 0f;
        }

        static void Panel(Rect r, Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Art.White);
            GUI.color = old;
        }

        static void Shadow(Rect r, string text, GUIStyle style, Color c)
        {
            var old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, c.a * 0.8f);
            GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), text, style);
            GUI.color = c;
            GUI.Label(r, text, style);
            GUI.color = old;
        }
    }
}





