using UnityEngine;

/// <summary>
/// Collection of common easing functions.
/// All methods take a normalized time t ∈ [0,1] and return a value in [0,1]
/// (except overshoot variants which can exceed).
/// </summary>
public static class EasingFunctions
{
    // ──────────────────────────────────────────────
    //  Quadratic
    // ──────────────────────────────────────────────
    public static float EaseInQuad(float t)  => t * t;
    public static float EaseOutQuad(float t) => 1f - (1f - t) * (1f - t);
    public static float EaseInOutQuad(float t) =>
        t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;

    // ──────────────────────────────────────────────
    //  Cubic
    // ──────────────────────────────────────────────
    public static float EaseInCubic(float t)   => t * t * t;
    public static float EaseOutCubic(float t)  => 1f - Mathf.Pow(1f - t, 3f);
    public static float EaseInOutCubic(float t) =>
        t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;

    // ──────────────────────────────────────────────
    //  Back (overshoot)
    // ──────────────────────────────────────────────
    private const float C1 = 1.70158f;
    private const float C3 = C1 + 1f;

    public static float EaseOutBack(float t)
    {
        return 1f + C3 * Mathf.Pow(t - 1f, 3f) + C1 * Mathf.Pow(t - 1f, 2f);
    }

    public static float EaseInBack(float t)
    {
        return C3 * t * t * t - C1 * t * t;
    }

    // ──────────────────────────────────────────────
    //  Bounce
    // ──────────────────────────────────────────────
    public static float EaseOutBounce(float t)
    {
        const float n1 = 7.5625f;
        const float d1 = 2.75f;

        if      (t < 1f / d1)          return n1 * t * t;
        else if (t < 2f / d1)  { t -= 1.5f  / d1; return n1 * t * t + 0.75f; }
        else if (t < 2.5f / d1){ t -= 2.25f / d1; return n1 * t * t + 0.9375f; }
        else                   { t -= 2.625f/ d1; return n1 * t * t + 0.984375f; }
    }

    // ──────────────────────────────────────────────
    //  Elastic
    // ──────────────────────────────────────────────
    private const float C4 = (2f * Mathf.PI) / 3f;

    public static float EaseOutElastic(float t)
    {
        if (t <= 0f) return 0f;
        if (t >= 1f) return 1f;
        return Mathf.Pow(2f, -10f * t)
               * Mathf.Sin((t * 10f - 0.75f) * C4) + 1f;
    }
}
