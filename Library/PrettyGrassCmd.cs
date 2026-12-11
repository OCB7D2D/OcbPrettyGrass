using System.Collections.Generic;
using UnityEngine;

public class PrettyGrassCmd : ConsoleCmdAbstract
{

    private static string info = "PrettyGrass";

    public override string[] getCommands()
    {
        return new string[2] { info, "pg" };
    }

    public override string getDescription() => "Pretty Grass Render Settings";

    public override string getHelp() => "Fine tune how grass and bushes are rendered\n";

    public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
    {

        if (_params.Count == 1)
        {
            switch (_params[0])
            {
                case "new":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].
                        material.shader = OcbPrettyGrass.Shader;
                    break;
                case "old":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].
                        material.shader = Shader.Find("Game/SwayingGrass Surface");
                    break;
                case "cast+":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].bCastShadows = true;
                    foreach (MeshRenderer mesh in Object.FindObjectsOfType<MeshRenderer>())
                        if (mesh.name == "grass") mesh.shadowCastingMode =
                                UnityEngine.Rendering.ShadowCastingMode.On;
                    break;
                case "cast-":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].bCastShadows = false;
                    foreach (MeshRenderer mesh in Object.FindObjectsOfType<MeshRenderer>())
                        if (mesh.name == "grass") mesh.shadowCastingMode =
                                UnityEngine.Rendering.ShadowCastingMode.Off;
                    break;
                case "recv+":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].bReceiveShadows = true;
                    foreach (MeshRenderer mesh in Object.FindObjectsOfType<MeshRenderer>())
                        if (mesh.name == "grass") mesh.receiveShadows = true;
                    break;
                case "recv-":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].bReceiveShadows = false;
                    foreach (MeshRenderer mesh in Object.FindObjectsOfType<MeshRenderer>())
                        if (mesh.name == "grass") mesh.receiveShadows = false;
                    break;
                default:
                    Log.Warning("Unknown command " + _params[0]);
                    break;
            }
        }

        if (_params.Count == 3)
        {
            switch (_params[0])
            {
                case "shrub":
                    if (_params[1].IndexOf("color", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        var col = StringParsers.ParseColor(_params[2]);
                        foreach (var rndr in UnityEngine.Object.FindObjectsOfType<Renderer>())
                            foreach (var mat in rndr.sharedMaterials)
                                if (mat != null && mat.name.Contains("Shrub")
                                    && mat.name.Contains("Billboard"))
                                    mat.SetColor("_TintColor", col);
                    }
                    else if (StringParsers.TryParseFloat(_params[2], out float shrubValue))
                    {
                        foreach (var rndr in UnityEngine.Object.FindObjectsOfType<Renderer>())
                            foreach (var mat in rndr.sharedMaterials)
                                if (mat != null && mat.name.Contains("Shrub")
                                    && mat.name.Contains("Billboard"))
                                    mat.SetFloat(_params[1], shrubValue);
                    }
                    else
                    {
                        Log.Warning("Invalid float value: " + _params[2]);
                    }
                    break;
                case "set_float_uniform":
                    if (StringParsers.TryParseFloat(_params[2], out float uniformValue))
                        MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                            .SetFloat(_params[1], uniformValue);
                    else
                        Log.Warning("Invalid float value: " + _params[2]);
                    break;
                case "set_color_uniform":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetColor(_params[1], StringParsers.ParseColor32(_params[2]));
                    break;
            }
        }

        if (_params.Count == 2)
        {
            switch (_params[0])
            {

                case "Al":
                case "AlbedoFactor":
                    OcbPrettyGrass.AlbedoFactor = StringParsers.ParseFloat(_params[1]);
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_AlbedoFactor", OcbPrettyGrass.AlbedoFactor);
                    break;
                case "Sp":
                case "SpecularFactor":
                    OcbPrettyGrass.SpecularFactor = StringParsers.ParseFloat(_params[1]);
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_SpecularFactor", OcbPrettyGrass.SpecularFactor);
                    break;
                case "Sm":
                case "SmoothnessFactor":
                    OcbPrettyGrass.SmoothnessFactor = StringParsers.ParseFloat(_params[1]);
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_SmoothnessFactor", OcbPrettyGrass.SmoothnessFactor);
                    break;
                case "Oc":
                case "OcclusionFactor":
                    OcbPrettyGrass.OcclusionFactor = StringParsers.ParseFloat(_params[1]);
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_OcclusionFactor", OcbPrettyGrass.OcclusionFactor);
                    break;
                case "Tr":
                case "TranslucencyFactor":
                    OcbPrettyGrass.TranslucencyFactor = StringParsers.ParseFloat(_params[1]);
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_TranslucencyFactor", OcbPrettyGrass.TranslucencyFactor);
                    break;

                    
                case "get_float_uniform":
                    Log.Out("Uniform " + _params[1] + " => " + MeshDescription.meshes
                        [MeshDescription.MESH_GRASS].material.GetFloat(_params[1]));
                    break;
                case "get_color_uniform":
                    Log.Out("Uniform " + _params[1] + " => " + MeshDescription.meshes
                        [MeshDescription.MESH_GRASS].material.GetColor(_params[1]));
                    break;

                case "distance":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_FadeDistance", StringParsers.ParseFloat(_params[1]));
                    break;
                case "translucency":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_Translucency", StringParsers.ParseFloat(_params[1]));
                    break;

                case "distortion":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_TransNormalDistortion", StringParsers.ParseFloat(_params[1]));
                    break;
                case "scattering":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_TransScattering", StringParsers.ParseFloat(_params[1]));
                    break;
                case "direct":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_TransDirect", StringParsers.ParseFloat(_params[1]));
                    break;
                case "ambient":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_TransAmbient", StringParsers.ParseFloat(_params[1]));
                    break;
                case "shadow":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_TransShadow", StringParsers.ParseFloat(_params[1]));
                    break;
                case "intensity":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_Translucency_Intensity", StringParsers.ParseFloat(_params[1]));
                    break;
                case "color":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetColor("_Translucency_Color", StringParsers.ParseColor32(_params[1]));
                    break;
                case "specular":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetColor("_Specular_Color", StringParsers.ParseColor32(_params[1]));
                    break;

                case "smoothness":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_Smoothness", StringParsers.ParseFloat(_params[1]));
                    break;
                case "cutoff":
                    MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                        .SetFloat("_Cutoff", StringParsers.ParseFloat(_params[1]));
                    break;

                // Some hidden features for debugging the shader
                // case "f1":
                //     MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                //         .SetFloat("_F1", float.Parse(_params[1]));
                //     break;
                // case "f2":
                //     MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                //         .SetFloat("_F2", float.Parse(_params[1]));
                //     break;
                // case "f3":
                //     MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                //         .SetFloat("_F3", float.Parse(_params[1]));
                //     break;
                // case "f4":
                //     MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                //         .SetFloat("_F4", float.Parse(_params[1]));
                //     break;
                // case "f5":
                //     MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                //         .SetFloat("_F5", float.Parse(_params[1]));
                //     break;
                // case "f6":
                //     MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                //         .SetFloat("_F6", float.Parse(_params[1]));
                //     break;
                // case "f7":
                //     MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                //         .SetFloat("_F7", float.Parse(_params[1]));
                //     break;
                // case "f8":
                //     MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                //         .SetFloat("_F8", float.Parse(_params[1]));
                //     break;
                // case "f9":
                //     MeshDescription.meshes[MeshDescription.MESH_GRASS].material
                //         .SetFloat("_F9", float.Parse(_params[1]));
                //     break;

                default:
                    Log.Warning("Unknown command " + _params[0]);
                    break;

            }
        }
    }

    /*
    private void CountShrubBillboards()
    {
        int meshes = 0; int billboards = 0;
        foreach (var group in UnityEngine.Object.FindObjectsOfType<LODGroup>(false))
        {
            if (group.name.StartsWith("plantShrub"))
            {
                LOD[] lods = group.GetLODs();
                for (int l = 0; l < lods.Length; l++)
                {
                    LOD lod = lods[l];
                    for (int n = 0; n < lod.renderers.Length; n++)
                    {
                        Renderer qwe = lod.renderers[n];
                        if (!qwe.isVisible) continue;
                        if (l == 3) billboards++;
                        else meshes++;
                    }
                }
            }

        }
        Log.Out("Has {0} meshes, {1} billboards", meshes, billboards);
    }
    */
}
