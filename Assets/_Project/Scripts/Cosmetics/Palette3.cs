using UnityEngine;

/// <summary>
/// PATCH_03 - Bảng 3 lớp màu (ngoài / giữa / lõi) dùng cho ngọn lửa, hiệu ứng chiêu thức và nhuộm skin.
/// Bốn bảng đầu (Fire, Ice, Poison, Arcane) lấy đúng mã màu ở bảng 9.2 của tài liệu nâng cấp.
/// </summary>
[System.Serializable]
public struct Palette3
{
    public Color outer;   // lớp ngoài (viền, đậm nhất)
    public Color mid;     // lớp giữa
    public Color core;    // lõi sáng

    public Palette3(Color outer, Color mid, Color core)
    {
        this.outer = outer;
        this.mid = mid;
        this.core = core;
    }

    private static Color C(int r, int g, int b) { return new Color(r / 255f, g / 255f, b / 255f, 1f); }

    public static readonly Palette3 Fire   = new Palette3(C(0xFF, 0x6A, 0x12), C(0xFF, 0xD3, 0x4D), C(0xFF, 0xF4, 0xC2));
    public static readonly Palette3 Ice    = new Palette3(C(0x14, 0x7D, 0xD1), C(0x35, 0xBF, 0xFF), C(0xD9, 0xF8, 0xFF));
    public static readonly Palette3 Poison = new Palette3(C(0x24, 0x6A, 0x2F), C(0x77, 0xE8, 0x4B), C(0xD7, 0xFF, 0x75));
    public static readonly Palette3 Arcane = new Palette3(C(0x9C, 0x4D, 0xFF), C(0xE7, 0xB5, 0xFF), C(0xF9, 0xE7, 0xFF));
    public static readonly Palette3 Holy   = new Palette3(C(0xE0, 0x9A, 0x10), C(0xFF, 0xDC, 0x5E), C(0xFF, 0xFB, 0xE0));
    public static readonly Palette3 Lava   = new Palette3(C(0xC2, 0x2E, 0x06), C(0xFF, 0x5A, 0x0A), C(0xFF, 0xC8, 0x57));
    public static readonly Palette3 Royal  = new Palette3(C(0x8A, 0x22, 0x58), C(0xE8, 0xB0, 0x2E), C(0xFF, 0xF2, 0xC4));
    public static readonly Palette3 Shadow = new Palette3(C(0x45, 0x2A, 0x8A), C(0x8F, 0x55, 0xE6), C(0xD9, 0xBE, 0xFF));
    public static readonly Palette3 Silver = new Palette3(C(0x7C, 0x86, 0x9A), C(0xC9, 0xD2, 0xE0), C(0xF4, 0xF8, 0xFF));

    /// <summary>u = 0 → lớp ngoài, 0.5 → lớp giữa, 1 → lõi.</summary>
    public Color Sample(float u)
    {
        u = Mathf.Clamp01(u);
        return u < 0.5f ? Color.Lerp(outer, mid, u * 2f) : Color.Lerp(mid, core, (u - 0.5f) * 2f);
    }

    /// <summary>Ba lớp màu luôn nhích dần sang nhau theo thời gian để ngọn lửa trông "sống" (không đứng yên một màu).</summary>
    public Palette3 Shifted(float t, float seed)
    {
        float a = 0.5f + 0.5f * Mathf.Sin(t * 0.9f + seed);
        float b = 0.5f + 0.5f * Mathf.Sin(t * 1.37f + seed * 1.7f + 1.3f);
        Palette3 r;
        r.outer = Color.Lerp(outer, mid, 0.22f * a);
        r.mid = Color.Lerp(mid, core, 0.18f * b);
        r.core = Color.Lerp(core, mid, 0.25f * (1f - a));
        return r;
    }
}
