using UnityEngine;

// Variation between plants, which adds no geometry
public static class GrassVariation
{
    const string JitterPreference = "OcbGrassJitter";
    const string PatchesPreference = "OcbGrassPatches";
    const string ColorPreference = "OcbGrassColor";

    // Both go from off (0) to high (3), and are cached
    // as chunk meshes are built on other threads
    public static volatile int Jitter = 2;
    public static volatile int Patches = 2;

    // Strength of the colour patches, only used by the shader
    public static int Color = 2;

    // Position of the chunk that is being built, as
    // draw positions are relative to it
    [System.ThreadStatic]
    public static Vector3i Origin;

    public static void Load()
    {
        Jitter = Mathf.Clamp(PlayerPrefs.GetInt(JitterPreference, 2), 0, 3);
        Patches = Mathf.Clamp(PlayerPrefs.GetInt(PatchesPreference, 2), 0, 3);
        Color = Mathf.Clamp(PlayerPrefs.GetInt(ColorPreference, 2), 0, 3);
        ApplyColor();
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

    public static void SetColor(int value)
    {
        Color = value;
        PlayerPrefs.SetInt(ColorPreference, value);
        ApplyColor();
    }

    static void ApplyColor() =>
        Shader.SetGlobalFloat("_OcbGrassColor", Color / 3f);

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
        float noise = Noise(worldPos.x * 0.11f, worldPos.z * 0.11f);
        // Value noise reaches its extremes a bit more often
        return 1f + (noise * 2f - 1f) * 0.8f * strength;
    }

    // Must match the noise functions in the grass shader
    static float Hash(int x, int z)
    {
        unchecked
        {
            uint h = (uint)x * 374761393u + (uint)z * 668265263u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFu) / 65535f;
        }
    }

    static float Noise(float x, float z)
    {
        int ix = Mathf.FloorToInt(x), iz = Mathf.FloorToInt(z);
        float fx = x - ix, fz = z - iz;
        fx = fx * fx * (3f - 2f * fx);
        fz = fz * fz * (3f - 2f * fz);
        return Mathf.Lerp(
            Mathf.Lerp(Hash(ix, iz), Hash(ix + 1, iz), fx),
            Mathf.Lerp(Hash(ix, iz + 1), Hash(ix + 1, iz + 1), fx),
            fz);
    }
}
