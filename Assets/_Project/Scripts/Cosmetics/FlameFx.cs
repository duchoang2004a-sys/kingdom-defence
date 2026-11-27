using UnityEngine;
using UnityEngine.UI;

/// <summary>PATCH_03 - Kiểu hiệu ứng hạt dùng cho aura skin, hiệu ứng cửa hàng và hiệu ứng chiêu thức.</summary>
public enum FxStyle { Flame = 0, Aura = 1, Mist = 2, Smoke = 3, Stars = 4, Holy = 5 }

public struct FxParticle
{
    public Vector2 pos;     // x: -1..1 (ngang), y: 0..1 (từ chân lên trên)
    public float size;      // 0..1
    public float rot;       // độ
    public Color color;
}

/// <summary>Sprite sinh bằng code (không cần asset): ngọn lửa giọt nước, đốm mềm, ngôi sao 4 cánh.</summary>
public static class FlameSprites
{
    private static Sprite flame, soft, star;

    public static Sprite Flame { get { if (flame == null) flame = MakeFlame(); return flame; } }
    public static Sprite Soft { get { if (soft == null) soft = MakeSoft(); return soft; } }
    public static Sprite Star { get { if (star == null) star = MakeStar(); return star; } }

    public static Sprite For(FxStyle s)
    {
        switch (s)
        {
            case FxStyle.Stars:
            case FxStyle.Holy: return Star;
            case FxStyle.Mist:
            case FxStyle.Smoke: return Soft;
            default: return Flame;
        }
    }

    /// <summary>Tỉ lệ cao/rộng của sprite theo kiểu hiệu ứng.</summary>
    public static float Aspect(FxStyle s) { return (s == FxStyle.Flame || s == FxStyle.Aura) ? 1.5f : 1f; }

    private static Sprite Make(int w, int h, System.Func<float, float, float> alpha, Vector2 pivot)
    {
        Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        t.wrapMode = TextureWrapMode.Clamp;
        Color32[] px = new Color32[w * h];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w * 2f - 1f;   // -1..1
                float v = (y + 0.5f) / h;             // 0 (đáy) .. 1 (đỉnh)
                float a = Mathf.Clamp01(alpha(u, v));
                px[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
            }
        }
        t.SetPixels32(px);
        t.Apply(false, true);
        t.hideFlags = HideFlags.HideAndDontSave;
        Sprite s = Sprite.Create(t, new Rect(0f, 0f, w, h), pivot, w);
        s.hideFlags = HideFlags.HideAndDontSave;
        return s;
    }

    private static Sprite MakeFlame()
    {
        return Make(32, 48, delegate (float u, float v)
        {
            float w = 0.95f * Mathf.Pow(1f - v, 0.7f) * (0.2f + 0.8f * Mathf.Clamp01(v * 4f));
            if (w < 0.001f) return 0f;
            float k = Mathf.Clamp01(1f - Mathf.Abs(u) / w);
            return Mathf.Pow(k, 1.1f) * (1f - 0.25f * v);
        }, new Vector2(0.5f, 0f));
    }

    private static Sprite MakeSoft()
    {
        return Make(32, 32, delegate (float u, float v)
        {
            float dy = 2f * v - 1f;
            float d = Mathf.Sqrt(u * u + dy * dy);
            return Mathf.Pow(Mathf.Clamp01(1f - d), 1.4f);
        }, new Vector2(0.5f, 0.5f));
    }

    private static Sprite MakeStar()
    {
        return Make(32, 32, delegate (float u, float v)
        {
            float au = Mathf.Sqrt(Mathf.Abs(u));
            float av = Mathf.Sqrt(Mathf.Abs(2f * v - 1f));
            return Mathf.Clamp01((1f - (au + av)) * 2.2f);
        }, new Vector2(0.5f, 0.5f));
    }
}

/// <summary>Toán chuyển động hạt dùng chung cho hiệu ứng trong trận (SpriteRenderer) và trong menu (UI Image).</summary>
public static class FlameMath
{
    private static float Hash(int i, int k, float seed)
    {
        float x = Mathf.Sin(i * 12.9898f + k * 78.233f + seed * 37.719f) * 43758.5453f;
        return x - Mathf.Floor(x);
    }

