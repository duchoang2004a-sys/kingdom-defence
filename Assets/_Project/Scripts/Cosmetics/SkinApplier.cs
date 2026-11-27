using UnityEngine;

/// <summary>
/// PATCH_03 - Áp trang phục + hiệu ứng đã trang bị lên TƯỚNG trong trận:
/// nhuộm sprite lúc chạy (kể cả mọi khung animation), ngọn lửa 3 lớp màu luôn nhấp nhô quanh tướng,
/// hiệu ứng mua riêng (hào quang, dấu chân, mưa sao) và bùng hạt khi tung chiêu.
/// </summary>
public class HeroSkinApplier : MonoBehaviour
{
    private Hero hero;
    private SpriteRenderer sr;
    private string heroId;
    private SkinTheme theme;
    private CosmeticFx fx;
    private FlameEmitter skinFlame;
    private FlameEmitter fxAura;
    private int appliedVersion = -1;
    private Vector3 lastPos;
    private float stepTimer;

    public static void Apply(Hero target, string id)
    {
        if (target == null) return;
        HeroSkinApplier a = target.GetComponent<HeroSkinApplier>();
        if (a == null) a = target.gameObject.AddComponent<HeroSkinApplier>();
        a.Setup(target, id);
    }

    private void Setup(Hero h, string id)
    {
        hero = h;
        heroId = id;
        sr = h.spriteRenderer != null ? h.spriteRenderer : h.GetComponentInChildren<SpriteRenderer>();
        lastPos = transform.position;
        Rebuild();
    }

    private void SetEmitter(ref FlameEmitter e, bool on, Palette3 pal, FxStyle st, int count, float w, float h, float size)
    {
        if (e != null) { Destroy(e.gameObject); e = null; }
        if (!on || sr == null) return;
        e = FlameEmitter.Create(transform, sr, pal, st, count, w, h, size);
    }

    private void Rebuild()
    {
        appliedVersion = SkinStore.Version;
        HeroSkin skin = SkinStore.EquippedHeroSkin(heroId);
        theme = skin != null ? SkinCatalog.GetTheme(skin.themeId) : null;
        fx = SkinStore.EquippedFx("hero");

        // Bỏ skin -> trả sprite gốc
        if (theme == null && sr != null && SpriteRecolor.IsRecolored(sr.sprite)) sr.sprite = SpriteRecolor.Original(sr.sprite);

        // Ngọn lửa 3 lớp quanh tướng khi mặc skin
        SetEmitter(ref skinFlame, theme != null, theme != null ? theme.pal : Palette3.Fire, FxStyle.Flame, 10, 0.9f, 1.3f, 0.34f);

        // Hiệu ứng aura mua riêng (Hào Quang Thánh, Khói Độc)
        bool auraFx = fx != null && fx.mode == "aura";
        SetEmitter(ref fxAura, auraFx, auraFx ? SkinCatalog.PaletteOf(fx.themeId) : Palette3.Fire, auraFx ? fx.style : FxStyle.Aura, 9, 1.1f, 1.4f, 0.32f);
    }

    private void LateUpdate()
    {
        if (hero == null) return;
        if (appliedVersion != SkinStore.Version) Rebuild();
        if (sr == null) return;

        // Animator đặt lại sprite gốc mỗi khung -> nhuộm lại (có cache nên chỉ tốn lần đầu mỗi khung)
        if (theme != null)
        {
            Sprite cur = sr.sprite;
            if (cur != null && !SpriteRecolor.IsRecolored(cur)) sr.sprite = SpriteRecolor.Get(cur, theme);
        }

        bool alive = hero.IsAlive;
        if (skinFlame != null && skinFlame.gameObject.activeSelf != alive) skinFlame.gameObject.SetActive(alive);
        if (fxAura != null && fxAura.gameObject.activeSelf != alive) fxAura.gameObject.SetActive(alive);

        if (fx != null && fx.mode == "steps" && alive)
        {
            float moved = (transform.position - lastPos).magnitude;
            stepTimer -= Time.deltaTime;
            if (moved > 0.01f && stepTimer <= 0f)
            {
                stepTimer = 0.18f;
                SpawnStep();
            }
        }
        lastPos = transform.position;
    }

    private void SpawnStep()
    {
        Palette3 p = SkinCatalog.PaletteOf(fx.themeId);
        Vector3 pos = new Vector3(sr.bounds.center.x, sr.bounds.min.y + 0.05f, transform.position.z);
        Color c = p.Sample(0.35f + Random.value * 0.5f);
        c.a = 0.9f;
        FxPuff.Spawn(pos, FlameSprites.For(fx.style), c, 0.32f, 0.08f, new Vector3(0f, 0.35f, 0f), 0.55f, -0.4f, sr.sortingLayerID, sr.sortingOrder - 1, 0f);
    }

