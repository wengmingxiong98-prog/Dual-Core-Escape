using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    /// <summary>
    /// 玩家“小核”：左右移动、跳跃（含土狼时间与预输入）、可变跳跃高度、二段跳、
    /// 爬梯/爬绳、推箱子、站在电梯/移动平台/传送带/倾斜木板上的处理、死亡与重生。
    /// 所有手感参数都在 Inspector 里可调。
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        [Header("Move")]
        public float moveSpeed = 7f;
        [Min(1)] public float startAcceleration = 140f;
        [Min(1)] public float stopAcceleration = 220f;
        [Min(1)] public float turnAcceleration = 540f;
        float surfaceX, landingSpeed, boostTime;
        FactoryEffects effects;
        public float pushSpeed = 3.2f;
        public float climbSpeed = 4.2f;

        [Header("Jump")]
        public float jumpVelocity = 13.5f;
        public float doubleJumpVelocity = 12f;
        public float gravityScale = 3.2f;
        public float maxFallSpeed = 22f;
        public float coyoteTime = 0.12f;
        public float jumpBufferTime = 0.14f;

        [Header("Collider size")]
        public Vector2 size = new Vector2(0.7f, 1.1f);

        Rigidbody2D rb;
        BoxCollider2D col;
        Transform visual;
        SpriteRenderer coreSr;
        CastMotion motion;

        readonly List<Climbable> climbables = new List<Climbable>();
        Climbable climbing;
        float climbCooldown;

        bool grounded;
        Collider2D groundCol;
        Rigidbody2D groundRb;
        float lastGroundedTime = -10f;
        float lastJumpPressed = -10f;
        float lastVy;

        bool usedDoubleJump;
        bool jumpHeld;
        bool jumpCutAvailable;
        bool dead;
        float deadTimer;
        bool returning;
        float facing = 1f;
        Vector2 squash = Vector2.one;
        float pushHintUntil;
        Collider2D pushContact;
        float pushDir;
        float scrapeCooldown,previousDrive,brakeTilt,landTime=-1;
        bool lifting;
        public Vector3 Palm=>motion.Palm;

        public bool IsGrounded => grounded;
        public Collider2D GroundCollider => grounded ? groundCol : null;
        public bool IsDead => dead;
        public bool IsClimbing => climbing != null;

        void Awake()
        {
            Instance = this;
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<BoxCollider2D>();
            rb.gravityScale = gravityScale;
            BuildVisual();
        }

        void OnDestroy()
        {
            motion?.Dispose();
            if (Instance == this) Instance = null;
        }

        void Start() => effects = GetComponentInParent<FactoryEffects>();

        void BuildVisual()
        {
            visual = new GameObject("Visual").transform;
            visual.SetParent(transform, false);
            var hero = Instantiate(Resources.Load<GameObject>("Cast/Nova"), visual, false);
            hero.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            coreSr = Art.Dot("Core", visual, new Vector2(0.073f, 0.145f), 0.046f, Color.white, 12);
            motion = new CastMotion(hero.GetComponent<SpriteRenderer>(), coreSr);
        }

        // ------------------------------------------------------------------ Update：读输入、互动、动画

        void Update()
        {
            if (HUD.Blocked || dead) return;
            var gm = GameManager.I;
            bool locked = dead || DialogueSystem.BlocksInput || (gm != null && gm.Finished);

            if (!locked)
            {
                if (GameInput.JumpPressed) lastJumpPressed = Time.time;
                jumpHeld = GameInput.JumpHeld;

                if (GameInput.InteractPressed)
                {
                    var it = Interactable.FindBest(this);
                    if (it != null) it.Interact(this);
                }

                float x = GameInput.Horizontal;
                if (Mathf.Abs(x) > 0.1f) facing = Mathf.Sign(x);
            }
            else
            {
                jumpHeld = false;
                lastJumpPressed = -10f;
            }

            // 压扁/拉伸恢复 + 朝向
            squash = Vector2.Lerp(squash, Vector2.one, 1f - Mathf.Exp(-16f * Time.deltaTime));
            var run=gm?gm.energy:null;
            var works=run?run.works:null;
            bool dash=run && run.Dashing;
            bool magnet=!locked && !dash && works && works.Attracting && grounded && Mathf.Abs(GameInput.Horizontal)<.1f;
            bool wind=!locked && !dash && works && works.RidingWind && !grounded && rb.Vel().y>0;
            float sign=dash?run.DashFacing:magnet?works.PullDirection:facing;
            float drive=rb.Vel().x-surfaceX;
            if(!locked && !dash && grounded && Mathf.Abs(previousDrive)>5.5f &&
               (Mathf.Abs(GameInput.Horizontal)<.1f || GameInput.Horizontal*previousDrive<0)){
                brakeTilt=Mathf.Sign(previousDrive)*6;
                FX.Burst(rb.position+new Vector2(-Mathf.Sign(previousDrive)*.17f,-.49f),
                    new Color(.7f,.78f,.82f),4,1.25f,.04f,.16f);
            }
            previousDrive=grounded && !dash && !locked && Mathf.Abs(GameInput.Horizontal)>.1f?drive:0;
            brakeTilt*=Mathf.Exp(-Time.deltaTime*15);
            if(landingSpeed>5)landTime=Time.time;
            bool anticipate=grounded && !locked && GameInput.JumpPressed && !dash;
            float settle=grounded?.038f*Mathf.Sin(Mathf.Clamp01((Time.time-landTime)/.19f)*Mathf.PI):0;
            float stretch=anticipate?-.105f:settle;
            float tilt=grounded?brakeTilt:wind?3.5f*Mathf.Sin(Time.time*9):0;
            if(wind && !lifting && effects)effects.Pulse(rb.position-Vector2.up*.5f,Color.cyan);
            lifting=wind;
            visual.localRotation=Quaternion.Euler(0,0,tilt);
            visual.localScale = new Vector3(sign * (squash.x-stretch*.5f), squash.y+stretch, 1f);
            // Keep the soles on the floor throughout the landing compression.
            visual.localPosition = grounded ? new Vector3(-tilt*.0096f,.55f*(visual.localScale.y-1),0):Vector3.zero;
            float reach=0, speed=0;
            if(!locked && pushContact && pushDir==facing && GameInput.Horizontal*facing>.1f)
            {
                var bounds=pushContact.bounds;
                float gap=(bounds.center.x-rb.position.x)*facing-bounds.extents.x;
                if(gap>.2f && gap<.55f){
                    reach=gap;
                    speed=Mathf.Max(0,pushContact.attachedRigidbody.Vel().x*facing);
                }
            }
            Vector2 relative = rb.Vel();
            if (grounded) relative.x -= surfaceX;
            float input = locked ? 0f : GameInput.Horizontal;
            motion.Move(relative, grounded, climbing != null, Time.deltaTime, reach, speed,
                input, facing, landingSpeed, Time.time < boostTime);
            motion.ActionPose(dash?run.DashRemaining:0,wind,magnet,Time.deltaTime);
            landingSpeed = 0f;

            // 胸口核心：空中还有二段跳时更亮
            if (coreSr)
            {
                bool djReady = gm != null && gm.HasDoubleJump && !usedDoubleJump;
                float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * 6f);
                coreSr.color = djReady ? new Color(1f, 0.75f * pulse + 0.2f, 0.3f) : new Color(0.7f, 0.45f, 0.25f);
            }
        }

        // ------------------------------------------------------------------ FixedUpdate：物理

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            var gm = GameManager.I;

            if (dead)
            {
                deadTimer -= dt;
                if (!returning && deadTimer <= .4f && gm){
                    returning=true;
                    rb.position=gm.CheckpointPos;
                    transform.position=gm.CheckpointPos;
                    if(CameraFollow.Instance)CameraFollow.Instance.Snap();
                    HUD.Transition(2,gm.CheckpointPos);
                }
                if (deadTimer <= 0f) Respawn();
                return;
            }

            if (rb.position.y < (gm && gm.energy ? -3f : -8f)) { Die(); return; }

            bool locked = DialogueSystem.BlocksInput || (gm != null && gm.Finished);
            float x = locked ? 0f : GameInput.Horizontal;
            bool up = !locked && GameInput.UpHeld;
            bool down = !locked && GameInput.DownHeld;

            pushContact=null;
            CheckGround();
            if(gm && gm.energy && gm.energy.DashStep(facing,x,grounded,locked)){
                lastGroundedTime=-10f;
                jumpCutAvailable=false;
                return;
            }
            scrapeCooldown -= dt;
            climbCooldown -= dt;

            if (climbing != null) { ClimbUpdate(x, up, down, dt); return; }

            // 尝试抓梯子/绳子
            if (!locked && climbCooldown <= 0f)
            {
                var c = BestClimbable();
                if (c != null)
                {
                    bool standingOnSolid = grounded && !OneWayPlatform.IsOneWay(groundCol);
                    bool wantDown = down && c.kind == ClimbKind.Ladder && !standingOnSolid && rb.position.y > c.bottom + 0.6f;
                    if (up || wantDown) { StartClimb(c); return; }
                }
            }

            Vector2 v = rb.Vel();

            // 水平移动 + 推箱子
            float targetX = x * moveSpeed;
            if (grounded && Mathf.Abs(x) > 0.1f)
            {
                var box = FindBoxAhead(Mathf.Sign(x));
                if (box != null)
                {
                    if (box.CanPush)
                    {
                        box.Push(Mathf.Sign(x) * pushSpeed);
                        targetX = Mathf.Sign(x) * pushSpeed;
                        if (scrapeCooldown <= 0f) { SoundManager.Play("scrape", 0.7f, Random.Range(0.9f, 1.1f)); scrapeCooldown = 0.22f; }
                    }
                    else
                    {
                        targetX = 0f;
                        if (Time.time > pushHintUntil)
                        {
                            pushHintUntil = Time.time + 2.5f;
                            SoundManager.Play("thud", 0.6f);
                            if (gm != null) gm.ShowToast("Too heavy. I need Power Gloves.");
                        }
                    }
                }
            }

            // 脚下表面：电梯/移动平台（跟着走）、传送带（被带动）、倾斜木板（下滑）
            Vector2 surfaceVel = Vector2.zero;
            bool onCarrier = false;
            if (grounded && groundCol != null)
            {
                if (groundRb != null && groundRb.bodyType == RigidbodyType2D.Kinematic && groundRb.GetComponent<TiltPlank>() == null)
                {
                    surfaceVel = groundRb.Vel();
                    onCarrier = true;
                }
                var belt = groundCol.GetComponent<ConveyorBelt>();
                if (belt != null) surfaceVel.x += belt.speed;
                var plank = groundCol.GetComponentInParent<TiltPlank>();
                if (plank != null) surfaceVel.x += plank.SlideSpeed;
            }
            // Accelerate relative to the floor. A wall must not store movement speed.
            float previous = Mathf.Clamp(v.x - surfaceX, -moveSpeed, moveSpeed);
            surfaceX = surfaceVel.x;
            bool reversing = targetX * previous < 0f;
            float rate = reversing ? turnAcceleration :
                Mathf.Abs(targetX) < .01f ? stopAcceleration : startAcceleration;
            float drive = Mathf.MoveTowards(previous, targetX, rate * dt);
            if (locked || pushContact || !grounded) drive = targetX;
            v.x = drive + surfaceX;

            bool justJumped = false;

            // 蹦床
            if (grounded && groundCol != null && v.y <= 0.5f)
            {
                var tramp = groundCol.GetComponent<Trampoline>();
                if (tramp != null)
                {
                    v.y = tramp.bounceVelocity;
                    tramp.Boing();
                    lastGroundedTime = lastJumpPressed = -10f;
                    boostTime = 0;
                    usedDoubleJump = false;
                    jumpCutAvailable = false;
                    grounded = false;
                    justJumped = true;
                    squash = new Vector2(.9f,1.13f);
                }
            }

            // 跳跃 / 二段跳
            bool buffered = Time.time - lastJumpPressed <= jumpBufferTime;
            bool coyote = Time.time - lastGroundedTime <= coyoteTime;
            if (!locked && !justJumped && buffered)
            {
                if (grounded || coyote)
                {
                    if (!pushContact) v.x = targetX + surfaceX;
                    v.y = jumpVelocity + Mathf.Max(0f, surfaceVel.y);
                    lastJumpPressed = -10f;
                    lastGroundedTime = -10f;
                    grounded = false;
                    justJumped = true;
                    jumpCutAvailable = true;
                    squash = new Vector2(.94f,1.08f);
                    SoundManager.Play("jump");
                }
                else if (gm != null && gm.HasDoubleJump && !usedDoubleJump)
                {
                    v.y = doubleJumpVelocity;
                    usedDoubleJump = true;
                    boostTime = Time.time + .18f;
                    if (effects) effects.Pulse(rb.position + Vector2.down*.5f, new Color(1,.7f,.19f));
                    lastJumpPressed = -10f;
                    justJumped = true;
                    jumpCutAvailable = true;
                    squash = new Vector2(.92f,1.1f);
                    SoundManager.Play("djump");
                    FX.Burst(rb.position + new Vector2(0f, -0.5f), new Color(1f, 0.7f, 0.3f), 10, 3f, 0.12f, 0.4f);
                }
            }

            // 松开空格提前下落（可变跳跃高度）
            if (jumpCutAvailable && !jumpHeld && v.y > 0f)
            {
                v.y *= 0.5f;
                jumpCutAvailable = false;
            }
            if (v.y <= 0f) jumpCutAvailable = false;

            // 站在电梯/移动平台上：竖直方向贴住
            if (onCarrier && grounded && !justJumped) v.y = surfaceVel.y;

            v.y = Mathf.Max(v.y, -maxFallSpeed);
            if (!grounded) surfaceX = 0f;
            if (!locked && gm && gm.energy && gm.energy.works) gm.energy.works.Lift(rb.position,ref v);
            rb.SetVel(v);
        }

        void CheckGround()
        {
            bool was = grounded;
            grounded = false;
            groundCol = null;
            groundRb = null;

            float myVy = rb.Vel().y;
            Vector2 center = rb.position + new Vector2(0f, -size.y * 0.5f - 0.03f);
            var hits = Physics2D.OverlapBoxAll(center, new Vector2(size.x * 0.9f, 0.08f), 0f);
            float feetY = rb.position.y - size.y * 0.5f;

            foreach (var h in hits)
            {
                if (h == col || h.isTrigger) continue;
                bool oneWay = OneWayPlatform.IsOneWay(h);
                if (oneWay && climbing != null) continue;
                if (oneWay && feetY < h.bounds.max.y - 0.15f) continue;
                var hr = h.attachedRigidbody;
                float rel = myVy - (hr != null ? hr.Vel().y : 0f);
                if (rel > 0.5f) continue;
                grounded = true;
                groundCol = h;
                groundRb = hr;
                break;
            }

            if (grounded)
            {
                lastGroundedTime = Time.time;
                usedDoubleJump = false;
                if (!was && lastVy < -5f && climbing == null)
                {
                    SoundManager.Play("land", Mathf.Clamp01(-lastVy / 18f) + 0.2f);
                    landingSpeed = -lastVy;
                    if(landingSpeed>17f && CameraFollow.Instance)
                        CameraFollow.Instance.Shake(.075f*Mathf.InverseLerp(17,22,landingSpeed));
                    float impact = Mathf.InverseLerp(5,22,landingSpeed);
                    squash = new Vector2(1.04f+.09f*impact,.97f-.07f*impact);
                    if (landingSpeed > 12f)
                        FX.Burst(rb.position+Vector2.down*.48f,new Color(.83f,.77f,.66f),5,1.65f,.055f,.18f);
                }
            }
            lastVy = myVy;
        }

        PushBox FindBoxAhead(float dir)
        {
            Vector2 c = rb.position + new Vector2(dir * (size.x * 0.5f + 0.07f), -0.05f);
            var hits = Physics2D.OverlapBoxAll(c, new Vector2(0.1f, size.y * 0.6f), 0f);
            foreach (var h in hits)
            {
                if (h == col || h.isTrigger) continue;
                var b = h.GetComponent<PushBox>();
                if (b != null) { pushContact=h; pushDir=dir; return b; }
            }
            return null;
        }

        // ------------------------------------------------------------------ 攀爬

        Climbable BestClimbable()
        {
            Climbable best = null;
            float bd = float.MaxValue;
            for (int i = climbables.Count - 1; i >= 0; i--)
            {
                var c = climbables[i];
                if (c == null) { climbables.RemoveAt(i); continue; }
                float d = Mathf.Abs(c.transform.position.x - rb.position.x);
                if (d < bd) { bd = d; best = c; }
            }
            return best;
        }

        void StartClimb(Climbable c)
        {
            climbing = c;
            surfaceX = boostTime = 0;
            grounded = false;
            lastGroundedTime = -10f;
            usedDoubleJump = false;
            jumpCutAvailable = false;
            rb.gravityScale = 0f;
            rb.SetVel(Vector2.zero);
            OneWayPlatform.SetIgnore(col, true);
            SoundManager.Play("grab");
            if (c.rope != null) c.rope.Kick(0.12f);
        }

        void StopClimb(float cooldown)
        {
            climbing = null;
            rb.gravityScale = gravityScale;
            OneWayPlatform.SetIgnore(col, false);
            climbCooldown = cooldown;
        }

        void ClimbUpdate(float x, bool up, bool down, float dt)
        {
            if (!climbables.Contains(climbing)) { StopClimb(0.1f); return; }

            // 跳离：按住方向键再按空格，可以向侧面跳出
            if (Time.time - lastJumpPressed <= jumpBufferTime)
            {
                lastJumpPressed = -10f;
                lastGroundedTime = -10f;
                grounded = false;
                var rope = climbing.rope;
                StopClimb(0.3f);
                rb.SetVel(new Vector2(x * moveSpeed, jumpVelocity * 0.85f));
                jumpCutAvailable = true;
                squash = new Vector2(.94f,1.08f);
                SoundManager.Play("jump");
                if (rope != null) rope.Kick(0.35f);
                return;
            }

            if (climbing.kind == ClimbKind.Ladder)
            {
                if (Mathf.Abs(x) > 0.1f) { StopClimb(0.35f); return; }
                if (down && grounded && !OneWayPlatform.IsOneWay(groundCol)) { StopClimb(0.25f); return; }
            }

            float vy = ((up ? 1f : 0f) - (down ? 1f : 0f)) * climbSpeed;
            float topLimit = climbing.top - (climbing.kind == ClimbKind.Rope ? 0.65f : 0f);
            if (rb.position.y >= topLimit && vy > 0f) vy = 0f;

            float tx = Mathf.MoveTowards(rb.position.x, climbing.transform.position.x, 10f * dt);
            rb.SetVel(new Vector2((tx - rb.position.x) / dt, vy));
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var c = other.GetComponent<Climbable>();
            if (c != null && !climbables.Contains(c)) climbables.Add(c);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            var c = other.GetComponent<Climbable>();
            if (c != null) climbables.Remove(c);
        }

        // ------------------------------------------------------------------ 死亡与重生

        public void Die()
        {
            var gm = GameManager.I;
            if (dead || (gm != null && gm.Finished)) return;
            dead = true;
            deadTimer = .86f;
            returning=false;
            HUD.Transition(1,rb.position);
            if (gm != null) gm.Deaths++;
            if (climbing != null) StopClimb(0f);
            SoundManager.Play("death");
            FX.Burst(rb.position, new Color(0.4f, 0.85f, 1f), 18, 6f, 0.16f, 0.7f);
            FX.Burst(rb.position, new Color(0.7f, 0.96f, 1f), 8, 4f, 0.12f, 0.6f);
            if (CameraFollow.Instance != null) CameraFollow.Instance.Shake(0.19f);
            rb.SetVel(Vector2.zero);
            rb.simulated = false;
            visual.gameObject.SetActive(false);
        }

        void Respawn()
        {
            var gm = GameManager.I;
            Vector2 p = gm != null ? gm.CheckpointPos : (Vector2)transform.position;
            dead = false;
            transform.position = p;
            rb.position = p;
            rb.simulated = true;
            rb.SetVel(Vector2.zero);
            rb.gravityScale = gravityScale;
            climbables.Clear();
            usedDoubleJump = false;
            lastJumpPressed = -10f;
            lastGroundedTime = -10f;
            surfaceX = boostTime = landingSpeed = lastVy = 0;
            grounded = jumpCutAvailable = false;
            pushContact = null;
            motion.Reset();
            previousDrive=brakeTilt=0;
            lifting=false;
            landTime=-1;
            if(CameraFollow.Instance)CameraFollow.Instance.Snap();
            if (effects) effects.Pulse(p,new Color(.28f,.91f,1));
            HUD.Transition(3,p);
            SoundManager.Play("checkpoint",.48f,1.2f);
            visual.gameObject.SetActive(true);
            squash = new Vector2(1.3f, 0.7f);
            if (gm != null) gm.RaiseRespawn();
        }
    }
}
