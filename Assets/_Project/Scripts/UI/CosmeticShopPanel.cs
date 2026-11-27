using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// PATCH_03 - Nội dung tab Tướng và tab Tháp của cửa hàng: trang phục tướng, trang phục tháp, hiệu ứng, nâng cấp vĩnh viễn.
/// ShopUI vẫn vẽ tab Vật phẩm như cũ; tab Gói giữ "Sắp ra mắt". Trang phục / hiệu ứng chỉ đổi hình ảnh.
/// Dựng bằng code theo toạ độ thiết kế 1280x720 (gốc trên-trái), đúng khung với ShopUI.
/// </summary>
public class CosmeticShopPanel
{
    private enum Kind { HeroSkin, TowerSkin, Fx, Perm }

    private class Entry
    {
        public Kind kind;
        public HeroSkin hero;
        public TowerSkin tower;
        public CosmeticFx fx;
        public string permId;
        public string name, desc, rarity, badge, themeId;
        public FxStyle style = FxStyle.Flame;
    }

    private static readonly Vector2 TL = new Vector2(0f, 1f);
    private static readonly Vector2 MID = new Vector2(0.5f, 0.5f);
    private static readonly string[] FilterNames = { "Trang phục", "Hiệu ứng", "Vĩnh viễn" };

    private readonly RectTransform page;
    private readonly Action<string> setStatus;
    private readonly Action refreshAll;
    private int tab = -1;
    private int filter;      // tab Tháp: 0 Trang phục, 1 Hiệu ứng, 2 Vĩnh viễn
    private int selected;

    public CosmeticShopPanel(Transform parent, Action<string> statusCallback, Action refreshCallback)
    {
        setStatus = statusCallback;
        refreshAll = refreshCallback;
        page = UIKit.Box(parent, "CosmeticPage", TL, TL, Vector2.zero, new Vector2(1280f, 720f));
        page.gameObject.SetActive(false);
    }

    /// <summary>Gọi mỗi lần ShopUI làm mới: tab 0 (Tướng) và 1 (Tháp) hiện nội dung này, tab khác thì ẩn.</summary>
    public void Show(int shopTab)
    {
        bool mine = shopTab == 0 || shopTab == 1;
        if (!mine)
        {
            tab = shopTab;
            page.gameObject.SetActive(false);
            return;
        }
        if (tab != shopTab) { tab = shopTab; selected = 0; }
        page.gameObject.SetActive(true);
        Rebuild();
    }

    // ------------------------------------------------------------------ helpers
    private Image DI(string name, string key, float x, float y, float w, float h, bool sliced = false, bool raycast = false)
    {
        return UIKit.Img(page, name, key, TL, TL, new Vector2(x, -y), new Vector2(w, h), sliced, raycast);
    }

    private TextMeshProUGUI DT(string text, float size, Color col, float x, float y, float w, float h,
        TextAlignmentOptions al = TextAlignmentOptions.Center, FontStyles st = FontStyles.Bold)
    {
        return UIKit.Text(page, "Txt", text, size, col, TL, TL, new Vector2(x, -y), new Vector2(w, h), al, st);
    }

    private static string RarityTag(string r)
    {
        return r == "THƯỜNG" ? "tag_green" : (r == "HIẾM" ? "tag_purple" : "tag_gold");
    }