    /// <summary>Gọi từ Hero.UseSkill1/UseSkill2: bùng hạt theo màu skin / hiệu ứng đã trang bị.</summary>
    public void PlaySkill(int slot, Vector2 targetPos)
    {
        if (sr == null) return;
        bool useFx = fx != null && (fx.mode == "skill" || fx.mode == "aura");
        if (theme == null && !useFx) return;

        Palette3 p = useFx ? SkinCatalog.PaletteOf(fx.themeId) : theme.pal;
        FxStyle st = useFx ? fx.style : FxStyle.Flame;
        int layer = sr.sortingLayerID;
        int order = sr.sortingOrder + 2;
        FlameFx.Burst(sr.bounds.center, p, st, 14, 0.9f, 0.34f, layer, order);
        FlameFx.Burst(new Vector3(targetPos.x, targetPos.y, transform.position.z), p, st, 10, 0.7f, 0.3f, layer, order);
    }

    private void OnDestroy()
    {
        if (skinFlame != null) Destroy(skinFlame.gameObject);
        if (fxAura != null) Destroy(fxAura.gameObject);
    }
}

/// <summary>PATCH_03 - Điểm móc gọn cho Hero.cs.</summary>
public static class HeroSkinFx
{
    public static void OnSkill(Hero hero, int slot, Vector2 targetPos)
    {
        if (hero == null) return;
        HeroSkinApplier a = hero.GetComponent<HeroSkinApplier>();
        if (a != null) a.PlaySkill(slot, targetPos);
    }
}

/// <summary>
/// PATCH_03 - Áp trang phục tháp (nhuộm sprite lúc chạy), vệt đạn và pháo hoa nâng cấp lên THÁP.
/// Chỉ đổi hình ảnh, không đụng tới sức mạnh.
/// </summary>
public class TowerSkinApplier : MonoBehaviour
{
    private Turret turret;
    private SpriteRenderer sr;
    private string towerType;
    private SkinTheme theme;
    private CosmeticFx fx;
    private int appliedVersion = -1;
    private int lastLevel = -1;

    public static void Apply(Turret t, SpriteRenderer renderer, string type, int level)
    {
        if (t == null || renderer == null) return;
        TowerSkinApplier a = t.GetComponent<TowerSkinApplier>();
        if (a == null) a = t.gameObject.AddComponent<TowerSkinApplier>();
        a.Setup(t, renderer, type, level);
    }

    private void Setup(Turret t, SpriteRenderer renderer, string type, int level)
    {
        turret = t;
        sr = renderer;
        towerType = type;
        bool upgraded = lastLevel >= 0 && level > lastLevel;
        lastLevel = level;
        Rebuild();
        if (upgraded) PlayUpgrade();
    }

    private void Rebuild()
    {
        appliedVersion = SkinStore.Version;
        TowerSkin skin = SkinStore.EquippedTowerSkin(towerType);
        theme = skin != null ? SkinCatalog.GetTheme(skin.themeId) : null;
        fx = SkinStore.EquippedFx("tower");
        if (theme == null && sr != null && SpriteRecolor.IsRecolored(sr.sprite)) sr.sprite = SpriteRecolor.Original(sr.sprite);
    }

    private void LateUpdate()
    {
        if (turret == null || sr == null) return;
        if (appliedVersion != SkinStore.Version) Rebuild();
        if (theme == null) return;
        Sprite cur = sr.sprite;
        if (cur != null && !SpriteRecolor.IsRecolored(cur)) sr.sprite = SpriteRecolor.Get(cur, theme);
    }

    private void PlayUpgrade()
    {
        if (fx == null || fx.mode != "upgrade" || sr == null) return;
        FlameFx.Burst(sr.bounds.center, SkinCatalog.PaletteOf(fx.themeId), fx.style, 22, 1.1f, 0.38f, sr.sortingLayerID, sr.sortingOrder + 3);
    }

    /// <summary>Gọi từ Turret.Shoot sau khi đạn được tạo.</summary>
    public static void OnShoot(Turret t, GameObject bullet)
    {
        if (t == null || bullet == null) return;
        TowerSkinApplier a = t.GetComponent<TowerSkinApplier>();
        if (a != null) a.AttachTrail(bullet);
    }

    private void AttachTrail(GameObject bullet)
    {
        if (fx == null || fx.mode != "trail") return;
        SpriteRenderer bsr = bullet.GetComponentInChildren<SpriteRenderer>();
        int layer = bsr != null ? bsr.sortingLayerID : 0;
        int order = bsr != null ? bsr.sortingOrder - 1 : 0;
        FlameFx.AddTrail(bullet, SkinCatalog.PaletteOf(fx.themeId), 0.22f, 0.4f, layer, order);
    }
}
