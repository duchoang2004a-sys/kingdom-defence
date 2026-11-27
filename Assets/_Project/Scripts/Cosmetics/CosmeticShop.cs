using UnityEngine;

public enum CosmeticState { Equipped, Owned, Free, Buy, Locked, Soon, Maxed }

/// <summary>
/// PATCH_03 - Logic mua / nhận / trang bị dùng chung cho cửa hàng và popup Trang phục.
/// Mỗi hàm Act trả về câu thông báo ngắn để hiện lên giao diện.
/// </summary>
public static class CosmeticShop
{
    public static bool Spend(int price, bool gems)
    {
        if (price <= 0) return true;
        if (gems)
        {
            if (ShopWallet.Gems < price) return false;
            ShopWallet.Gems -= price;
            return true;
        }
        if (ShopWallet.Gold < price) return false;
        ShopWallet.Gold -= price;
        return true;
    }

    public static string NotEnough(bool gems) { return gems ? "Không đủ gem!" : "Không đủ vàng!"; }

    // ------------------------------------------------------------------ Trang phục tướng
    public static CosmeticState StateOf(HeroSkin s)
    {
        if (SkinStore.IsHeroSkinOwned(s))
        {
            HeroSkin eq = SkinStore.EquippedHeroSkin(s.heroId);
            bool on = s.isDefault ? eq == null : (eq != null && eq.id == s.id);
            return on ? CosmeticState.Equipped : CosmeticState.Owned;
        }
        if (s.reqMap > 0 && !SkinCatalog.MapCleared(s.reqMap)) return CosmeticState.Locked;
        return s.price <= 0 ? CosmeticState.Free : CosmeticState.Buy;
    }

    public static string Act(HeroSkin s)
    {
        switch (StateOf(s))
        {
            case CosmeticState.Equipped:
                if (!s.isDefault) { SkinStore.EquipHeroSkin(s.heroId, null); return "Đã gỡ trang phục."; }
                return "Đang mặc trang phục gốc.";
            case CosmeticState.Owned:
                SkinStore.EquipHeroSkin(s.heroId, s);
                return "Đã trang bị " + s.name + "!";
            case CosmeticState.Free:
                SkinStore.OwnHeroSkin(s);
                SkinStore.EquipHeroSkin(s.heroId, s);
                return "Đã nhận " + s.name + "!";
            case CosmeticState.Buy:
                if (!Spend(s.price, s.gems)) return NotEnough(s.gems);
                SkinStore.OwnHeroSkin(s);
                SkinStore.EquipHeroSkin(s.heroId, s);
                return "Đã mua " + s.name + "!";
            default:
                return s.reqLabel + " để mở khóa.";
        }
    }

    // ------------------------------------------------------------------ Trang phục tháp
    public static CosmeticState StateOf(TowerSkin s)
    {
        if (SkinStore.IsTowerSkinOwned(s))
        {
            TowerSkin eq = SkinStore.EquippedTowerSkin(s.towerType);
            return (eq != null && eq.id == s.id) ? CosmeticState.Equipped : CosmeticState.Owned;
        }
        if (s.reqMap > 0 && !SkinCatalog.MapCleared(s.reqMap)) return CosmeticState.Locked;
        return s.price <= 0 ? CosmeticState.Free : CosmeticState.Buy;
    }

    public static string Act(TowerSkin s)
    {
        switch (StateOf(s))
        {
            case CosmeticState.Equipped:
                SkinStore.EquipTowerSkin(s.towerType, null);
                return "Đã gỡ trang phục tháp.";
            case CosmeticState.Owned:
                SkinStore.EquipTowerSkin(s.towerType, s);
                return "Đã trang bị " + s.name + "!";
            case CosmeticState.Free:
                SkinStore.OwnTowerSkin(s);
                SkinStore.EquipTowerSkin(s.towerType, s);
                return "Đã nhận " + s.name + "!";
            case CosmeticState.Buy:
                if (!Spend(s.price, s.gems)) return NotEnough(s.gems);
                SkinStore.OwnTowerSkin(s);
                SkinStore.EquipTowerSkin(s.towerType, s);
                return "Đã mua " + s.name + "!";
            default:
                return s.reqLabel + " để mở khóa.";
        }
    }

    // ------------------------------------------------------------------ Hiệu ứng
    public static CosmeticState StateOf(CosmeticFx f)
    {
        if (SkinStore.IsFxOwned(f))
        {
            CosmeticFx eq = SkinStore.EquippedFx(f.target);
            return (eq != null && eq.id == f.id) ? CosmeticState.Equipped : CosmeticState.Owned;
        }
        if (f.reqMap > 0 && !SkinCatalog.MapCleared(f.reqMap)) return CosmeticState.Locked;
        return f.price <= 0 ? CosmeticState.Free : CosmeticState.Buy;
    }

    public static string Act(CosmeticFx f)
    {
        switch (StateOf(f))
        {
            case CosmeticState.Equipped:
                SkinStore.EquipFx(f.target, null);
                return "Đã tắt hiệu ứng.";
            case CosmeticState.Owned:
                SkinStore.EquipFx(f.target, f);
                return "Đã bật " + f.name + "!";
            case CosmeticState.Free:
                SkinStore.OwnFx(f);
                SkinStore.EquipFx(f.target, f);
                return "Đã nhận " + f.name + "!";
            case CosmeticState.Buy:
                if (!Spend(f.price, f.gems)) return NotEnough(f.gems);
                SkinStore.OwnFx(f);
                SkinStore.EquipFx(f.target, f);
                return "Đã mua " + f.name + "!";
            default:
                return f.reqLabel + " để mở khóa.";
        }
    }
}
