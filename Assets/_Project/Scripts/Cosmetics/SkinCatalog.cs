using System.Collections.Generic;
using UnityEngine;

/// <summary>PATCH_03 - Chủ đề màu của skin (3 lớp màu + độ nhuộm sprite).</summary>
public class SkinTheme
{
    public int key;
    public string id;
    public Palette3 pal;
    public float tint = 0.85f;
}

/// <summary>PATCH_03 - Trang phục tướng (chỉ đổi hình ảnh, không đổi sức mạnh).</summary>
public class HeroSkin
{
    public string id, heroId, name, desc, themeId, rarity, badge, reqLabel;
    public bool isDefault, gems;
    public int price, reqMap;
}

/// <summary>PATCH_03 - Trang phục tháp (archer / mage / cannon), chỉ đổi hình ảnh.</summary>
public class TowerSkin
{
    public string id, towerType, name, desc, themeId, rarity, badge, reqLabel;
    public bool gems;
    public int price, reqMap;
}

/// <summary>
/// PATCH_03 - Hiệu ứng mua riêng. mode: trail (vệt đạn), upgrade (pháo hoa khi nâng cấp tháp),
/// aura (hào quang quanh tướng), steps (dấu chân), skill (bùng hạt khi tướng tung chiêu).
/// target: "tower" hoặc "hero".
/// </summary>
public class CosmeticFx
{
    public string id, name, desc, target, mode, themeId, rarity, badge, reqLabel, applies, when, duration;
    public FxStyle style;
    public bool gems;
    public int price, reqMap;
}

/// <summary>PATCH_03 - Danh mục trang phục tướng, trang phục tháp và hiệu ứng bán trong cửa hàng (dữ liệu tĩnh, không cần asset).</summary>
public static class SkinCatalog
{
    private static readonly string[] themeIds = { "fire", "ice", "poison", "arcane", "holy", "lava", "royal", "shadow", "silver" };
    private static readonly Dictionary<string, SkinTheme> themes = new Dictionary<string, SkinTheme>();
    private static List<HeroSkin> heroSkins;
    private static List<TowerSkin> towerSkins;
    private static List<CosmeticFx> fxList;

    // ------------------------------------------------------------------ Màu
    public static Palette3 PaletteOf(string themeId)
    {
        switch (themeId)
        {
            case "ice": return Palette3.Ice;
            case "poison": return Palette3.Poison;
            case "arcane": return Palette3.Arcane;
            case "holy": return Palette3.Holy;
            case "lava": return Palette3.Lava;
            case "royal": return Palette3.Royal;
            case "shadow": return Palette3.Shadow;
            case "silver": return Palette3.Silver;
            default: return Palette3.Fire;
        }
    }

    public static SkinTheme GetTheme(string themeId)
    {
        if (string.IsNullOrEmpty(themeId)) return null;
        SkinTheme t;
        if (themes.TryGetValue(themeId, out t)) return t;
        int k = System.Array.IndexOf(themeIds, themeId);
        t = new SkinTheme();
        t.key = k < 0 ? 99 : k + 1;
        t.id = themeId;
        t.pal = PaletteOf(themeId);
        t.tint = themeId == "silver" ? 0.7f : 0.85f;
        themes[themeId] = t;
        return t;
    }

    public static string ThemeName(string themeId)
    {
        switch (themeId)
        {
            case "ice": return "Băng giá";
            case "poison": return "Độc";
            case "arcane": return "Huyền bí";
            case "holy": return "Thánh";
            case "lava": return "Dung nham";
            case "royal": return "Hoàng gia";
            case "shadow": return "Bóng đêm";
            case "silver": return "Bạc";
            default: return "Lửa";
        }
    }

    public static string TowerName(string type)
    {
        if (type == "mage") return "Pháp sư";
        if (type == "cannon") return "Pháo";
        return "Cung";
    }

    public static string HeroShortName(string heroId)
    {
        switch (heroId)
        {
            case "Ranger": return "Cung Thủ";
            case "Mage": return "Pháp Sư";
            case "Paladin": return "Paladin";
            default: return "Hiệp Sĩ";
        }
    }

    /// <summary>Đã qua màn n chưa? (bật mở khóa tất cả để test thì luôn đúng)</summary>
    public static bool MapCleared(int n)
    {
        if (n <= 0) return true;
        if (SaveManager.UnlockEverything) return true;
        return PlayerPrefs.GetInt("Level_" + n + "_Cleared", 0) == 1;
    }

    // ------------------------------------------------------------------ Icon nhuộm màu (dùng cho thẻ cửa hàng / popup)
    public static Sprite Recolored(string spriteKey, string themeId)
    {
        Sprite s = UIAssets.Get(spriteKey);
        SkinTheme t = GetTheme(themeId);
        if (s == null || t == null) return s;
        return SpriteRecolor.Get(s, t);
    }

