using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    /// <summary>
    /// 两站货梯。两步启动：① 铁箱压住电源压板 → 红灯变绿灯；② 玩家站进轿厢按 E 才动。
    /// 底层/顶层各有呼叫按钮，玩家中途跳下也能把电梯叫回来。按 R 回到底层。
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Elevator : MonoBehaviour
    {
        public float bottomY;
        public float topY;
        public float speed = 3f;
        public readonly List<SpriteRenderer> lamps = new List<SpriteRenderer>();

        public Rigidbody2D Body { get; private set; }
        public bool Powered { get; private set; }
        public bool Moving { get; private set; }

        int target;
        float x;

        public bool AtTop => Mathf.Abs(Body.position.y - topY) < 0.05f;
        public bool AtBottom => Mathf.Abs(Body.position.y - bottomY) < 0.05f;

        void Awake()
        {
            Body = GetComponent<Rigidbody2D>();
            x = Body.position.x;
        }

        void Start()
        {
            if (GameManager.I != null) GameManager.I.OnPuzzleReset += ResetElevator;
            UpdateLamps();
        }

        void OnDestroy()
        {
            if (GameManager.I != null) GameManager.I.OnPuzzleReset -= ResetElevator;
        }

        public void SetPowered(bool p)
        {
            if (p == Powered) return;
            Powered = p;
            UpdateLamps();
            if (p)
            {
                SoundManager.Play("power");
                if (GameManager.I != null) GameManager.I.ShowToast("Lift online");
            }
            else
            {
                SoundManager.Play("powerdown");
            }
        }

        void UpdateLamps()
        {
            foreach (var l in lamps)
                if (l != null) l.color = Powered ? new Color(0.35f, 1f, 0.5f) : new Color(1f, 0.3f, 0.3f);
        }

        public void Request(int stop)
        {
            var gm = GameManager.I;
            if (!Powered)
            {
                SoundManager.Play("error");
                if (gm != null) gm.ShowToast("Push the steel crate onto the plate first");
                return;
            }
            if (Moving) return;
            if ((stop == 1 && AtTop) || (stop == 0 && AtBottom))
            {
                if (gm != null) gm.ShowToast("Lift already here");
                return;
            }
            target = stop;
            Moving = true;
            SoundManager.Play("elevStart");
        }

        void FixedUpdate()
        {
            if (!Moving)
            {
                Body.SetVel(Vector2.zero);
                return;
            }
            float ty = target == 1 ? topY : bottomY;
            float y = Body.position.y;
            float step = speed * Time.fixedDeltaTime;
            if (Mathf.Abs(ty - y) <= step)
            {
                Body.SetVel(Vector2.zero);
                Body.MovePosition(new Vector2(x, ty));
                Moving = false;
                SoundManager.Play("ding");
            }
            else
            {
                Body.SetVel(new Vector2(0f, Mathf.Sign(ty - y) * speed));
            }
        }

        void ResetElevator()
        {
            Moving = false;
            Body.SetVel(Vector2.zero);
            Body.position = new Vector2(x, bottomY);
        }
    }
}
