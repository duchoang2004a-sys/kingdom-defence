using UnityEngine;

/// <summary>
/// "Đứng yên phát sáng như đang tung chiêu": vầng sáng mềm phía sau thân boss, thở nhẹ khi đứng yên
/// và bừng sáng khi boss tung chiêu (BossAnimationDriver.Trigger / Fire gọi Flare).
/// Vầng sáng là sprite tạo bằng code (gradient tròn) nên không cần thêm file ảnh. Được Editor (JSON) gắn vào prefab boss.
/// </summary>
public class BossGlow : MonoBehaviour
{
    public float colorR = 0.6f;
    public float colorG = 0.9f;
    public float colorB = 1f;
    [Tooltip("Bán kính vầng sáng (đơn vị thế giới)")]
    public float radius = 1f;
    [Tooltip("Độ cao tâm vầng sáng so với chân boss (đơn vị thế giới)")]
    public float offsetY = 0.55f;
    public float baseAlpha = 0.22f;
    public float pulseSpeed = 2.2f;
    public float pulseAmount = 0.08f;
    public float flareAlpha = 0.85f;
    public float flareSeconds = 0.9f;

    private static Sprite sharedSprite;

    private SpriteRenderer body;
    private SpriteRenderer glow;
    private Transform glowTf;
    private float flareUntil;

    private static Sprite GetSprite()
    {
        if (sharedSprite != null) return sharedSprite;

        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        tex.hideFlags = HideFlags.HideAndDontSave; // không bị dọn khi đổi scene

        float c = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c; // 0 ở tâm, 1 ở mép
                float a = Mathf.Clamp01(1f - d);
                a = a * a * (3f - 2f * a); // smoothstep: mép mềm
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();

        sharedSprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        sharedSprite.name = "BossGlowSoft";
        sharedSprite.hideFlags = HideFlags.HideAndDontSave;
        return sharedSprite;
    }

    private void Awake()
    {
        body = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        EnsureGlow();
        flareUntil = 0f;
    }

    private void EnsureGlow()
    {
        if (glowTf != null) return;

        GameObject g = new GameObject("BossGlow");
        glowTf = g.transform;
        glowTf.SetParent(transform, false);

        glow = g.AddComponent<SpriteRenderer>();
        glow.sprite = GetSprite();
        glow.sortingLayerID = body != null ? body.sortingLayerID : 0;
        glow.sortingOrder = (body != null ? body.sortingOrder : 5) - 1; // nằm sau thân boss
        Layout();
    }

    private void Layout()
    {
        if (glowTf == null) return;
        Vector3 ls = transform.lossyScale;
        float sx = Mathf.Max(0.01f, Mathf.Abs(ls.x));
        float sy = Mathf.Max(0.01f, Mathf.Abs(ls.y));
        float diameter = Mathf.Max(0.1f, radius) * 2f;
        glowTf.localScale = new Vector3(diameter / sx, diameter / sy, 1f);
        glowTf.localPosition = new Vector3(0f, offsetY / sy, 0f);
    }

    /// <summary>Bừng sáng khi boss tung chiêu.</summary>
    public void Flare()
    {
        flareUntil = Time.time + Mathf.Max(0.1f, flareSeconds);
    }

    private void Update()
    {
        if (glow == null)
        {
            EnsureGlow();
            if (glow == null) return;
        }

        Layout();

        float t = Time.time;
        float a = baseAlpha + Mathf.Sin(t * pulseSpeed) * pulseAmount;
        if (t < flareUntil)
        {
            float k = Mathf.Clamp01((flareUntil - t) / Mathf.Max(0.05f, flareSeconds)); // 1 -> 0
            a = Mathf.Lerp(a, flareAlpha, k);
        }

        // Boss đang ẩn (ví dụ chìm vào khe nứt của Lich) thì vầng sáng cũng tắt
        if (body != null && (!body.enabled || body.color.a < 0.05f)) a = 0f;

        glow.color = new Color(colorR, colorG, colorB, Mathf.Clamp01(a));
    }
}