    // ------------------------------------------------------------------ dữ liệu
    private List<Entry> BuildList()
    {
        List<Entry> res = new List<Entry>();
        if (tab == 0)
        {
            List<HeroSkin> all = SkinCatalog.AllHeroSkins;
            for (int i = 0; i < all.Count; i++)
            {
                HeroSkin s = all[i];
                if (s.isDefault) continue;
                Entry e = new Entry();
                e.kind = Kind.HeroSkin; e.hero = s;
                e.name = s.name; e.desc = s.desc; e.rarity = s.rarity; e.badge = s.badge; e.themeId = s.themeId;
                res.Add(e);
            }
        }
        else if (filter == 0)
        {
            List<TowerSkin> all = SkinCatalog.AllTowerSkins;
            for (int i = 0; i < all.Count; i++)
            {
                TowerSkin s = all[i];
                Entry e = new Entry();
                e.kind = Kind.TowerSkin; e.tower = s;
                e.name = s.name; e.desc = s.desc; e.rarity = s.rarity; e.badge = s.badge; e.themeId = s.themeId;
                res.Add(e);
            }
        }
        else if (filter == 1)
        {
            List<CosmeticFx> all = SkinCatalog.AllFx;
            for (int i = 0; i < all.Count; i++)
            {
                CosmeticFx f = all[i];
                Entry e = new Entry();
                e.kind = Kind.Fx; e.fx = f; e.style = f.style;
                e.name = f.name; e.desc = f.desc; e.rarity = f.rarity; e.badge = f.badge; e.themeId = f.themeId;
                res.Add(e);
            }
        }
        else
        {
            string[] ids = { "damage", "range", "rate" };
            string[] names = { "Sát Thương Vĩnh Viễn", "Tầm Bắn Vĩnh Viễn", "Tốc Bắn Vĩnh Viễn" };
            string[] descs =
            {
                "Mỗi cấp tăng 4% sát thương của mọi tháp ở mọi màn (tối đa 5 cấp).",
                "Mỗi cấp tăng 3% tầm bắn của mọi tháp ở mọi màn (tối đa 5 cấp).",
                "Mỗi cấp tăng 4% tốc độ bắn của mọi tháp ở mọi màn (tối đa 5 cấp)."
            };
            string[] themes = { "fire", "ice", "arcane" };
            for (int i = 0; i < ids.Length; i++)
            {
                Entry e = new Entry();
                e.kind = Kind.Perm; e.permId = ids[i];
                e.name = names[i]; e.desc = descs[i]; e.rarity = "SỬ THI"; e.badge = ""; e.themeId = themes[i];
                res.Add(e);
            }
        }
        return res;
    }

    private CosmeticState StateOf(Entry e)
    {
        switch (e.kind)
        {
            case Kind.HeroSkin: return CosmeticShop.StateOf(e.hero);
            case Kind.TowerSkin: return CosmeticShop.StateOf(e.tower);
            case Kind.Fx: return CosmeticShop.StateOf(e.fx);
            default: return PermanentUpgrades.Level(e.permId) >= PermanentUpgrades.MaxLevel ? CosmeticState.Maxed : CosmeticState.Buy;
        }
    }

    private int PriceOf(Entry e)
    {
        switch (e.kind)
        {
            case Kind.HeroSkin: return e.hero.price;
            case Kind.TowerSkin: return e.tower.price;
            case Kind.Fx: return e.fx.price;
            default: return PermanentUpgrades.NextCost(e.permId);
        }
    }

    private bool GemsOf(Entry e)
    {
        switch (e.kind)
        {
            case Kind.HeroSkin: return e.hero.gems;
            case Kind.TowerSkin: return e.tower.gems;
            case Kind.Fx: return e.fx.gems;
            default: return true;
        }
    }

    private string ReqOf(Entry e)
    {
        switch (e.kind)
        {
            case Kind.HeroSkin: return e.hero.reqLabel;
            case Kind.TowerSkin: return e.tower.reqLabel;
            case Kind.Fx: return e.fx.reqLabel;
            default: return "";
        }
    }

    private Sprite IconOf(Entry e)
    {
        if (e.kind == Kind.HeroSkin) return SkinCatalog.HeroPortrait(e.hero.heroId, e.themeId);
        if (e.kind == Kind.TowerSkin) return SkinCatalog.Recolored("icon_tower_" + e.tower.towerType, e.themeId);
        return null;
    }

    // ------------------------------------------------------------------ dựng giao diện
    private void Rebuild()
    {
        for (int i = page.childCount - 1; i >= 0; i--)
        {
            GameObject old = page.GetChild(i).gameObject;
            old.SetActive(false);
            UnityEngine.Object.Destroy(old);
        }

        List<Entry> list = BuildList();
        if (list.Count == 0) return;
        selected = Mathf.Clamp(selected, 0, list.Count - 1);
        BuildMain(list);
        BuildDetail(list[selected]);
    }

