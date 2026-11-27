using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// PATCH_03 - Nhuộm sprite lúc chạy (gradient-map 3 lớp màu) để làm skin mà KHÔNG cần vẽ lại từng frame.
/// Đọc điểm ảnh qua RenderTexture nên chạy được cả khi texture không bật Read/Write. Có cache theo (sprite, skin).
/// </summary>
public static class SpriteRecolor
{
    private static readonly Dictionary<long, Sprite> cache = new Dictionary<long, Sprite>();
    private static readonly Dictionary<Sprite, Sprite> origin = new Dictionary<Sprite, Sprite>();

    /// <summary>Sprite đã nhuộm chưa?</summary>
    public static bool IsRecolored(Sprite s) { return s != null && origin.ContainsKey(s); }

    /// <summary>Trả về sprite gốc của một sprite đã nhuộm (hoặc chính nó nếu chưa nhuộm).</summary>
    public static Sprite Original(Sprite s)
    {
        Sprite o;
        return (s != null && origin.TryGetValue(s, out o)) ? o : s;
    }

    public static Sprite Get(Sprite src, SkinTheme theme)
    {
        if (src == null || theme == null) return src;
        if (origin.ContainsKey(src)) return src;
        long key = ((long)theme.key << 32) | ((long)src.GetInstanceID() & 0xFFFFFFFFL);
        Sprite res;
        if (cache.TryGetValue(key, out res)) return res;
        res = Build(src, theme);
        if (res != null) origin[res] = src;
        cache[key] = res != null ? res : src;
        return cache[key];
    }

    private static Sprite Build(Sprite src, SkinTheme th)
    {
        Texture2D tex = src.texture;
        if (tex == null || tex.width <= 0 || tex.height <= 0) return null;
        Rect r = src.rect;
        int w = Mathf.RoundToInt(r.width);
        int h = Mathf.RoundToInt(r.height);
        if (w <= 0 || h <= 0 || w > 2048 || h > 2048) return null;

        Color32[] px = ReadRegion(tex, r, w, h);
        if (px == null) return null;

        Palette3 p = th.pal;
        Color dark = p.outer * 0.28f;
        dark.a = 1f;
        float tint = Mathf.Clamp01(th.tint);
        for (int i = 0; i < px.Length; i++)
        {
            Color32 c = px[i];
            if (c.a == 0) continue;
            Color o = new Color(c.r / 255f, c.g / 255f, c.b / 255f, 1f);
            float lum = 0.299f * o.r + 0.587f * o.g + 0.114f * o.b;
            // gradient-map 3 lớp: tối -> lớp ngoài, trung bình -> lớp giữa, sáng -> lõi
            Color g;
            if (lum < 0.5f) g = Color.Lerp(dark, p.outer, lum * 2f);
            else if (lum < 0.82f) g = Color.Lerp(p.outer, p.mid, (lum - 0.5f) / 0.32f);
            else g = Color.Lerp(p.mid, p.core, (lum - 0.82f) / 0.18f);
            Color f = Color.Lerp(o, g, tint);
            px[i] = new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt(f.r * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(f.g * 255f), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(f.b * 255f), 0, 255),
                c.a);
        }

        Texture2D t2 = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t2.filterMode = tex.filterMode;
        t2.wrapMode = TextureWrapMode.Clamp;
        t2.SetPixels32(px);
        t2.Apply(false, true);
        t2.hideFlags = HideFlags.HideAndDontSave;

        Vector2 pivot = new Vector2(src.pivot.x / w, src.pivot.y / h);
        Sprite s = Sprite.Create(t2, new Rect(0f, 0f, w, h), pivot, src.pixelsPerUnit, 0, SpriteMeshType.FullRect, src.border);
        s.name = src.name + "_skin";
        s.hideFlags = HideFlags.HideAndDontSave;
        return s;
    }

    private static Color32[] ReadRegion(Texture2D tex, Rect r, int w, int h)
    {
        RenderTexture rt = null;
        Texture2D tmp = null;
        RenderTexture prev = RenderTexture.active;
        try
        {
            rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
            Vector2 scale = new Vector2(r.width / tex.width, r.height / tex.height);
            Vector2 offset = new Vector2(r.x / tex.width, r.y / tex.height);
            Graphics.Blit(tex, rt, scale, offset);
            RenderTexture.active = rt;
            tmp = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tmp.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
            tmp.Apply(false);
            return tmp.GetPixels32();
        }
        catch (System.Exception)
        {
            return null;
        }
        finally
        {
            RenderTexture.active = prev;
            if (rt != null) RenderTexture.ReleaseTemporary(rt);
            if (tmp != null) UnityEngine.Object.Destroy(tmp);
        }
    }
}
