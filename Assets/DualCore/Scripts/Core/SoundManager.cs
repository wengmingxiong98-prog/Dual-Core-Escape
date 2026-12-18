using System.Collections.Generic;
using UnityEngine;

namespace DualCore
{
    // Short cues use generated fallbacks. Music and environmental stems live in Resources/DualCoreAudio.
    public partial class SoundManager : MonoBehaviour
    {
        public static SoundManager I { get; private set; }

        public const int SR = 22050;
        const int SIN = 0, SQR = 1, SAW = 2, TRI = 3, NOISE = 4;

        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioSource[] pool;
        int poolIndex;
        AudioSource music;
        static System.Random rng = new System.Random(7);

        void Awake()
        {
            I = this;
            pool = new AudioSource[10];
            for (int i = 0; i < pool.Length; i++)
            {
                var s = gameObject.AddComponent<AudioSource>();
                s.playOnAwake = false;
                pool[i] = s;
            }
            BuildAll();
            BuildMix();
        }

        void OnDestroy()
        {
            if (I == this) I = null;
            foreach(var item in synthesized)if(item)Destroy(item);
        }

        public AudioClip Get(string name)
        {
            AudioClip c;
            clips.TryGetValue(name, out c);
            return c;
        }

        public static void Play(string name, float volume = 1f, float pitch = 1f)
        {
            if (I == null) return;
            var c = I.Get(name);
            if (c == null) return;
            int slot=I.poolIndex;
            var s = I.pool[slot];
            I.poolIndex = (I.poolIndex + 1) % I.pool.Length;
            s.clip = c;
            s.pitch = pitch;
            s.panStereo=0;
            I.levels[slot]=Mathf.Clamp01(volume)*.77f;
            s.volume = I.Gain(2)*I.levels[slot];
            s.Play();
        }

        // ------------------------------------------------------------------ 合成

