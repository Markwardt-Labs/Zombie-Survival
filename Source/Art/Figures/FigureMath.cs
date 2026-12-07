namespace Markwardt.ZombieSurvival;

/// <summary>Small math helpers shared by the figure painters.</summary>
internal static class FigureMath
{
    public static float Rad(float degrees) => degrees * MathF.PI / 180f;

    public static float Lerp(float a, float b, float t) => a + ((b - a) * t);

    public static float Smooth(float t)
    {
        float c = Math.Clamp(t, 0f, 1f);
        return c * c * (3f - (2f * c));
    }

    public static float Frac(float value) => value - MathF.Floor(value);

    /// <summary>Unit vector for an angle measured from straight down, positive toward the facing side (right).</summary>
    public static Vector2 Dir(float angleFromDown) => new(MathF.Sin(angleFromDown), MathF.Cos(angleFromDown));

    /// <summary>Deterministic hash noise between zero and one.</summary>
    public static float Hash(int seed, int a, int b = 0)
    {
        uint h = ((uint)seed * 374761393u) + ((uint)a * 668265263u) + ((uint)b * 2246822519u);
        h = (h ^ (h >> 13)) * 1274126177u;
        h ^= h >> 16;
        return (h & 0xFFFFFFu) / 16777216f;
    }
}
