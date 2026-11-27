using UnityEngine;

/// <summary>
/// PATCH_03 - Nâng cấp VĨNH VIỄN cho mọi tháp (mua bằng gem ở cửa hàng: Tháp &gt; Vĩnh viễn).
/// Mỗi mục tối đa 5 cấp. Turret đọc các hệ số này khi bắn / nâng cấp.
/// </summary>
public static class PermanentUpgrades
{
    public const int MaxLevel = 5;

    public static int Level(string id) { return PlayerPrefs.GetInt("Perm_" + id, 0); }

    public static void SetLevel(string id, int level)
    {
        PlayerPrefs.SetInt("Perm_" + id, Mathf.Clamp(level, 0, MaxLevel));
        PlayerPrefs.Save();
    }

    /// <summary>Giá gem của cấp kế tiếp (0 nếu đã tối đa).</summary>
    public static int NextCost(string id)
    {
        int lv = Level(id);
        if (lv >= MaxLevel) return 0;
        if (id == "range") return 30 + 15 * lv;
        return 40 + 20 * lv;
    }

    public static float DamageMult { get { return 1f + 0.04f * Level("damage"); } }
    public static float RangeMult { get { return 1f + 0.03f * Level("range"); } }
    public static float RateMult { get { return 1f + 0.04f * Level("rate"); } }
}
