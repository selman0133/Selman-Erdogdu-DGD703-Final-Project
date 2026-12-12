using System;
using UnityEngine;

// Üçgen, daire ve kalp sprite'larını kodla üretir, ekstra görsele gerek kalmaz.
public static class ShapeSprites
{
    private const int Size = 256;

    private static Sprite circle;
    private static Sprite triangle;
    private static Sprite heart;

    public static Sprite Circle
    {
        get
        {
            if (circle == null) circle = Build(InCircle);
            return circle;
        }
    }

    public static Sprite Triangle
    {
        get
        {
            if (triangle == null) triangle = Build(InTriangle);
            return triangle;
        }
    }

    public static Sprite Heart
    {
        get
        {
            if (heart == null) heart = Build(InHeart);
            return heart;
        }
    }

    private static bool InCircle(float x, float y)
    {
        return x * x + y * y <= 0.92f * 0.92f;
    }

    private static bool InTriangle(float x, float y)
    {
        return InTri(x, y, 0f, 0.9f, -0.95f, -0.7f, 0.95f, -0.7f);
    }

    private static bool InHeart(float nx, float ny)
    {
        float x = nx * 1.3f;
        float y = ny * 1.3f + 0.1f;
        float a = x * x + y * y - 1f;
        return a * a * a - x * x * y * y * y <= 0f;
    }

    private static bool InTri(float px, float py, float ax, float ay, float bx, float by, float cx, float cy)
    {
        float d1 = Sign(px, py, ax, ay, bx, by);
        float d2 = Sign(px, py, bx, by, cx, cy);
        float d3 = Sign(px, py, cx, cy, ax, ay);
        bool hasNeg = d1 < 0f || d2 < 0f || d3 < 0f;
        bool hasPos = d1 > 0f || d2 > 0f || d3 > 0f;
        return !(hasNeg && hasPos);
    }

    private static float Sign(float px, float py, float ax, float ay, float bx, float by)
    {
        return (px - bx) * (ay - by) - (ax - bx) * (py - by);
    }

    private static Sprite Build(Func<float, float, bool> inside)
    {
        Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        Color32[] pixels = new Color32[Size * Size];

        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                int hits = 0;
                for (int sy = 0; sy < 3; sy++)
                {
                    for (int sx = 0; sx < 3; sx++)
                    {
                        float nx = ((x + (sx + 0.5f) / 3f) / Size) * 2f - 1f;
                        float ny = ((y + (sy + 0.5f) / 3f) / Size) * 2f - 1f;
                        if (inside(nx, ny)) hits++;
                    }
                }
                pixels[y * Size + x] = new Color32(255, 255, 255, (byte)(hits * 255 / 9));
            }
        }

        texture.SetPixels32(pixels);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f);
    }
}