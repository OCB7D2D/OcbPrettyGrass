using HarmonyLib;
using UnityEngine;

// Video option to control how dense the grass is rendered
public static class GrassDetail
{
    const string Preference = "OcbGrassDetail";
    const string Option = "OptionOcbGrassDetail";

    public const int Off = 0;
    public const int Low = 1;
    public const int Medium = 2;
    public const int High = 3;
    public const int Ultra = 4;
    public const int UltraPlus = 5;

    // Cached, as chunk meshes are built on other threads
    public static volatile int Level = Low;

    public static void Load() => Level = Mathf.Clamp(
        PlayerPrefs.GetInt(Preference, Low), Off, UltraPlus);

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
        if (level == Level) return;
        PlayerPrefs.SetInt(Preference, level);
        Level = level;
        RebuildChunks();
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
            var entry = __instance.GetChildById(Option) as XUiC_OptionEntryCustom;
            var combo = entry?.GetChildByType<XUiC_ComboBoxList<string>>();
            if (combo == null)
            {
                Log.Warning("[OcbPrettyGrass] Video option '{0}' not found", Option);
                return;
            }
            entry.GetSettingValue = () => combo.SelectedIndex = Level;
            entry.DiscardChanges = entry.GetSettingValue;
            entry.ApplyChanges = _ => Apply(combo.SelectedIndex);
            entry.IsChangedDelegate = () => combo.SelectedIndex != Level;
        }
    }
}
