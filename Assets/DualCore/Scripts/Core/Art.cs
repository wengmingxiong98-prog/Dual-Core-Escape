using UnityEngine;

namespace DualCore
{
    /// <summary>
    /// 运行时生成的占位美术：方块、圆、三角形。之后换成你自己的图片时，
    /// 只要把 SpriteRenderer.sprite 换掉即可，碰撞体尺寸不用动。
    /// </summary>
    public static class Art
    {
        static Sprite square, circle, triangle;
        static Texture2D white;
        static Material mat;
        static bool matTried;

        public static Texture2D White
        {
            get
            {
                if (white == null)
                {
                    white = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    var px = new Color32[4];
                    for (int i = 0; i < 4; i++) px[i] = new Color32(255, 255, 255, 255);
                    white.SetPixels32(px);
                    white.Apply();
                }
                return white;
            }
        }

        public static Sprite Square
        {
            get
            {
                if (square == null)
                {
                    var t = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                    var px = new Color32[16];
                    for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 255);
                    t.SetPixels32(px);
                    t.filterMode = FilterMode.Point;
                    t.wrapMode = TextureWrapMode.Clamp;
                    t.Apply();
                    square = Sprite.Create(t, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f, 0, SpriteMeshType.FullRect);
                    square.name = "Square";
                }
                return square;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (circle == null)
                {
                    const int n = 64;
                    var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
                    var px = new Color32[n * n];
                    float r = n * 0.5f;
                    for (int y = 0; y < n; y++)
                        for (int x = 0; x < n; x++)
                        {
                            float d = Mathf.Sqrt((x + 0.5f - r) * (x + 0.5f - r) + (y + 0.5f - r) * (y + 0.5f - r));
                            byte a = (byte)(Mathf.Clamp01(r - d) * 255);
                            px[y * n + x] = new Color32(255, 255, 255, a);
                        }
                    t.SetPixels32(px);
                    t.filterMode = FilterMode.Bilinear;
                    t.wrapMode = TextureWrapMode.Clamp;
                    t.Apply();
                    circle = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
                    circle.name = "Circle";
                }
                return circle;
            }
        }

        public static Sprite Triangle
        {
            get
            {
                if (triangle == null)
                {
                    const int n = 64;
                    var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
                    var px = new Color32[n * n];
                    for (int y = 0; y < n; y++)
                        for (int x = 0; x < n; x++)
                        {
                            float halfWidth = (1f - (y + 0.5f) / n) * n * 0.5f;
                            float dx = Mathf.Abs(x + 0.5f - n * 0.5f);
                            byte a = (byte)(Mathf.Clamp01(halfWidth - dx + 0.5f) * 255);
                            px[y * n + x] = new Color32(255, 255, 255, a);
                        }
                    t.SetPixels32(px);
                    t.filterMode = FilterMode.Bilinear;
                    t.wrapMode = TextureWrapMode.Clamp;
                    t.Apply();
                    triangle = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
                    triangle.name = "Triangle";
                }
                return triangle;
            }
        }

        /// <summary>无光照精灵材质：内置管线和 URP 下都能直接显示颜色。</summary>
        public static Material Mat
        {
            get
            {
                if (mat == null && !matTried)
                {
                    matTried = true;
                    Shader sh;
                    if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null)
                        sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"); // URP：用 URP 自己的无光照精灵着色器
                    else
                        sh = Shader.Find("Sprites/Default");                                  // 内置管线
                    if (sh != null) mat = new Material(sh);
                    // 找不到就保持 null：SpriteRenderer 会用管线默认的精灵材质
                }
                return mat;
            }
        }

        public static SpriteRenderer AddSprite(GameObject go, Sprite s, Color c, int order, Vector2? size = null)
        {
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.color = c;
            sr.sortingOrder = order;
            if (Mat != null) sr.sharedMaterial = Mat;
            if (size.HasValue)
            {
                sr.drawMode = SpriteDrawMode.Sliced;
                sr.size = size.Value;
            }
            return sr;
        }

        /// <summary>纯色矩形（不缩放 Transform，方便挂子物体）。</summary>
        public static SpriteRenderer Quad(string name, Transform parent, Vector2 localPos, Vector2 size, Color c, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            return AddSprite(go, Square, c, order, size);
        }

        public static SpriteRenderer Dot(string name, Transform parent, Vector2 localPos, float diameter, Color c, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3(diameter, diameter, 1f);
            return AddSprite(go, Circle, c, order);
        }

        public static SpriteRenderer Tri(string name, Transform parent, Vector2 localPos, Vector2 size, Color c, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            return AddSprite(go, Triangle, c, order);
        }

        // ------------------------------------------------------------ 贴图（Resources/DualCoreArt 下的 PNG）

        static readonly System.Collections.Generic.Dictionary<string, Sprite> loaded =
            new System.Collections.Generic.Dictionary<string, Sprite>();

        /// <summary>
        /// 读取 Assets/DualCore/Resources/DualCoreArt/{name}.png，按指定 ppu 生成 FullRect 精灵（可平铺）。
        /// 找不到图片时返回 null，调用方会退回纯色方块。
        /// </summary>
        public static Sprite Load(string name, float ppu, Vector2 pivot)
        {
            string key = name + "|" + ppu + "|" + pivot;
            Sprite s;
            if (loaded.TryGetValue(key, out s) && s != null) return s;
            var tex = Resources.Load<Texture2D>("DualCoreArt/" + name);
            if (tex == null) return null;
            s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, ppu, 0, SpriteMeshType.FullRect);
            s.name = name;
            loaded[key] = s;
            return s;
        }

        /// <summary>平铺贴图：tileUnits = 一张图在世界里占几格。</summary>
        public static SpriteRenderer AddTiled(GameObject go, string texName, float tileUnits, Color tint, int order, Vector2 size)
        {
            var tex = Resources.Load<Texture2D>("DualCoreArt/" + texName);
            var s = tex != null ? Load(texName, tex.width / tileUnits, new Vector2(0.5f, 0.5f)) : null;
            if (s == null) return AddSprite(go, Square, tint, order, size);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.color = tint;
            sr.sortingOrder = order;
            if (Mat != null) sr.sharedMaterial = Mat;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size;
            return sr;
        }

        public static Color Lighten(Color c, float k)
        {
            return new Color(Mathf.Lerp(c.r, 1f, k), Mathf.Lerp(c.g, 1f, k), Mathf.Lerp(c.b, 1f, k), c.a);
        }

        public static Color Darken(Color c, float k)
        {
            return new Color(c.r * (1f - k), c.g * (1f - k), c.b * (1f - k), c.a);
        }
    }
}
