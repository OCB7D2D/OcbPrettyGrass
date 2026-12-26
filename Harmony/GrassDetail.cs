using HarmonyLib;
using UnityEngine;

// Video option to control how dense the grass is rendered
public static class GrassDetail
{
    const string Preference = "OcbGrassDetail";

    public const int Off = 0;
    public const int Low = 1;
    public const int Medium = 2;
    public const int High = 3;
    public const int Ultra = 4;
    public const int UltraPlus = 5;

    // Cached, as chunk meshes are built on other threads
    public static volatile int Level = Low;

    public static void Load()
    {
        Level = Mathf.Clamp(PlayerPrefs.GetInt(Preference, Low), Off, UltraPlus);
        GrassVariation.Load();
    }

    // Range of random planes added to a plant
    public static int MinExtraPlanes =>
        Level > Medium ? Level - Medium : 0;

    public static int MaxExtraPlanes =>
        Level >= Medium ? MinExtraPlanes + 3 : Level;

    // Size of the grid filling the base of a plant, zero for none
    public static int BaseGridSize => Level == UltraPlus ? 4 :
        Level == Ultra ? 3 : Level == High ? 2 : 0;

    // Set while drawing that grid, so it keeps its size
    [System.ThreadStatic]
    public static bool IsDrawingBaseGrid;

    static void Apply(int level)
    {
        Level = level;
        PlayerPrefs.SetInt(Preference, level);
    }

    // Have the game build the meshes of all loaded chunks again
    static void RebuildChunks()
    {
        var cluster = GameManager.Instance?.World?.ChunkCache;
        if (cluster == null) return;
        foreach (Chunk chunk in cluster.GetChunkArrayCopySync())
            chunk.NeedsRegeneration = true;
    }

    [HarmonyPatch(typeof(XUiC_OptionsVideo), "Init")]
    public class XUiC_OptionsVideo_Init
    {
        static bool Prepare() => OcbPrettyGrass.HandlesGrass();

        static void Postfix(XUiC_OptionsVideo __instance)
        {
            Bind(__instance, "OptionOcbGrassDetail", () => Level, Apply);
            Bind(__instance, "OptionOcbGrassJitter",
                () => GrassVariation.Jitter, GrassVariation.SetJitter);
            Bind(__instance, "OptionOcbGrassPatches",
                () => GrassVariation.Patches, GrassVariation.SetPatches);
            // Only changes a shader value, so chunks stay as they are
            Bind(__instance, "OptionOcbGrassColor",
                () => GrassVariation.Color, GrassVariation.SetColor, false);
        }

        static void Bind(XUiC_OptionsVideo window, string option,
            System.Func<int> get, System.Action<int> set, bool rebuild = true)
        {
            var entry = window.GetChildById(option) as XUiC_OptionEntryCustom;
            var combo = entry?.GetChildByType<XUiC_ComboBoxList<string>>();
            if (combo == null)
            {
                Log.Warning("[OcbPrettyGrass] Video option '{0}' not found", option);
                return;
            }
            entry.GetSettingValue = () => combo.SelectedIndex = get();
            entry.DiscardChanges = entry.GetSettingValue;
            entry.ApplyChanges = _ =>
            {
                if (combo.SelectedIndex == get()) return;
                set(combo.SelectedIndex);
                if (rebuild) RebuildChunks();
            };
            entry.IsChangedDelegate = () => combo.SelectedIndex != get();
        }
    }
}
