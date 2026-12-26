using HarmonyLib;

// Have the game's quality presets also set the grass detail
public static class GrassPreset
{
    const string Option = "OptionOcbGrassDetail";

    // Detail for the presets from "Lowest" to "Ultra"
    static readonly int[] Levels = {
        GrassDetail.Off, GrassDetail.Low, GrassDetail.Low,
        GrassDetail.Medium, GrassDetail.High };

    [HarmonyPatch(typeof(XUiC_OptionsVideo), "Init")]
    public class XUiC_OptionsVideo_Init
    {
        static bool Prepare() => OcbPrettyGrass.HandlesGrass();

        static void Postfix(XUiC_OptionsVideo __instance)
        {
            // Changing it by hand switches the preset to "Custom"
            var entry = __instance.GetChildById(Option) as XUiC_OptionEntryCustom;
            if (entry != null) entry.ValueChanged += __instance.OnQualityBasedOptionChanged;
        }
    }

    [HarmonyPatch(typeof(XUiC_OptionsVideo), "OnQualityPresetChanged")]
    public class XUiC_OptionsVideo_OnQualityPresetChanged
    {
        static bool Prepare() => OcbPrettyGrass.HandlesGrass();

        static void Postfix(XUiC_OptionsVideo __instance)
        {
            // Other presets, like "Custom", keep the current detail
            int preset = __instance.comboQualityPreset.SelectedIndex;
            if (preset < 0 || preset >= Levels.Length) return;
            var entry = __instance.GetChildById(Option) as XUiC_OptionEntryCustom;
            var combo = entry?.GetChildByType<XUiC_ComboBoxList<string>>();
            if (combo == null) return;
            combo.SelectedIndex = Levels[preset];
            // Tell the window, without switching the preset to "Custom"
            __instance.changingFromCode = true;
            entry.invokeValueChanged();
            __instance.changingFromCode = false;
        }
    }
}
