using System.Collections.Generic;
using UnityEngine;

// Skinli değnekler için kodla çizilen sprite: renkli gövde, koyu kenar ve parlak uç.
// Orijinal değnek görseliyle aynı boyutta ve aynı uç noktasına (tipOffset) sahiptir,
// bu yüzden Wand objesinin sprite'ı değiştirilince oyunda birebir oturur.
public static class WandSkinSprites
{
    private const float Scale = 0.5f;        // doku çözünürlüğü (rect boyutunun yarısı)
    private const float StickLength = 95f;
    private const float StickRadius = 7f;
    private const float EdgeWidth = 3f;
    private const float OrbRadius = 13f;

    private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    public static Sprite Build(Color tint, Vector2 rectSize, Vector2 tipOffset)
    {
        string key = ColorUtility.ToHtmlStringRGB(tint) + "_" + rectSize + "_" + tipOffset;
        Sprite cached;
        if (cache.TryGetValue(key, out cached) && cached != null) return cached;

        int width = Mathf.Max(8, Mathf.RoundToInt(rectSize.x * Scale));
        int height = Mathf.Max(8, Mathf.RoundToInt(rectSize.y * Scale));

        Vector2 tip = tipOffset;
        Vector2 dir = tip.normalized;
        Vector2 tail = tip - dir * StickLength;
        Vector2 orb = tip + dir * 2f;
        Vector2 normal = new Vector2(-dir.y, dir.x);

        Color edge = new Color(tint.r * 0.35f, tint.g * 0.35f, tint.b * 0.4f, 1f);
        Color light = Color.Lerp(tint, Color.white, 0.35f);
        Color dark = Color.Lerp(tint, Color.black, 0.2f);
        Color orbColor = Color.Lerp(tint, Color.white, 0.65f);

        Color32[] pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Vector2 p = new Vector2(
                    (x + 0.5f) / width * rectSize.x - rectSize.x * 0.5f,
                    (y + 0.5f) / height * rectSize.y - rectSize.y * 0.5f);

                float dStick = DistanceToSegment(p, tail, tip);
                float dOrb = Vector2.Distance(p, orb);

                float outer = Mathf.Max(Coverage(StickRadius + EdgeWidth - dStick), Coverage(OrbRadius + EdgeWidth - dOrb));
                if (outer <= 0f)
                {
                    pixels[y * width + x] = new Color32(0, 0, 0, 0);
                    continue;
                }

                float side = Mathf.Clamp01((Vector2.Dot(p - tail, normal) / StickRadius + 1f) * 0.5f);
                Color body = Color.Lerp(light, dark, side);

                Color c = edge;
                c = Color.Lerp(c, body, Coverage(StickRadius - dStick));
                c = Color.Lerp(c, orbColor, Coverage(OrbRadius - dOrb));

                pixels[y * width + x] = new Color32(
                    (byte)(c.r * 255f), (byte)(c.g * 255f), (byte)(c.b * 255f), (byte)(outer * 255f));
            }
        }

        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.SetPixels32(pixels);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        texture.Apply();

        // Pivot orta noktada; ppu rect'in dünya boyutuyla uyumlu olsun diye 100 / Scale.
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f * Scale);
        cache[key] = sprite;
        return sprite;
    }

    // Kenar yumuşatma: mesafeye göre 0..1 kaplama.
    private static float Coverage(float inside)
    {
        return Mathf.Clamp01(inside * Scale + 0.5f);
    }

    private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }
}