    private void BuildMain(List<Entry> list)
    {
        DI("MainPanel", "panel_dark_9slice", 148f, 84f, 796f, 540f, true, true);

        string hint;
        if (tab == 0)
        {
            DT("Trang phục Tướng", 22f, Color.white, 176f, 100f, 400f, 34f, TextAlignmentOptions.Left);
            hint = "Mua hoặc nhận trang phục rồi trang bị cho tướng (cũng mở được ở màn chọn tướng).";
        }
        else
        {
            for (int k = 0; k < FilterNames.Length; k++)
            {
                int idx = k;
                bool on = (k == filter);
                Image chip = DI("Filter_" + k, on ? "btn_wide_green" : "btn_wide_lavender", 176f + k * 168f, 98f, 160f, 40f, true, true);
                UIKit.MakeButton(chip, null, () => { filter = idx; selected = 0; if (refreshAll != null) refreshAll(); });
                UIKit.Text(chip.transform, "Lbl", FilterNames[k], 16f, Color.white, MID, MID, Vector2.zero, new Vector2(150f, 36f));
            }
            hint = filter == 2
                ? "Nâng cấp vĩnh viễn bằng gem – áp dụng cho mọi tháp ở mọi màn."
                : "Chỉ đổi hình ảnh, không đổi sức mạnh. Chọn thẻ để xem trước.";
        }
        DT(hint, 14f, UIKit.Muted, 176f, 142f, 740f, 24f, TextAlignmentOptions.Left, FontStyles.Normal);

        for (int i = 0; i < list.Count; i++)
        {
            float cx = 170f + (i % 4) * 194f;
            float cy = 174f + (i / 4) * 216f;
            BuildCard(list[i], i, cx, cy);
        }
    }

