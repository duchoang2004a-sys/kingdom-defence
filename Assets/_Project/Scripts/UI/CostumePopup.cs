using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// PATCH_03 - Popup "Trang phục" mở từ thẻ tướng ở màn chọn tướng.
/// Xem trước ngọn lửa 3 lớp màu của từng trang phục; mua / nhận / trang bị / gỡ. Chỉ đổi hình ảnh, không đổi sức mạnh.
/// Gọi: CostumePopup.Open(heroId, onClose). Toạ độ thiết kế 1280x720 (gốc trên-trái), phóng 1.5 lên 1920x1080.
/// </summary>
public class CostumePopup : MonoBehaviour
{
    private static CostumePopup instance;

    private GameObject root;
    private RectTransform design;
    private RectTransform cardsHolder;
    private TextMeshProUGUI titleText, goldText, gemText, statusText;
    private string heroId = "Knight";
    private Action onClose;
    private float statusTimer;
    private bool built;

    private static readonly Vector2 TL = new Vector2(0f, 1f);
    private static readonly Vector2 MID = new Vector2(0.5f, 0.5f);

    public static void Open(string hero, Action closeCallback)
    {
        if (instance == null)
        {
            GameObject go = new GameObject("CostumePopup");
            instance = go.AddComponent<CostumePopup>();
        }
        instance.Show(hero, closeCallback);
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    private void Show(string hero, Action closeCallback)
    {
        heroId = string.IsNullOrEmpty(hero) ? "Knight" : hero;
        onClose = closeCallback;
        if (!built) Build();
        root.SetActive(true);
        SetStatus("");
        Rebuild();
    }

    private void Close()
    {
        if (root != null) root.SetActive(false);
        Action cb = onClose;
        onClose = null;
        if (cb != null) cb();
    }

    private void Update()
    {
        if (root == null || !root.activeSelf) return;
        if (statusTimer > 0f)
        {
            statusTimer -= Time.unscaledDeltaTime;
            if (statusTimer <= 0f && statusText != null) statusText.text = "";
        }
    }

    private void SetStatus(string msg)
    {
        if (statusText == null) return;
        statusText.text = msg;
        statusTimer = 2.2f;
    }

    // ------------------------------------------------------------------ helpers (toạ độ thiết kế, gốc trên-trái)
    private Image DI(Transform parent, string name, string key, float x, float y, float w, float h, bool sliced = false, bool raycast = false)
    {
        return UIKit.Img(parent, name, key, TL, TL, new Vector2(x, -y), new Vector2(w, h), sliced, raycast);
    }

    private TextMeshProUGUI DT(Transform parent, string text, float size, Color col, float x, float y, float w, float h,
        TextAlignmentOptions al = TextAlignmentOptions.Center, FontStyles st = FontStyles.Bold)
    {
        return UIKit.Text(parent, "Txt", text, size, col, TL, TL, new Vector2(x, -y), new Vector2(w, h), al, st);
    }

    private static string RarityTag(string r)
    {
        return r == "THƯỜNG" ? "tag_green" : (r == "HIẾM" ? "tag_purple" : "tag_gold");
    }

    // ------------------------------------------------------------------ Build
    private void Build()
    {
        built = true;

        GameObject canvasGo = new GameObject("CostumeCanvas", typeof(RectTransform));
        canvasGo.transform.SetParent(transform, false);
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 600;
        CanvasScaler cs = canvasGo.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        cs.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();
        root = canvasGo;

        UIKit.Solid(canvasGo.transform, "Dim", new Color(0.03f, 0.04f, 0.1f, 0.8f), true);

        design = UIKit.Box(canvasGo.transform, "Design", MID, MID, Vector2.zero, new Vector2(1280f, 720f));
        design.localScale = new Vector3(1.5f, 1.5f, 1f);

        DI(design, "Panel", "panel_dark_9slice", 140f, 70f, 1000f, 580f, true, true);

        Image rib = DI(design, "Ribbon", "ribbon_title_orange", 405f, 40f, 470f, 104f);
        titleText = UIKit.Text(rib.transform, "Title", "TRANG PHỤC", 30f, Color.white, new Vector2(0.5f, 0.56f), MID, Vector2.zero, new Vector2(430f, 60f));

        UIKit.IconButton(design, "BtnClose", "btn_close", "btn_close_pressed", TL, TL, new Vector2(1064f, -86f), new Vector2(60f, 60f), Close);

        Image goldChip = DI(design, "GoldChip", "hud_chip_bg", 170f, 150f, 200f, 44f, true);
        UIKit.Img(goldChip.transform, "Icon", "icon_coin", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(30f, 30f));
        goldText = UIKit.Text(goldChip.transform, "Val", "0", 22f, Color.white, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(48f, 0f), new Vector2(140f, 36f), TextAlignmentOptions.Left);

        Image gemChip = DI(design, "GemChip", "hud_chip_bg", 390f, 150f, 170f, 44f, true);
        UIKit.Img(gemChip.transform, "Icon", "icon_gem", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(30f, 30f));
        gemText = UIKit.Text(gemChip.transform, "Val", "0", 22f, Color.white, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(48f, 0f), new Vector2(110f, 36f), TextAlignmentOptions.Left);

        DT(design, "Chỉ đổi hình ảnh – không đổi sức mạnh.", 16f, UIKit.Muted, 640f, 156f, 470f, 32f, TextAlignmentOptions.Right, FontStyles.Normal);

        cardsHolder = UIKit.Box(design, "Cards", TL, TL, Vector2.zero, new Vector2(1280f, 720f));

        statusText = DT(design, "", 20f, UIKit.Green, 200f, 616f, 880f, 30f);
        root.SetActive(false);
    }

    private void Rebuild()
    {
        if (goldText != null) goldText.text = ShopWallet.Gold.ToString("N0");
        if (gemText != null) gemText.text = ShopWallet.Gems.ToString("N0");
        if (titleText != null) titleText.text = "TRANG PHỤC " + SkinCatalog.HeroShortName(heroId).ToUpperInvariant();

        for (int i = cardsHolder.childCount - 1; i >= 0; i--)
        {
            GameObject old = cardsHolder.GetChild(i).gameObject;
            old.SetActive(false);
            Destroy(old);
        }

        List<HeroSkin> skins = SkinCatalog.HeroSkinsOf(heroId);
        int n = skins.Count;
        if (n == 0) return;
        float w = Mathf.Min(290f, (940f - 16f * (n - 1)) / n);
        float totalW = n * w + (n - 1) * 16f;
        float x0 = 140f + (1000f - totalW) * 0.5f;
        for (int i = 0; i < n; i++) BuildCard(skins[i], x0 + i * (w + 16f), 214f, w, 396f);
    }

    private void BuildCard(HeroSkin s, float x, float y, float w, float h)
    {
        CosmeticState st = CosmeticShop.StateOf(s);
        string bg = st == CosmeticState.Equipped ? "shop_card_selected" : (st == CosmeticState.Owned ? "shop_card_owned" : "shop_card_bg");
        Image card = DI(cardsHolder, "Card_" + s.id, bg, x, y, w, h, true, true);
        HeroSkin skin = s;
        float cx = w * 0.5f;

        // chân dung (nhuộm theo trang phục)
        Sprite portrait = s.isDefault ? UIAssets.Get("portrait_hero_" + s.heroId.ToLowerInvariant()) : SkinCatalog.HeroPortrait(s.heroId, s.themeId);
        Image pic = UIKit.Img(card.transform, "Portrait", "badge_circle", TL, TL, new Vector2(cx - 80f, -34f), new Vector2(160f, 160f));
        if (portrait != null) { pic.sprite = portrait; pic.preserveAspect = true; }
        else pic.color = new Color(1f, 1f, 1f, 0.1f);
        if (st == CosmeticState.Locked && portrait != null) pic.color = new Color(0.45f, 0.45f, 0.5f, 1f);

        // xem trước ngọn lửa 3 lớp màu (luôn nhấp nhô)
        if (!s.isDefault && !string.IsNullOrEmpty(s.themeId))
            UIFlameEmitter.Create(card.transform, new Vector2(cx, -178f), new Vector2(150f, 120f), SkinCatalog.PaletteOf(s.themeId), FxStyle.Flame, 11);

        TextMeshProUGUI nm = UIKit.Text(card.transform, "Name", s.name, 20f, Color.white, TL, TL, new Vector2(8f, -204f), new Vector2(w - 16f, 54f));
        nm.enableAutoSizing = true;
        nm.fontSizeMin = 13f;
        nm.fontSizeMax = 20f;

        Image tag = UIKit.Img(card.transform, "Rarity", RarityTag(s.rarity), TL, TL, new Vector2(cx - 55f, -262f), new Vector2(110f, 28f), true);
        UIKit.Text(tag.transform, "T", s.rarity, 14f, Color.white, MID, MID, Vector2.zero, new Vector2(110f, 28f));

        UIKit.Text(card.transform, "Desc", s.desc, 14f, UIKit.Muted, TL, TL, new Vector2(12f, -296f), new Vector2(w - 24f, 52f), TextAlignmentOptions.Top, FontStyles.Normal);

        if (!string.IsNullOrEmpty(s.badge))
        {
            Image b = UIKit.Img(card.transform, "Badge", s.badge == "MỚI" ? "tag_green" : "tag_red", TL, TL, new Vector2(6f, -8f), new Vector2(62f, 26f), true);
            UIKit.Text(b.transform, "T", s.badge, 13f, Color.white, MID, MID, Vector2.zero, new Vector2(62f, 26f));
        }

        // nút hành động theo trạng thái
        string key, pressed, label;
        bool priceBtn = false;
        switch (st)
        {
            case CosmeticState.Equipped:
                key = "btn_wide_lavender"; pressed = "btn_wide_lavender_pressed";
                label = s.isDefault ? "ĐANG MẶC" : "ĐANG MẶC · GỠ";
                break;
            case CosmeticState.Owned:
                key = "btn_wide_green"; pressed = "btn_wide_green_pressed"; label = "TRANG BỊ";
                break;
            case CosmeticState.Free:
                key = "btn_wide_green"; pressed = "btn_wide_green_pressed"; label = "NHẬN MIỄN PHÍ";
                break;
            case CosmeticState.Buy:
                key = "btn_wide_orange"; pressed = "btn_wide_orange_pressed"; label = s.price.ToString("N0"); priceBtn = true;
                break;
            default:
                key = "btn_wide_disabled"; pressed = null;
                label = string.IsNullOrEmpty(s.reqLabel) ? "KHÓA" : "KHÓA: " + s.reqLabel;
                break;
        }

        Image btn = DI(card.transform, "Btn", key, 14f, h - 58f, w - 28f, 48f, true, true);
        UIKit.MakeButton(btn, pressed, () => OnAct(skin));
        if (priceBtn)
        {
            UIKit.Img(btn.transform, "Ic", s.gems ? "icon_gem" : "icon_coin", MID, MID, new Vector2(-40f, 2f), new Vector2(30f, 30f));
            UIKit.Text(btn.transform, "Lbl", label, 22f, Color.white, MID, MID, new Vector2(14f, 2f), new Vector2(110f, 40f));
        }
        else
        {
            UIKit.Text(btn.transform, "Lbl", label, 16f, Color.white, MID, MID, new Vector2(0f, 2f), new Vector2(w - 36f, 40f));
        }
    }

    private void OnAct(HeroSkin s)
    {
        string msg;
        if (s.isDefault)
        {
            SkinStore.EquipHeroSkin(s.heroId, null);
            msg = "Đang mặc trang phục gốc.";
        }
        else
        {
            msg = CosmeticShop.Act(s);
        }
        SetStatus(msg);
        Rebuild();
    }
}
