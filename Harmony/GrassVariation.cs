using UnityEngine;

// Variation between plants, which adds no geometry
public static class GrassVariation
{
    const string JitterPreference = "OcbGrassJitter";
    const string PatchesPreference = "OcbGrassPatches";

    // Both go from off (0) to high (3), and are cached
    // as chunk meshes are built on other threads
    public static volatile int Jitter = 2;
    public static volatile int Patches = 2;

    // Position of the chunk that is being built, as
    // draw positions are relative to it
    [System.ThreadStatic]
    public static Vector3i Origin;

    public static void Load()
    {
        Jitter = Mathf.Clamp(PlayerPrefs.GetInt(JitterPreference, 2), 0, 3);
        Patches = Mathf.Clamp(PlayerPrefs.GetInt(PatchesPreference, 2), 0, 3);
    }

    public static void SetJitter(int value)
    {
        Jitter = value;
        PlayerPrefs.SetInt(JitterPreference, value);
    }

    public static void SetPatches(int value)
    {
        Patches = value;
        PlayerPrefs.SetInt(PatchesPreference, value);
    }

    public static Vector3 ToWorld(Vector3 drawPos) =>
        new Vector3(drawPos.x + Origin.x, drawPos.y + Origin.y, drawPos.z + Origin.z);

    // Shift a plant away from the center of its block
    public static void ApplyJitter(ref Vector3 drawPos, ulong seed)
    {
        float range = 0.1f * Jitter;
        if (range == 0f) return;
        OCB.StaticRandom.HashSeed(ref seed, 1f);
        drawPos.x += OCB.StaticRandom.Range(-range, range, seed);
        OCB.StaticRandom.HashSeed(ref seed, 2f);
        drawPos.z += OCB.StaticRandom.Range(-range, range, seed);
    }

    // Size factor from a smooth noise, giving areas of taller and lower grass
    public static float PatchFactor(Vector3 worldPos)
    {
        float strength = Patches == 3 ? 0.5f : 0.17f * Patches;
        if (strength == 0f) return 1f;
        float noise = Mathf.Clamp01(Mathf.PerlinNoise(
            worldPos.x * 0.11f, worldPos.z * 0.11f));
        return 1f + (noise * 2f - 1f) * strength;
    }
}
