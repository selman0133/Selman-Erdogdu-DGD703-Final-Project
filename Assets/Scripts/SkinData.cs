using UnityEngine;

public enum SkinKind { Wand, Shape }

public enum ShapeStyle { Classic, Heart, Star, Diamond }

// Mağazada satılan bir skin'in bilgisi.
public class SkinDef
{
    public string Name;
    public int Price;
    public Color Tint = Color.white;          // değnek skini için renk
    public ShapeStyle Style = ShapeStyle.Classic; // şekil skini için biçim

    public SkinDef(string name, int price, Color tint)
    {
        Name = name;
        Price = price;
        Tint = tint;
    }

    public SkinDef(string name, int price, ShapeStyle style)
    {
        Name = name;
        Price = price;
        Style = style;
    }
}

// Skin'lerin listesi, sahiplik ve kuşanma durumu (PlayerPrefs'te saklanır).
// Şekiller RENGE göre ayrıldığı için şekil skinleri sadece BİÇİMİ değiştirir, rengi değil.
public static class SkinData
{
    // Fiyatlar level ödülüne (+20 coin) göre: en ucuz skin 1 level, en pahalısı 4 level.
    public static readonly SkinDef[] Wands =
    {
        new SkinDef("Classic", 0, Color.white),
        new SkinDef("Candy", 20, new Color(1f, 0.55f, 0.75f)),
        new SkinDef("Ocean", 40, new Color(0.45f, 0.85f, 1f)),
        new SkinDef("Mint", 60, new Color(0.55f, 1f, 0.7f)),
        new SkinDef("Golden", 80, new Color(1f, 0.85f, 0.35f))
    };

    public static readonly SkinDef[] Shapes =
    {
        new SkinDef("Classic", 0, ShapeStyle.Classic),
        new SkinDef("Hearts", 30, ShapeStyle.Heart),
        new SkinDef("Stars", 50, ShapeStyle.Star),
        new SkinDef("Gems", 70, ShapeStyle.Diamond)
    };

    public static event System.Action Changed;

    public static SkinDef[] List(SkinKind kind)
    {
        return kind == SkinKind.Wand ? Wands : Shapes;
    }

    private static string OwnedKey(SkinKind kind, int index)
    {
        return "Skin_" + kind + "_Owned_" + index;
    }

    private static string EquippedKey(SkinKind kind)
    {
        return "Skin_" + kind + "_Equipped";
    }

    public static bool IsOwned(SkinKind kind, int index)
    {
        return index == 0 || PlayerPrefs.GetInt(OwnedKey(kind, index), 0) == 1;
    }

    public static int Equipped(SkinKind kind)
    {
        int index = PlayerPrefs.GetInt(EquippedKey(kind), 0);
        if (index < 0 || index >= List(kind).Length || !IsOwned(kind, index)) return 0;
        return index;
    }

    public static bool CanAfford(SkinKind kind, int index)
    {
        return GameData.Coins >= List(kind)[index].Price;
    }

    // Satın alır (coin yeterliyse). Başarılıysa true.
    public static bool TryBuy(SkinKind kind, int index)
    {
        if (IsOwned(kind, index)) return true;
        SkinDef def = List(kind)[index];
        if (GameData.Coins < def.Price) return false;

        GameData.Coins -= def.Price;
        PlayerPrefs.SetInt(OwnedKey(kind, index), 1);
        PlayerPrefs.Save();
        if (Changed != null) Changed();
        return true;
    }

    public static void Equip(SkinKind kind, int index)
    {
        if (!IsOwned(kind, index)) return;
        PlayerPrefs.SetInt(EquippedKey(kind), index);
        PlayerPrefs.Save();
        if (Changed != null) Changed();
    }

    // Settings > Reset Progress: coin sıfırlandığı için satın alınanlar da sıfırlanır.
    public static void ResetAll()
    {
        for (int i = 1; i < Wands.Length; i++) PlayerPrefs.DeleteKey(OwnedKey(SkinKind.Wand, i));
        for (int i = 1; i < Shapes.Length; i++) PlayerPrefs.DeleteKey(OwnedKey(SkinKind.Shape, i));
        PlayerPrefs.SetInt(EquippedKey(SkinKind.Wand), 0);
        PlayerPrefs.SetInt(EquippedKey(SkinKind.Shape), 0);
        PlayerPrefs.Save();
        if (Changed != null) Changed();
    }

    // ---------- Oyunda kullanım ----------

    public static Color EquippedWandTint
    {
        get { return Wands[Equipped(SkinKind.Wand)].Tint; }
    }

    // Kuşanılan şekil skinine göre sprite döner. Classic ise levelin kendi sprite'ı kullanılır.
    public static Sprite ShapeSprite(Sprite classicSprite)
    {
        return SpriteFor(Shapes[Equipped(SkinKind.Shape)].Style, classicSprite);
    }

    public static Sprite SpriteFor(ShapeStyle style, Sprite classicSprite)
    {
        switch (style)
        {
            case ShapeStyle.Heart: return ShapeSprites.Heart;
            case ShapeStyle.Star: return ShapeSprites.Star;
            case ShapeStyle.Diamond: return ShapeSprites.Diamond;
            default: return classicSprite;
        }
    }
}
