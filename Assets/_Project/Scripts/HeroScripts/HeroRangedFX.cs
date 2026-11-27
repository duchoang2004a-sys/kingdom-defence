using UnityEngine;

/// <summary>
/// PATCH_02 - Đạn hiệu ứng cho đòn đánh thường tầm xa: Cung Thủ bắn mũi tên, Pháp Sư phóng cầu phép.
/// Chỉ là hiệu ứng thị giác (sát thương vẫn tính ngay trong Hero.HandleCombat). Đạn bay thẳng tới mục tiêu rồi tan thành tia lửa.
/// </summary>
public class HeroRangedFX : MonoBehaviour
{
    private static Sprite arrowSprite;
    private static Sprite orbSprite;

    private Vector3 target;
    private float speed = 24f;
    private Color impactColor = Color.white;

    public static void Fire(Vector3 from, Vector3 to, bool magic)
    {
        GameObject go = new GameObject(magic ? "HeroMagicBolt" : "HeroArrow");
        go.transform.position = from;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 62;

        Vector3 d = to - from;
        if (magic)
        {
            sr.sprite = OrbSprite();
            sr.color = new Color(0.78f, 0.62f, 1f, 1f);
        }
        else
        {
            sr.sprite = ArrowSprite();
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            go.transform.rotation = Quaternion.Euler(0f, 0f, ang);
        }

        HeroRangedFX fx = go.AddComponent<HeroRangedFX>();
        fx.target = to;
        fx.speed = magic ? 18f : 26f;
        fx.impactColor = magic ? new Color(0.8f, 0.7f, 1f, 0.95f) : new Color(1f, 0.95f, 0.7f, 0.95f);
    }

    private void Update()
    {
        Vector3 pos = transform.position;
        float step = speed * Time.deltaTime;
        if ((target - pos).sqrMagnitude <= step * step)
        {
            transform.position = target;
            HeroSkillFX.Spark(target, impactColor, 0.22f, 0f);
            Destroy(gameObject);
            return;
        }
        transform.position = Vector3.MoveTowards(pos, target, step);
    }

    private static Sprite ArrowSprite()
    {
        if (arrowSprite != null) return arrowSprite;
        const int w = 24, h = 7;
        Texture2D tex = NewTex(w, h);
        Color clear = new Color(0f, 0f, 0f, 0f);
        Color shaft = new Color(0.62f, 0.40f, 0.20f, 1f);
        Color head = new Color(0.86f, 0.88f, 0.93f, 1f);
        Color fletch = new Color(0.9f, 0.25f, 0.22f, 1f);
        Color[] px = new Color[w * h];
        for (int i = 0; i < px.Length; i++) px[i] = clear;
        int cy = h / 2;
        for (int x = 2; x < 20; x++) px[cy * w + x] = shaft;
        for (int x = 0; x < 4; x++)
        {
            px[(cy - 2 + (x % 2)) * w + x] = fletch;
            px[(cy + 2 - (x % 2)) * w + x] = fletch;
        }
        for (int x = 19; x < w; x++)
        {
            int half = Mathf.Max(0, (w - 1 - x) * 3 / 4 + 0);
            for (int y = cy - Mathf.Min(2, half + 0); y <= cy + Mathf.Min(2, half + 0); y++) px[y * w + x] = head;
        }
        tex.SetPixels(px);
        tex.Apply();
        arrowSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 28f);
        return arrowSprite;
    }

    private static Sprite OrbSprite()
    {
        if (orbSprite != null) return orbSprite;
        const int n = 16;
        Texture2D tex = NewTex(n, n);
        Color[] px = new Color[n * n];
        float c = (n - 1) * 0.5f;
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
                float a = Mathf.Clamp01(1.15f - d);
                float core = Mathf.Clamp01(1.2f - d * 1.8f);
                px[y * n + x] = new Color(1f, 1f, 1f, d <= 1f ? Mathf.Max(a * 0.85f, core) : 0f);
            }
        }
        tex.SetPixels(px);
        tex.Apply();
        orbSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 34f);
        return orbSprite;
    }

    private static Texture2D NewTex(int w, int h)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        return tex;
    }
}