        void BuildAll()
        {
            Add("jump", Tone(260, 560, 0.13f, SQR, 0.12f));
            Add("djump", Mix(Tone(420, 980, 0.15f, SQR, 0.10f), Tone(840, 1500, 0.12f, SIN, 0.10f)));
            Add("land", Mix(LowPass(Tone(1, 1, 0.08f, NOISE, 0.35f, 0.002f, 0.03f, 30f), 0.12f), Tone(120, 60, 0.08f, SIN, 0.25f)));
            Add("gem", Cat(Tone(988, 988, 0.06f, SQR, 0.13f), Tone(1319, 1319, 0.16f, SQR, 0.13f, 0.003f, 0.05f, 9f)));
            Add("chip", Notes(0.065f, TRI, 0.25f, 660, 880, 1100, 1320, 1760));
            Add("powerup", Cat(Notes(0.05f, SQR, 0.12f, 392, 494, 587, 784, 988, 1175, 1568),
                               Mix(Tone(784, 784, 0.5f, TRI, 0.15f, 0.005f, 0.2f, 3f), Tone(1175, 1175, 0.5f, TRI, 0.10f, 0.005f, 0.2f, 3f))));
            Add("death", Mix(Tone(520, 70, 0.45f, SAW, 0.20f), LowPass(Tone(1, 1, 0.3f, NOISE, 0.35f, 0.002f, 0.05f, 9f), 0.3f)));
            Add("creak", Creak());
            Add("bounce", Bounce());
            Add("thud", Mix(Tone(90, 40, 0.18f, SIN, 0.5f, 0.002f, 0.05f, 12f), LowPass(Tone(1, 1, 0.1f, NOISE, 0.3f, 0.002f, 0.03f, 25f), 0.15f)));
            Add("scrape", LowPass(Tone(1, 1, 0.16f, NOISE, 0.16f, 0.02f, 0.06f), 0.25f));
            Add("click", Cat(Tone(1500, 1500, 0.02f, SQR, 0.13f), Tone(900, 900, 0.03f, SQR, 0.11f)));
            Add("door", Mix(LowPass(Tone(70, 110, 0.7f, SAW, 0.28f, 0.05f, 0.15f), 0.2f), LowPass(Tone(1, 1, 0.7f, NOISE, 0.08f, 0.05f, 0.15f), 0.1f)));
            Add("power", Cat(Tone(220, 220, 0.08f, SQR, 0.13f), Tone(330, 330, 0.08f, SQR, 0.13f), Tone(440, 880, 0.25f, SQR, 0.13f)));
            Add("powerdown", Tone(600, 150, 0.35f, SQR, 0.13f));
            Add("elevStart", Cat(Tone(440, 440, 0.1f, TRI, 0.3f), Tone(660, 660, 0.15f, TRI, 0.3f)));
            Add("ding", Mix(Tone(1046, 1046, 0.6f, SIN, 0.25f, 0.002f, 0.1f, 5f), Tone(1568, 1568, 0.6f, SIN, 0.10f, 0.002f, 0.1f, 7f)));
            Add("hum", Mix(Tone(55, 55, 1f, SAW, 0.12f, 0.0001f, 0.0001f), Tone(110, 110, 1f, SIN, 0.08f, 0.0001f, 0.0001f)));
            Add("blip", Tone(520, 520, 0.035f, SQR, 0.09f, 0.002f, 0.01f));
            Add("talk", Cat(Tone(700, 700, 0.04f, TRI, 0.2f), Tone(900, 900, 0.05f, TRI, 0.2f)));
            Add("checkpoint", Cat(Notes(0.08f, TRI, 0.25f, 523, 659, 784), Tone(1047, 1047, 0.3f, TRI, 0.25f, 0.003f, 0.1f, 4f)));
            Add("laser", Mix(Tone(1600, 700, 0.22f, SAW, 0.09f), Tone(1, 1, 0.22f, NOISE, 0.04f)));
            Add("error", Cat(Tone(180, 180, 0.1f, SQR, 0.16f), Silence(0.04f), Tone(140, 140, 0.16f, SQR, 0.16f)));
            Add("grab", LowPass(Tone(1, 1, 0.05f, NOISE, 0.25f, 0.002f, 0.02f, 40f), 0.5f));
            Add("reset", Cat(Tone(800, 300, 0.2f, TRI, 0.2f), Tone(300, 800, 0.2f, TRI, 0.2f)));
            Add("win", Cat(Notes(0.12f, SQR, 0.13f, 523, 659, 784, 1047),
                           Mix(Tone(523, 523, 1f, TRI, 0.12f, 0.005f, 0.3f, 2f), Tone(659, 659, 1f, TRI, 0.12f, 0.005f, 0.3f, 2f),
                               Tone(784, 784, 1f, TRI, 0.12f, 0.005f, 0.3f, 2f), Tone(1047, 1047, 1f, TRI, 0.10f, 0.005f, 0.3f, 2f))));
            Add("quest", Cat(Notes(0.07f, TRI, 0.22f, 784, 988), Mix(Tone(1175, 1175, 0.35f, TRI, 0.2f, 0.003f, 0.1f, 4f), Tone(1568, 1568, 0.35f, SIN, 0.1f, 0.003f, 0.1f, 5f))));
            Add("newquest", Notes(0.06f, SQR, 0.08f, 523, 659));

        }

        void Add(string name, float[] data)
        {
            var custom = Resources.Load<AudioClip>("DualCoreAudio/" + name);
            if (custom != null) { clips[name] = custom; return; }
            var c = AudioClip.Create(name, data.Length, 1, SR, false);
            synthesized.Add(c);
            c.SetData(data, 0);
            clips[name] = c;
        }

        static float Osc(int wave, double phase)
        {
            float f = (float)(phase - System.Math.Floor(phase));
            switch (wave)
            {
                case SIN: return Mathf.Sin(f * 2f * Mathf.PI);
                case SQR: return f < 0.5f ? 1f : -1f;
                case SAW: return 2f * f - 1f;
                case TRI: return 1f - 4f * Mathf.Abs(f - 0.5f);
                default: return (float)(rng.NextDouble() * 2.0 - 1.0);
            }
        }

