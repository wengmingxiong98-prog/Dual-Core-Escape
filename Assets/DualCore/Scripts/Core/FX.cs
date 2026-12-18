using UnityEngine;

namespace DualCore
{
    /// <summary>极简粒子：捡东西、二段跳、死亡时喷出的小方块。</summary>
    public class FX : MonoBehaviour
    {
        Vector2 vel;
        float life, maxLife;
        SpriteRenderer sr;
        Color color;

        public static void Burst(Vector2 pos, Color c, int count, float speed = 4f, float size = 0.14f, float life = 0.6f)
        {
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("fx");
                go.transform.position = pos;
                var f = go.AddComponent<FX>();
                f.sr = Art.AddSprite(go, Art.Circle, c, 30, new Vector2(size, size));
                float a = Random.value * Mathf.PI * 2f;
                f.vel = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * speed * Random.Range(0.35f, 1f);
                f.maxLife = f.life = life * Random.Range(0.7f, 1.2f);
                f.color = c;
            }
        }

        void Update()
        {
            float dt = Time.deltaTime;
            life -= dt;
            if (life <= 0f) { Destroy(gameObject); return; }
            vel.y -= 7f * dt;
            transform.position += (Vector3)(vel * dt);
            color.a = Mathf.Clamp01(life / maxLife);
            if (sr) sr.color = color;
        }
    }
}