    public static FxParticle Sample(FxStyle style, int i, int n, float t, float seed, Palette3 basePal)
    {
        Palette3 pal = basePal.Shifted(t, seed);
        int layer = i % 3;                                          // 0 ngoài, 1 giữa, 2 lõi
        float speed = 0.5f + 0.35f * Hash(i, 3, seed);
        float life = Mathf.Repeat(t * speed + Hash(i, 1, seed), 1f);
        float wob = Mathf.Sin(t * (2.2f + 1.8f * Hash(i, 5, seed)) + i * 1.7f + seed);
        float rnd = Hash(i, 2, seed) * 2f - 1f;                     // -1..1 cố định theo hạt
        float a = Mathf.Clamp01(life * 7f) * Mathf.Clamp01((1f - life) * 1.7f);
        Color col = layer == 0 ? pal.outer : (layer == 1 ? pal.mid : pal.core);

        FxParticle o = new FxParticle();
        o.rot = 0f;
        switch (style)
        {
            case FxStyle.Aura:
            {
                float ang = t * (layer == 1 ? -1.1f : 0.9f) + (float)i / Mathf.Max(1, n) * 6.2832f;
                float r = 0.85f - 0.35f * life;
                o.pos = new Vector2(Mathf.Cos(ang) * r, life * 0.9f);
                o.size = (0.75f - 0.18f * layer) * (1f - 0.55f * life);
                col.a = (0.45f + 0.15f * layer) * a;
                break;
            }
            case FxStyle.Mist:
            {
                o.pos = new Vector2(rnd * 0.95f + wob * 0.12f, life * 0.45f);
                o.size = 0.9f + 0.7f * life;
                col = Color.Lerp(pal.outer, pal.mid, 0.5f + 0.5f * wob);
                col.a = 0.32f * a;
                break;
            }
            case FxStyle.Smoke:
            {
                o.pos = new Vector2(rnd * 0.4f + wob * 0.22f * life, life);
                o.size = 0.35f + 0.8f * life;
                col = Color.Lerp(pal.core, pal.outer, life);
                col.a = 0.55f * a;
                break;
            }
            case FxStyle.Stars:
            {
                o.pos = new Vector2(rnd * 0.95f + wob * 0.05f, 1f - life);
                o.size = 0.34f * (0.7f + 0.3f * Mathf.Sin(t * 9f + i));
                if (layer == 2) col = Color.Lerp(pal.core, Color.white, 0.6f);
                col.a = Mathf.Clamp01(life * 9f) * Mathf.Clamp01((1f - life) * 6f);
                o.rot = t * 120f + i * 40f;
                break;
            }
            case FxStyle.Holy:
            {
                o.pos = new Vector2(rnd * 0.8f + wob * 0.1f, life);
                o.size = 0.28f * (0.6f + 0.4f * Mathf.Sin(t * 6f + i * 2f));
                col = layer == 0 ? pal.mid : pal.core;
                col.a = 0.9f * a;
                o.rot = t * 60f + i * 25f;
                break;
            }
            default: // Flame: ngọn lửa 3 lớp, bốc lên và lay động
            {
                float spread = layer == 0 ? 0.55f : (layer == 1 ? 0.38f : 0.2f);
                float height = layer == 0 ? 1f : (layer == 1 ? 0.85f : 0.6f);
                o.pos = new Vector2(rnd * spread * (1f - 0.55f * life) + wob * 0.12f * (0.4f + life), life * height);
                o.size = (layer == 0 ? 0.85f : (layer == 1 ? 0.62f : 0.4f)) * (1f - 0.7f * life);
                col = Color.Lerp(col, pal.outer, life * (layer == 2 ? 0.3f : 0.5f));
                col.a = (layer == 0 ? 0.55f : (layer == 1 ? 0.75f : 0.9f)) * a;
                break;
            }
        }
        o.color = col;
        return o;
    }
}

/// <summary>Phát hạt trong thế giới trận đấu, bám theo một đối tượng. Hạt là SpriteRenderer sinh bằng code.</summary>
public class FlameEmitter : MonoBehaviour
{
    public Transform follow;
    public SpriteRenderer reference;     // lấy vị trí chân + thứ tự vẽ từ đây
    public Palette3 palette = Palette3.Fire;
    public FxStyle style = FxStyle.Flame;
    public int count = 12;
    public float width = 1f;             // bề ngang vùng phát (đơn vị thế giới)
    public float height = 1f;            // chiều cao vùng phát
    public float size = 0.3f;            // kích thước hạt (đơn vị thế giới)
    public int orderOffset = -1;         // -1 = vẽ phía sau đối tượng
    public bool unscaledTime = false;
    public Vector3 localOffset = Vector3.zero;

    private SpriteRenderer[] parts;
    private float seed;