    public static Sprite HeroPortrait(string heroId, string themeId)
    {
        return Recolored("portrait_hero_" + heroId.ToLower(), themeId);
    }

    // ------------------------------------------------------------------ Truy vấn
    public static List<HeroSkin> AllHeroSkins { get { Init(); return heroSkins; } }
    public static List<TowerSkin> AllTowerSkins { get { Init(); return towerSkins; } }
    public static List<CosmeticFx> AllFx { get { Init(); return fxList; } }

    public static HeroSkin GetHeroSkin(string id)
    {
        Init();
        for (int i = 0; i < heroSkins.Count; i++) if (heroSkins[i].id == id) return heroSkins[i];
        return null;
    }

    public static TowerSkin GetTowerSkin(string id)
    {
        Init();
        for (int i = 0; i < towerSkins.Count; i++) if (towerSkins[i].id == id) return towerSkins[i];
        return null;
    }

    public static CosmeticFx GetFx(string id)
    {
        Init();
        for (int i = 0; i < fxList.Count; i++) if (fxList[i].id == id) return fxList[i];
        return null;
    }

    /// <summary>Trang phục của một tướng, trang phục gốc đứng đầu.</summary>
    public static List<HeroSkin> HeroSkinsOf(string heroId)
    {
        Init();
        List<HeroSkin> res = new List<HeroSkin>();
        for (int i = 0; i < heroSkins.Count; i++)
            if (string.Equals(heroSkins[i].heroId, heroId, System.StringComparison.OrdinalIgnoreCase)) res.Add(heroSkins[i]);
        return res;
    }

    // ------------------------------------------------------------------ Dữ liệu
    private static void Init()
    {
        if (heroSkins != null) return;

        heroSkins = new List<HeroSkin>();
        string[] heroes = { "Knight", "Ranger", "Mage", "Paladin" };
        for (int i = 0; i < heroes.Length; i++)
        {
            HeroSkin d = new HeroSkin();
            d.id = heroes[i].ToLower() + "_default";
            d.heroId = heroes[i];
            d.name = "Trang phục gốc";
            d.desc = "Bộ trang phục ban đầu của tướng.";
            d.themeId = "";
            d.rarity = "THƯỜNG";
            d.isDefault = true;
            heroSkins.Add(d);
        }
        AddHero("knight_lava", "Knight", "Hỏa Thần Dung Nham", "Giáp đá nóng chảy, lửa dung nham bốc quanh người.", "lava", "SỬ THI", 0, false, 9, "Qua màn 9", "");
        AddHero("knight_royal", "Knight", "Hiệp Sĩ Hoàng Gia", "Áo giáp vàng tía của cận vệ hoàng gia.", "royal", "HIẾM", 90, true, 0, "", "");
        AddHero("ranger_shadow", "Ranger", "Sát Thủ Bóng Đêm", "Áo choàng bóng đêm, ngọn lửa tím ma mị.", "shadow", "SỬ THI", 0, false, 6, "Qua màn 6", "");
        AddHero("ranger_forest", "Ranger", "Cung Thủ Rừng Thiêng", "Trang phục lá thiêng, ánh xanh nhấp nhô.", "poison", "HIẾM", 500, false, 0, "", "");
        AddHero("mage_ice", "Mage", "Pháp Sư Băng", "Áo băng giá, sương lạnh bao quanh pháp sư.", "ice", "SỬ THI", 0, false, 8, "Hạ Golem Băng", "");
        AddHero("mage_arcane", "Mage", "Pháp Sư Tinh Vân", "Áo tinh vân tím, tia sáng huyền bí.", "arcane", "HIẾM", 70, true, 0, "", "MỚI");
        AddHero("paladin_royal", "Paladin", "Thánh Kỵ Hoàng Gia", "Giáp hoàng gia dát vàng, hào quang ấm áp.", "royal", "HIẾM", 100, true, 0, "", "");
        AddHero("paladin_shadow", "Paladin", "Thánh Kỵ Bóng Đêm", "Giáp tím đen, ngọn lửa bóng tối lạnh lẽo.", "shadow", "HIẾM", 800, false, 0, "", "");

        towerSkins = new List<TowerSkin>();
        AddTower("tw_archer_ice", "archer", "Cung Băng Giá", "ice", "HIẾM", 700, false, 0, "", "");
        AddTower("tw_cannon_lava", "cannon", "Pháo Dung Nham", "lava", "HIẾM", 80, true, 0, "", "-20%");
        AddTower("tw_mage_royal", "mage", "Pháp Sư Hoàng Gia", "royal", "SỬ THI", 90, true, 0, "", "HOT");
        AddTower("tw_mage_shadow", "mage", "Pháp Sư Hắc Ám", "shadow", "SỬ THI", 0, false, 8, "Qua màn 8", "");
        AddTower("tw_archer_forest", "archer", "Cung Rừng Thiêng", "poison", "HIẾM", 0, false, 0, "", "");
        AddTower("tw_cannon_royal", "cannon", "Pháo Hoàng Gia", "royal", "SỬ THI", 90, true, 0, "", "MỚI");
        AddTower("tw_archer_lava", "archer", "Cung Dung Nham", "lava", "HIẾM", 800, false, 0, "", "");
        AddTower("tw_mage_ice", "mage", "Pháp Sư Băng Giá", "ice", "SỬ THI", 0, false, 8, "Hạ Golem Băng", "");

        fxList = new List<CosmeticFx>();
        AddFx("fx_trail_fire", "Vệt Đạn Lửa", "Đạn bay kéo theo vệt lửa 3 lớp màu.", "tower", "trail", FxStyle.Flame, "fire", "HIẾM", 500, false, 0, "", "", "Mọi tháp", "Khi bắn", "0,4 giây");
        AddFx("fx_mist_ice", "Sương Băng", "Làn sương lạnh bùng ra khi tướng tung chiêu.", "hero", "skill", FxStyle.Mist, "ice", "HIẾM", 60, true, 0, "", "MỚI", "Anh hùng", "Khi tung chiêu", "1 giây");
        AddFx("fx_firework_gold", "Pháo Hoa Vàng", "Pháo hoa vàng nổ khi nâng cấp tháp.", "tower", "upgrade", FxStyle.Stars, "royal", "SỬ THI", 70, true, 0, "", "HOT", "Mọi tháp", "Nâng cấp tháp", "1,2 giây");
        AddFx("fx_bolt_purple", "Tia Sét Tím", "Tia sáng tím bùng lên quanh tướng và điểm đánh.", "hero", "skill", FxStyle.Stars, "arcane", "HIẾM", 450, false, 0, "", "", "Anh hùng", "Khi tung chiêu", "1 giây");
        AddFx("fx_aura_holy", "Hào Quang Thánh", "Quầng sáng thánh luôn tỏa quanh tướng.", "hero", "aura", FxStyle.Holy, "holy", "SỬ THI", 80, true, 0, "", "", "Anh hùng", "Luôn bật", "Liên tục");
        AddFx("fx_smoke_poison", "Khói Độc", "Làn khói độc xanh lượn quanh tướng.", "hero", "aura", FxStyle.Smoke, "poison", "THƯỜNG", 0, false, 0, "", "", "Anh hùng", "Luôn bật", "Liên tục");
        AddFx("fx_steps_fire", "Dấu Chân Lửa", "Mỗi bước chân để lại tàn lửa nhỏ.", "hero", "steps", FxStyle.Flame, "fire", "SỬ THI", 0, false, 9, "Qua màn 9", "", "Anh hùng", "Khi di chuyển", "0,5 giây");
        AddFx("fx_rain_stars", "Mưa Sao", "Sao huyền bí rơi quanh tướng.", "hero", "aura", FxStyle.Stars, "arcane", "SỬ THI", 0, false, 10, "Hạ Rồng", "", "Anh hùng", "Luôn bật", "Liên tục");
    }

