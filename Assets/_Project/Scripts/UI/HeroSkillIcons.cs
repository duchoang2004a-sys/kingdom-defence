using UnityEngine;

/// <summary>
/// PATCH_02 - Icon đánh thường / chiêu 1 / chiêu 2 theo từng tướng (Resources/UI/icon_hero_{id}_{atk|s1|s2}).
/// Chưa có icon riêng thì dùng icon cũ (kiếm / chiêu 1 / chiêu 2) để UI không bao giờ trống.
/// </summary>
public static class HeroSkillIcons
{
    /// <param name="slot">0 = đánh thường, 1 = chiêu 1, 2 = chiêu 2</param>
    public static Sprite Get(string heroId, int slot)
    {
        string id = string.IsNullOrEmpty(heroId) ? "knight" : heroId.ToLowerInvariant();
        string suffix = slot == 0 ? "atk" : (slot == 1 ? "s1" : "s2");
        Sprite s = HudIcons.Get("icon_hero_" + id + "_" + suffix);
        if (s != null) return s;
        return HudIcons.Get(slot == 0 ? "item_weapon_sword" : (slot == 1 ? "icon_skill_hero1_strike" : "icon_skill_hero2_aura"));
    }
}
