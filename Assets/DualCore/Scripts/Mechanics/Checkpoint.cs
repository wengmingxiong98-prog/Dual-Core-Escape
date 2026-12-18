using UnityEngine;

namespace DualCore
{
    /// <summary>检查点终端：碰到后灯变绿，死亡时回到这里（能力与收集品保留）。</summary>
    public class Checkpoint : MonoBehaviour
    {
        public SpriteRenderer lamp;
        bool active;

        public Vector2 SpawnPoint => (Vector2)transform.position + new Vector2(0f, 0.65f);

        void OnTriggerEnter2D(Collider2D other)
        {
            if (active) return;
            if (other.GetComponent<PlayerController>() == null) return;
            Activate(true);
        }

        public void Activate(bool withEffects)
        {
            active = true;
            if (lamp != null) lamp.color = new Color(0.35f, 1f, 0.5f);
            if (GameManager.I != null) GameManager.I.SetCheckpoint(SpawnPoint);
            if (withEffects)
            {
                GetComponentInParent<FactoryEffects>()?.Pulse(lamp.transform.position,lamp.color);
                SoundManager.Play("checkpoint");
                HUD.PingAt(SpawnPoint+Vector2.up,"Checkpoint saved",new Color(.36f,1,.68f));
                FX.Burst((Vector2)transform.position + new Vector2(0f, 2f), new Color(0.35f, 1f, 0.5f), 10, 3f, 0.1f, 0.5f);
            }
        }
    }
}
