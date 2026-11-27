using UnityEngine;

/// <summary>PATCH_03 - Lưu sở hữu / trang bị (PlayerPrefs). Cửa hàng, màn chọn tướng và trong trận đều đọc từ đây.</summary>
public static class SkinStore
{
    /// <summary>Tăng mỗi khi mua hoặc đổi trang bị, để các bộ áp skin đang chạy trong trận tự cập nhật.</summary>
    public static int Version { get; private set; }

    private static void Touch()
    {
        Version++;
        PlayerPrefs.Save();
    }

    private static string Low(string s) { return string.IsNullOrEmpty(s) ? "" : s.ToLower(); }

    // ------------------------------------------------------------------ Trang phục tướng
    public static bool IsHeroSkinOwned(HeroSkin s)
    {
        return s != null && (s.isDefault || PlayerPrefs.GetInt("Skin_Owned_" + s.id, 0) == 1);
    }

    public static void OwnHeroSkin(HeroSkin s)
    {
        if (s == null) return;
        PlayerPrefs.SetInt("Skin_Owned_" + s.id, 1);
        Touch();
    }

    /// <summary>Trang phục đang mặc của tướng; null = trang phục gốc.</summary>
    public static HeroSkin EquippedHeroSkin(string heroId)
    {
        string id = PlayerPrefs.GetString("Skin_Equip_Hero_" + Low(heroId), "");
        if (string.IsNullOrEmpty(id)) return null;
        HeroSkin s = SkinCatalog.GetHeroSkin(id);
        if (s == null || s.isDefault || !IsHeroSkinOwned(s)) return null;
        return s;
    }

    public static void EquipHeroSkin(string heroId, HeroSkin s)
    {
        string key = "Skin_Equip_Hero_" + Low(heroId);
        if (s == null || s.isDefault) PlayerPrefs.DeleteKey(key);
        else PlayerPrefs.SetString(key, s.id);
        Touch();
    }

    // ------------------------------------------------------------------ Trang phục tháp
    public static bool IsTowerSkinOwned(TowerSkin s)
    {
        return s != null && PlayerPrefs.GetInt("TSkin_Owned_" + s.id, 0) == 1;
    }

    public static void OwnTowerSkin(TowerSkin s)
    {
        if (s == null) return;
        PlayerPrefs.SetInt("TSkin_Owned_" + s.id, 1);
        Touch();
    }

    /// <summary>Trang phục đang mặc của một loại tháp (archer / mage / cannon); null = hình gốc.</summary>
    public static TowerSkin EquippedTowerSkin(string towerType)
    {
        string id = PlayerPrefs.GetString("TSkin_Equip_" + Low(towerType), "");
        if (string.IsNullOrEmpty(id)) return null;
        TowerSkin s = SkinCatalog.GetTowerSkin(id);
        if (s == null || !IsTowerSkinOwned(s)) return null;
        return s;
    }

    public static void EquipTowerSkin(string towerType, TowerSkin s)
    {
        string key = "TSkin_Equip_" + Low(towerType);
        if (s == null) PlayerPrefs.DeleteKey(key);
        else PlayerPrefs.SetString(key, s.id);
        Touch();
    }

    // ------------------------------------------------------------------ Hiệu ứng
    public static bool IsFxOwned(CosmeticFx f)
    {
        return f != null && PlayerPrefs.GetInt("Fx_Owned_" + f.id, 0) == 1;
    }

    public static void OwnFx(CosmeticFx f)
    {
        if (f == null) return;
        PlayerPrefs.SetInt("Fx_Owned_" + f.id, 1);
        Touch();
    }

    /// <summary>Hiệu ứng đang bật cho "tower" hoặc "hero"; null = không có.</summary>
    public static CosmeticFx EquippedFx(string target)
    {
        string id = PlayerPrefs.GetString("Fx_Equip_" + Low(target), "");
        if (string.IsNullOrEmpty(id)) return null;
        CosmeticFx f = SkinCatalog.GetFx(id);
        if (f == null || !IsFxOwned(f)) return null;
        return f;
    }

    public static void EquipFx(string target, CosmeticFx f)
    {
        string key = "Fx_Equip_" + Low(target);
        if (f == null) PlayerPrefs.DeleteKey(key);
        else PlayerPrefs.SetString(key, f.id);
        Touch();
    }
}