        /// <summary>一个音：频率从 f0 指数滑到 f1，带起音/释放包络和可选的指数衰减。</summary>
        static float[] Tone(float f0, float f1, float dur, int wave, float vol,
                            float attack = 0.004f, float release = 0.04f, float decay = 0f)
        {
            if (f0 <= 0f) f0 = 1f;
            if (f1 <= 0f) f1 = 1f;
            int n = Mathf.Max(1, (int)(dur * SR));
            var d = new float[n];
            double ph = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR;
                float k = t / dur;
                float f = f0 * Mathf.Pow(f1 / f0, k);
                ph += f / SR;
                float env = Mathf.Min(1f, t / Mathf.Max(attack, 0.0001f)) * Mathf.Clamp01((dur - t) / Mathf.Max(release, 0.0001f));
                if (decay > 0f) env *= Mathf.Exp(-t * decay);
                d[i] = Osc(wave, ph) * vol * env;
            }
            return d;
        }

        static float[] Notes(float each, int wave, float vol, params float[] freqs)
        {
            var parts = new float[freqs.Length][];
            for (int i = 0; i < freqs.Length; i++) parts[i] = Tone(freqs[i], freqs[i], each, wave, vol);
            return Cat(parts);
        }

        static float[] Silence(float dur)
        {
            return new float[Mathf.Max(1, (int)(dur * SR))];
        }

        static float[] Cat(params float[][] parts)
        {
            int total = 0;
            foreach (var p in parts) total += p.Length;
            var d = new float[total];
            int o = 0;
            foreach (var p in parts) { System.Array.Copy(p, 0, d, o, p.Length); o += p.Length; }
            return d;
        }

        static float[] Mix(params float[][] parts)
        {
            int max = 0;
            foreach (var p in parts) max = Mathf.Max(max, p.Length);
            var d = new float[max];
            foreach (var p in parts)
                for (int i = 0; i < p.Length; i++) d[i] += p[i];
            return d;
        }

        static float[] LowPass(float[] d, float a)
        {
            float y = 0f;
            for (int i = 0; i < d.Length; i++) { y += a * (d[i] - y); d[i] = y; }
            return d;
        }

        /// <summary>旧木板的咯吱声：低频锯齿波 + 快速颤动 + 少量噪声。</summary>
        static float[] Creak()
        {
            float dur = 0.45f;
            int n = (int)(dur * SR);
            var d = new float[n];
            double ph = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR;
                float f = 95f + 30f * Mathf.Sin(2f * Mathf.PI * 6f * t);
                ph += f / SR;
                float stick = Mathf.Pow(Mathf.Abs(Mathf.Sin(2f * Mathf.PI * 17f * t)), 3f);
                float env = Mathf.Min(1f, t / 0.02f) * Mathf.Clamp01((dur - t) / 0.12f);
                d[i] = (Osc(SAW, ph) * 0.35f * stick + Osc(NOISE, 0) * 0.06f) * env;
            }
            return LowPass(d, 0.35f);
        }

        /// <summary>蹦床的“嘣~”：上滑正弦 + 颤音。</summary>
        static float[] Bounce()
        {
            float dur = 0.35f;
            int n = (int)(dur * SR);
            var d = new float[n];
            double ph = 0;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SR;
                float f = 160f * Mathf.Pow(520f / 160f, Mathf.Min(1f, t / 0.18f)) * (1f + 0.12f * Mathf.Sin(2f * Mathf.PI * 18f * t));
                ph += f / SR;
                float env = Mathf.Min(1f, t / 0.005f) * Mathf.Exp(-t * 6f);
                d[i] = Osc(SIN, ph) * 0.45f * env;
            }
            return d;
        }

    }
}
