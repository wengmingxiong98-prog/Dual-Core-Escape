using UnityEngine;

namespace DualCore
{
    public enum PickupKind { Gem, DataChip, DoubleJumpCore, PowerGlove }

    /// <summary>可拾取物：宝石、数据芯片（林博士的任务）、二段跳核心、动力手套。</summary>
    public class Pickup : MonoBehaviour
    {
        public PickupKind kind;
        Vector3 basePos;
        float phase;
        bool taken;
        int gemSlot;
        internal int Bit {get; private set;}
        Transform gleam;

        public void Init(PickupKind k)
        {
            kind = k;
            Bit=1<<GameManager.I.pickupCount++;
            gleam=new GameObject("Glint").transform;
            gleam.SetParent(transform,false);
            gleam.localPosition=new Vector3(.16f,.19f,0);
            Art.Quad("Ray",gleam,Vector2.zero,new Vector2(.22f,.032f),Color.white,7);
            Art.Quad("Ray",gleam,Vector2.zero,new Vector2(.032f,.27f),Color.white,7);
            basePos = transform.position;
            phase = Random.value * 6f;
            if (k == PickupKind.Gem && GameManager.I != null) gemSlot=GameManager.I.TotalGems++;
        }

        void Update()
        {
            transform.position = basePos + Vector3.up * Mathf.Sin(Time.time * 2.5f + phase) * 0.12f;
            float sparkle=Mathf.Pow(Mathf.Max(0,Mathf.Sin(Time.time*3.2f+phase)),8);
            gleam.localScale=Vector3.one*sparkle;
            gleam.localRotation=Quaternion.Euler(0,0,Time.time*40);
            if (kind == PickupKind.Gem)
            {
                float s = 1f + 0.08f * Mathf.Sin(Time.time * 5f + phase);
                transform.localScale = new Vector3(s, s, 1f);
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (taken) return;
            var p = other.GetComponent<PlayerController>();
            if (p == null || p.IsDead) return;
            taken = true;
            GameManager.I.pickupsTaken|=Bit;
            if(kind==PickupKind.Gem)Journey.Remember(LevelBuilder.Second,gemSlot);
            GetComponentInParent<FactoryEffects>()?.Pulse(transform.position,ColorOf(kind));
            if (GameManager.I != null) GameManager.I.Collect(kind, transform.position);
            FX.Burst(transform.position, ColorOf(kind), kind == PickupKind.Gem ? 8 : 16, 4f, 0.12f, 0.5f);
            Destroy(gameObject);
        }

        public static Color ColorOf(PickupKind k)
        {
            switch (k)
            {
                case PickupKind.Gem: return new Color(1f, 0.35f, 0.85f);
                case PickupKind.DataChip: return new Color(0.4f, 1f, 0.5f);
                case PickupKind.DoubleJumpCore: return new Color(1f, 0.65f, 0.2f);
                default: return new Color(1f, 0.55f, 0.15f);
            }
        }
    }
}
