using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    /// <summary>所有能按 E 互动的东西（NPC、电梯按钮、逃生门……）的基类。</summary>
    public abstract class Interactable : MonoBehaviour
    {
        public static readonly List<Interactable> All = new List<Interactable>();

        public float radius = 1.6f;
        public Vector2 promptOffset = new Vector2(0f, 1.6f);

        protected virtual void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        protected virtual void OnDisable() { All.Remove(this); }

        public virtual bool CanInteract(PlayerController p)
        {
            return Vector2.Distance(p.transform.position, transform.position) <= radius;
        }

        public abstract string Prompt { get; }
        public abstract void Interact(PlayerController p);

        public static Interactable FindBest(PlayerController p)
        {
            if (p == null) return null;
            Interactable best = null;
            float bd = float.MaxValue;
            for (int i = All.Count - 1; i >= 0; i--)
            {
                var it = All[i];
                if (it == null) { All.RemoveAt(i); continue; }
                if (!it.isActiveAndEnabled || !it.CanInteract(p)) continue;
                float d = Vector2.Distance(p.transform.position, it.transform.position);
                if (d < bd) { bd = d; best = it; }
            }
            return best;
        }
    }
}