    private static void AddHero(string id, string hero, string name, string desc, string theme, string rarity, int price, bool gems, int reqMap, string reqLabel, string badge)
    {
        HeroSkin s = new HeroSkin();
        s.id = id; s.heroId = hero; s.name = name; s.desc = desc; s.themeId = theme; s.rarity = rarity;
        s.price = price; s.gems = gems; s.reqMap = reqMap; s.reqLabel = reqLabel; s.badge = badge;
        heroSkins.Add(s);
    }

    private static void AddTower(string id, string type, string name, string theme, string rarity, int price, bool gems, int reqMap, string reqLabel, string badge)
    {
        TowerSkin s = new TowerSkin();
        s.id = id; s.towerType = type; s.name = name; s.themeId = theme; s.rarity = rarity;
        s.desc = "Chỉ đổi hình ảnh tháp, không đổi sức mạnh.";
        s.price = price; s.gems = gems; s.reqMap = reqMap; s.reqLabel = reqLabel; s.badge = badge;
        towerSkins.Add(s);
    }

    private static void AddFx(string id, string name, string desc, string target, string mode, FxStyle style, string theme, string rarity, int price, bool gems, int reqMap, string reqLabel, string badge, string applies, string when, string duration)
    {
        CosmeticFx f = new CosmeticFx();
        f.id = id; f.name = name; f.desc = desc; f.target = target; f.mode = mode; f.style = style; f.themeId = theme; f.rarity = rarity;
        f.price = price; f.gems = gems; f.reqMap = reqMap; f.reqLabel = reqLabel; f.badge = badge;
        f.applies = applies; f.when = when; f.duration = duration;
        fxList.Add(f);
    }
}