    private void BuildCard(Entry e, int i, float cx, float cy)
    {
        int idx = i;
        CosmeticState st = StateOf(e);
        string bg = i == selected ? "shop_card_selected" : (st == CosmeticState.Equipped || st == CosmeticState.Owned ? "shop_card_owned" : "shop_card_bg");
        Image card = DI("Card_" + i, bg, cx, cy, 184f, 204f, true, true);
        UIKit.MakeButton(card, null, () => { selected = idx; Rebuild(); });

        Image glow = UIKit.Img(card.transform, "Glow", "badge_circle", TL, TL, new Vector2(32f, -22f), new Vector2(120f, 120f));
        glow.color = new Color(1f, 1f, 1f, 0.1f);

        Sprite ic = IconOf(e);
        if (ic != null)
        {
            Image icon = UIKit.Img(card.transform, "Icon", "badge_circle", TL, TL, new Vector2(28f, -14f), new Vector2(128f, 128f));
            icon.sprite = ic;
            icon.preserveAspect = true;
            if (st == CosmeticState.Locked) icon.color = new Color(0.45f, 0.45f, 0.5f, 1f);
        }
        if (!string.IsNullOrEmpty(e.themeId))
            UIFlameEmitter.Create(card.transform, new Vector2(92f, -138f), new Vector2(120f, 100f), SkinCatalog.PaletteOf(e.themeId), e.style, 9);

        if (e.kind == Kind.Perm)
            UIKit.Text(card.transform, "Lv", "Cấp " + PermanentUpgrades.Level(e.permId) + "/" + PermanentUpgrades.MaxLevel, 18f, UIKit.Gold, TL, TL, new Vector2(4f, -54f), new Vector2(176f, 28f));

        TextMeshProUGUI nm = UIKit.Text(card.transform, "Name", e.name, 17f, Color.white, TL, TL, new Vector2(4f, -138f), new Vector2(176f, 28f));
        nm.enableAutoSizing = true;
        nm.fontSizeMin = 11f;
        nm.fontSizeMax = 17f;

        Image chip = UIKit.Img(card.transform, "StateChip", "hud_chip_bg", TL, TL, new Vector2(12f, -166f), new Vector2(160f, 32f), true);
        if (st == CosmeticState.Buy)
        {
            UIKit.Img(chip.transform, "Ic", GemsOf(e) ? "icon_gem" : "icon_coin", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(22f, 22f));
            UIKit.Text(chip.transform, "Price", PriceOf(e).ToString("N0"), 17f, UIKit.Gold, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(38f, 0f), new Vector2(116f, 28f), TextAlignmentOptions.Left);
        }
        else
        {
            string label;
            Color col = Color.white;
            switch (st)
            {
                case CosmeticState.Equipped: label = e.kind == Kind.Fx ? "ĐANG BẬT" : "ĐANG DÙNG"; col = UIKit.Green; break;
                case CosmeticState.Owned: label = "ĐÃ SỞ HỮU"; break;
                case CosmeticState.Free: label = "MIỄN PHÍ"; col = UIKit.Green; break;
                case CosmeticState.Maxed: label = "TỐI ĐA"; col = UIKit.Gold; break;
                default: label = string.IsNullOrEmpty(ReqOf(e)) ? "KHÓA" : ReqOf(e); col = UIKit.Muted; break;
            }
            UIKit.Text(chip.transform, "State", label, 14f, col, MID, MID, Vector2.zero, new Vector2(156f, 28f));
        }

        if (!string.IsNullOrEmpty(e.badge))
        {
            Image tag = UIKit.Img(card.transform, "Tag", e.badge == "MỚI" ? "tag_green" : "tag_red", TL, TL, new Vector2(6f, -8f), new Vector2(62f, 26f), true);
            UIKit.Text(tag.transform, "T", e.badge, 13f, Color.white, MID, MID, Vector2.zero, new Vector2(62f, 26f));
        }

        if (st == CosmeticState.Equipped)
            UIKit.Img(card.transform, "OwnedFlag", "btn_check", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-6f, 40f), new Vector2(40f, 40f));
    }

    private void BuildDetail(Entry e)
    {
        CosmeticState st = StateOf(e);
        DI("DetailPanel", "panel_purple_9slice", 964f, 84f, 292f, 540f, true, true);

        Image icon = DI("DetailIcon", "badge_circle", 1010f, 110f, 200f, 200f);
        Sprite ic = IconOf(e);
        if (ic != null)
        {
            icon.sprite = ic;
            icon.preserveAspect = true;
            if (st == CosmeticState.Locked) icon.color = new Color(0.45f, 0.45f, 0.5f, 1f);
        }
        else icon.color = new Color(1f, 1f, 1f, 0.08f);

        // xem trước ngọn lửa 3 lớp màu (không đổi sức mạnh)
        if (!string.IsNullOrEmpty(e.themeId))
            UIFlameEmitter.Create(page, new Vector2(1110f, -300f), new Vector2(200f, 150f), SkinCatalog.PaletteOf(e.themeId), e.style, 13);

        TextMeshProUGUI nm = DT(e.name, 24f, Color.white, 974f, 316f, 272f, 40f);
        nm.enableAutoSizing = true;
        nm.fontSizeMin = 14f;
        nm.fontSizeMax = 24f;

        Image rar = DI("Rarity", RarityTag(e.rarity), 1050f, 358f, 120f, 30f, true);
        UIKit.Text(rar.transform, "T", e.rarity, 14f, Color.white, MID, MID, Vector2.zero, new Vector2(120f, 30f));

        string l1 = "", l2 = "";
        switch (e.kind)
        {
            case Kind.HeroSkin:
                l1 = "Tướng: " + SkinCatalog.HeroShortName(e.hero.heroId);
                l2 = "Màu: " + SkinCatalog.ThemeName(e.themeId);
                break;
            case Kind.TowerSkin:
                l1 = "Tháp: " + SkinCatalog.TowerName(e.tower.towerType);
                l2 = "Màu: " + SkinCatalog.ThemeName(e.themeId);
                break;
            case Kind.Fx:
                l1 = "Áp dụng: " + e.fx.applies;
                l2 = string.IsNullOrEmpty(e.fx.when) ? "" : "Khi: " + e.fx.when;
                break;
            default:
                int lv = PermanentUpgrades.Level(e.permId);
                int per = e.permId == "range" ? 3 : 4;
                l1 = "Cấp: " + lv + "/" + PermanentUpgrades.MaxLevel;
                l2 = "Đang cộng: +" + (per * lv) + "%";
                break;
        }
        DT(l1, 15f, UIKit.Muted, 984f, 396f, 252f, 24f, TextAlignmentOptions.Left, FontStyles.Normal);
        DT(l2, 15f, UIKit.Muted, 984f, 420f, 252f, 24f, TextAlignmentOptions.Left, FontStyles.Normal);
        DT(e.desc, 14f, UIKit.Muted, 984f, 448f, 252f, 56f, TextAlignmentOptions.TopLeft, FontStyles.Normal);
        DT(e.kind == Kind.Perm ? "Áp dụng cho mọi tháp, mọi màn." : "Chỉ đổi hình ảnh – không đổi sức mạnh.", 12f, UIKit.Gold, 984f, 518f, 252f, 24f, TextAlignmentOptions.TopLeft, FontStyles.Normal);

        string key, pressed, label;
        bool priceBtn = false;
        switch (st)
        {
            case CosmeticState.Equipped:
                key = "btn_wide_lavender"; pressed = "btn_wide_lavender_pressed";
                label = e.kind == Kind.Fx ? "ĐANG BẬT · TẮT" : "ĐANG DÙNG · GỠ";
                break;
            case CosmeticState.Owned:
                key = "btn_wide_green"; pressed = "btn_wide_green_pressed"; label = "TRANG BỊ";
                break;
            case CosmeticState.Free:
                key = "btn_wide_green"; pressed = "btn_wide_green_pressed"; label = "NHẬN MIỄN PHÍ";
                break;
            case CosmeticState.Buy:
                key = "btn_wide_orange"; pressed = "btn_wide_orange_pressed"; label = PriceOf(e).ToString("N0"); priceBtn = true;
                break;
            case CosmeticState.Maxed:
                key = "btn_wide_lavender"; pressed = "btn_wide_lavender_pressed"; label = "TỐI ĐA";
                break;
            default:
                key = "btn_wide_disabled"; pressed = null;
                label = string.IsNullOrEmpty(ReqOf(e)) ? "KHÓA" : "KHÓA: " + ReqOf(e);
                break;
        }

        Image btn = DI("ActBtn", key, 985f, 556f, 250f, 60f, true, true);
        UIKit.MakeButton(btn, pressed, () => OnAct(e));
        if (priceBtn)
        {
            UIKit.Img(btn.transform, "Ic", GemsOf(e) ? "icon_gem" : "icon_coin", MID, MID, new Vector2(-40f, 3f), new Vector2(32f, 32f));
            UIKit.Text(btn.transform, "Lbl", label, 26f, Color.white, MID, MID, new Vector2(20f, 3f), new Vector2(140f, 40f));
        }
        else
        {
            UIKit.Text(btn.transform, "Lbl", label, 20f, Color.white, MID, MID, new Vector2(0f, 3f), new Vector2(230f, 40f));
        }
    }

    // ------------------------------------------------------------------ hành động
    private void OnAct(Entry e)
    {
        string msg;
        switch (e.kind)
        {
            case Kind.HeroSkin: msg = CosmeticShop.Act(e.hero); break;
            case Kind.TowerSkin: msg = CosmeticShop.Act(e.tower); break;
            case Kind.Fx: msg = CosmeticShop.Act(e.fx); break;
            default: msg = BuyPermanent(e); break;
        }
        if (setStatus != null) setStatus(msg);
        if (refreshAll != null) refreshAll();
    }

    private string BuyPermanent(Entry e)
    {
        int lv = PermanentUpgrades.Level(e.permId);
        if (lv >= PermanentUpgrades.MaxLevel) return "Đã đạt cấp tối đa!";
        int cost = PermanentUpgrades.NextCost(e.permId);
        if (!CosmeticShop.Spend(cost, true)) return CosmeticShop.NotEnough(true);
        PermanentUpgrades.SetLevel(e.permId, lv + 1);
        return "Đã nâng " + e.name + " lên cấp " + (lv + 1) + "!";
    }
}