    public static FlameEmitter Create(Transform follow, SpriteRenderer reference, Palette3 pal, FxStyle style, int count, float width, float height, float size)
    {
        GameObject go = new GameObject("~FlameFx_" + style);
        FlameEmitter e = go.AddComponent<FlameEmitter>();
        e.follow = follow;
        e.reference = reference;
        e.palette = pal;
        e.style = style;
        e.count = Mathf.Max(1, count);
        e.width = width;
        e.height = height;
        e.size = size;
        e.seed = Random.value * 50f;
        e.Build();
        e.Tick();
        return e;
    }

    private void Build()
    {
        Sprite sp = FlameSprites.For(style);
        parts = new SpriteRenderer[count];
        for (int i = 0; i < count; i++)
        {
            GameObject g = new GameObject("p" + i);
            g.transform.SetParent(transform, false);
            SpriteRenderer sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            parts[i] = sr;
        }
    }

    private void Tick()
    {
        if (follow == null) { Destroy(gameObject); return; }
        if (parts == null) return;
        Vector3 o = follow.position;
        int layerId = 0;
        int order = 0;
        if (reference != null)
        {
            Bounds b = reference.bounds;
            o = new Vector3(b.center.x, b.min.y, follow.position.z);
            layerId = reference.sortingLayerID;
            order = reference.sortingOrder;
        }
        transform.position = o + localOffset;
        float t = unscaledTime ? Time.unscaledTime : Time.time;
        for (int i = 0; i < parts.Length; i++)
        {
            SpriteRenderer sr = parts[i];
            if (sr == null) continue;
            FxParticle p = FlameMath.Sample(style, i, parts.Length, t, seed, palette);
            Transform tr = sr.transform;
            tr.localPosition = new Vector3(p.pos.x * width * 0.5f, p.pos.y * height, 0f);
            tr.localScale = new Vector3(p.size * size, p.size * size, 1f);
            tr.localRotation = Quaternion.Euler(0f, 0f, p.rot);
            sr.color = p.color;
            sr.sortingLayerID = layerId;
            sr.sortingOrder = order + orderOffset;
        }
    }

    private void LateUpdate() { Tick(); }
}

/// <summary>Phát hạt trong giao diện (cửa hàng, chọn tướng). Chạy theo giờ thật nên vẫn động khi Time.timeScale = 0.</summary>
public class UIFlameEmitter : MonoBehaviour
{
    private Palette3 palette = Palette3.Fire;
    private FxStyle style = FxStyle.Flame;
    private int count = 8;
    private float seed;
    private Image[] parts;
    private RectTransform rt;

    /// <summary>anchoredPosTL: toạ độ (x, -y) của ĐÁY-GIỮA vùng phát tính từ góc trên-trái của parent.</summary>
    public static UIFlameEmitter Create(Transform parent, Vector2 anchoredPosTL, Vector2 size, Palette3 pal, FxStyle style, int count)
    {
        RectTransform r = UIKit.Box(parent, "~Flame", new Vector2(0f, 1f), new Vector2(0.5f, 0f), anchoredPosTL, size);
        UIFlameEmitter e = r.gameObject.AddComponent<UIFlameEmitter>();
        e.rt = r;
        e.seed = Random.value * 50f;
        e.Configure(pal, style, count);
        return e;
    }

    public void Configure(Palette3 pal, FxStyle st, int n)
    {
        palette = pal;
        n = Mathf.Max(1, n);
        if (parts != null && st == style && n == count) return;
        style = st;
        count = n;
        if (parts != null)
        {
            for (int i = 0; i < parts.Length; i++) if (parts[i] != null) Destroy(parts[i].gameObject);
        }
        Sprite sp = FlameSprites.For(style);
        parts = new Image[count];
        for (int i = 0; i < count; i++)
        {
            RectTransform pr = UIKit.Box(transform, "p" + i, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, 10f));
            Image im = pr.gameObject.AddComponent<Image>();
            im.sprite = sp;
            im.raycastTarget = false;
            im.preserveAspect = false;
            parts[i] = im;
        }
    }

    private void Update()
    {
        if (parts == null) return;
        if (rt == null) rt = (RectTransform)transform;
        float w = rt.sizeDelta.x;
        float h = rt.sizeDelta.y;
        float baseSize = h * 0.30f;
        float aspect = FlameSprites.Aspect(style);
        float t = Time.unscaledTime;
        for (int i = 0; i < parts.Length; i++)
        {
            Image im = parts[i];
            if (im == null) continue;
            FxParticle p = FlameMath.Sample(style, i, parts.Length, t, seed, palette);
            RectTransform pr = im.rectTransform;
            float sz = Mathf.Max(1f, p.size * baseSize);
            pr.anchoredPosition = new Vector2(p.pos.x * w * 0.5f, p.pos.y * h + sz * 0.3f);
            pr.sizeDelta = new Vector2(sz, sz * aspect);
            pr.localEulerAngles = new Vector3(0f, 0f, p.rot);
            im.color = p.color;
        }
    }
}

