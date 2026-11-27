using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

/// <summary>
/// Chân dung nhân vật nói chuyện trong Story Intro.
/// Nhận diện theo TỪ KHÓA trong tên người nói (vd "Lão Pháp Sư Elwyn" -> elwyn), nên đổi chức danh vẫn đúng.
/// Thứ tự tìm: sprite UI "portrait_npc_[id]" (khai báo trong Sprites/Maps/kr_manifest.json, nạp bằng
/// Tools > King of Rush > Rebuild UI Sprite Library + Tiles) -> chân dung tướng tương ứng -> null
/// (khi đó StoryIntroScreen vẽ vòng tròn màu + chữ cái đầu như cũ).
/// </summary>
public static class StoryPortraits
{
    private struct Entry
    {
        public string id;
        public string keyword;      // không dấu, chữ thường
        public string fallbackKey;  // sprite dự phòng khi portrait_npc_* chưa được nạp vào thư viện
        public Entry(string id, string keyword, string fallbackKey)
        {
            this.id = id;
            this.keyword = keyword;
            this.fallbackKey = fallbackKey;
        }
    }

    private static readonly Entry[] table = new Entry[]
    {
        new Entry("kael",   "kael",   "portrait_hero_knight"),
        new Entry("aldric", "aldric", "portrait_hero_paladin"),
        new Entry("elwyn",  "elwyn",  "portrait_hero_mage"),
        new Entry("mira",   "mira",   "portrait_hero_ranger"),
        new Entry("brogar", "brogar", "portrait_hero_barbarian"),
        new Entry("vyrax",  "vyrax",  null),
    };

    private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    /// <summary>Id nhân vật (kael, aldric, elwyn, mira, brogar, vyrax) hoặc null nếu tên không thuộc bảng.</summary>
    public static string IdOf(string speaker)
    {
        if (string.IsNullOrEmpty(speaker)) return null;
        string n = Normalize(speaker);
        for (int i = 0; i < table.Length; i++)
        {
            if (n.IndexOf(table[i].keyword, StringComparison.Ordinal) >= 0) return table[i].id;
        }
        return null;
    }

    /// <summary>Chân dung của người nói; null nếu chưa có (không cache kết quả null để lần sau nạp lại thư viện vẫn nhận).</summary>
    public static Sprite Get(string speaker)
    {
        string id = IdOf(speaker);
        if (id == null) return null;

        Sprite sp;
        if (cache.TryGetValue(id, out sp) && sp != null) return sp;

        sp = HudIcons.Get("portrait_npc_" + id);   // PATCH_02: thư viện sprite -> Resources/UI (có sẵn bản sao PNG)
        if (sp == null)
        {
            for (int i = 0; i < table.Length; i++)
            {
                if (table[i].id == id)
                {
                    sp = UIAssets.Get(table[i].fallbackKey);
                    break;
                }
            }
        }
        if (sp != null) cache[id] = sp;
        return sp;
    }

    /// <summary>Chân dung "Dẫn truyện" (cuộn giấy + bút lông) cho các trang lời dẫn; null nếu chưa có ảnh.</summary>
    public static Sprite Narrator()
    {
        return HudIcons.Get("portrait_narrator");
    }

    /// <summary>Chữ thường, bỏ dấu tiếng Việt.</summary>
    public static string Normalize(string s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        string t = s.Trim().ToLowerInvariant().Replace('đ', 'd');
        try
        {
            string d = t.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(d.Length);
            for (int i = 0; i < d.Length; i++)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(d[i]) != UnicodeCategory.NonSpacingMark) sb.Append(d[i]);
            }
            return sb.ToString();
        }
        catch (Exception)
        {
            return t;
        }
    }
}