/// <summary>Hạt nổ ngắn (dấu chân, pháo hoa nâng cấp, mưa sao khi tung chiêu). Tự huỷ khi hết vòng đời.</summary>
public class FxPuff : MonoBehaviour
{
    private SpriteRenderer sr;
    private Vector3 vel;
    private float life, age, s0, s1, gravity;
    private Color c0;
    private float spin;

    public static void Spawn(Vector3 pos, Sprite sprite, Color c0, float s0, float s1, Vector3 vel, float life, float gravity, int layerId, int order, float spin)
    {
        GameObject go = new GameObject("~Puff");
        go.transform.position = pos;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = c0;
        sr.sortingLayerID = layerId;
        sr.sortingOrder = order;
        FxPuff p = go.AddComponent<FxPuff>();
        p.sr = sr;
        p.c0 = c0;
        p.s0 = s0;
        p.s1 = s1;
        p.vel = vel;
        p.life = Mathf.Max(0.05f, life);
        p.gravity = gravity;
        p.spin = spin;
        go.transform.localScale = new Vector3(s0, s0, 1f);
    }

    private void Update()
    {
        age += Time.deltaTime;
        if (age >= life) { Destroy(gameObject); return; }
        float k = age / life;
        vel += Vector3.down * gravity * Time.deltaTime;
        transform.position += vel * Time.deltaTime;
        float s = Mathf.Lerp(s0, s1, k);
        transform.localScale = new Vector3(s, s, 1f);
        transform.Rotate(0f, 0f, spin * Time.deltaTime);
        Color c = c0;
        c.a = c0.a * (1f - k) * (1f - k * 0.5f);
        if (sr != null) sr.color = c;
    }
}

/// <summary>Tiện ích dùng chung: nổ hạt, vệt đạn 3 lớp màu.</summary>
public static class FlameFx
{
    private static Material trailMat;

    /// <summary>Nổ hạt toả ra từ pos. Stars rơi xuống, các kiểu khác bốc lên.</summary>
    public static void Burst(Vector3 pos, Palette3 pal, FxStyle style, int count, float radius, float size, int layerId, int order)
    {
        Sprite sp = FlameSprites.For(style);
        for (int i = 0; i < count; i++)
        {
            float ang = (i + Random.value * 0.6f) / Mathf.Max(1, count) * Mathf.PI * 2f;
            float spd = radius * (0.9f + Random.value * 0.9f) * 1.6f;
            Vector3 v = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang) * 0.7f + 0.3f, 0f) * spd;
            Color c = pal.Sample(0.4f + Random.value * 0.6f);
            c.a = 0.95f;
            float g = style == FxStyle.Stars ? 1.6f : -0.5f;
            float spin = (style == FxStyle.Stars || style == FxStyle.Holy) ? (Random.value - 0.5f) * 360f : 0f;
            FxPuff.Spawn(pos, sp, c, size * (0.7f + Random.value * 0.6f), size * 0.2f, v, 0.55f + Random.value * 0.35f, g, layerId, order, spin);
        }
    }

    private static Material TrailMaterial()
    {
        if (trailMat == null)
        {
            Shader sh = Shader.Find("Sprites/Default");
            if (sh == null) return null;
            trailMat = new Material(sh);
            trailMat.hideFlags = HideFlags.HideAndDontSave;
        }
        return trailMat;
    }

    /// <summary>Gắn vệt (TrailRenderer) 3 lớp màu: lõi sáng ở đầu -> lớp giữa -> lớp ngoài mờ dần ở đuôi.</summary>
    public static void AddTrail(GameObject go, Palette3 pal, float width, float time, int layerId, int order)
    {
        Material m = TrailMaterial();
        if (go == null || m == null) return;
        TrailRenderer tr = go.GetComponent<TrailRenderer>();
        if (tr == null) tr = go.AddComponent<TrailRenderer>();
        tr.sharedMaterial = m;
        tr.time = time;
        tr.minVertexDistance = 0.05f;
        tr.widthMultiplier = width;
        tr.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.35f, 0.7f), new Keyframe(1f, 0f));
        tr.numCapVertices = 3;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(pal.core, 0f), new GradientColorKey(pal.mid, 0.4f), new GradientColorKey(pal.outer, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0f, 1f) });
        tr.colorGradient = g;
        tr.sortingLayerID = layerId;
        tr.sortingOrder = order;
        tr.emitting = true;
    }
}
