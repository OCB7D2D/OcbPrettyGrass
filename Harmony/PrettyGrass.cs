using HarmonyLib;
using OCB;
using System.IO;
using System.Reflection;
using UnityEngine;

public class OcbPrettyGrass : IModApi
{

    public static Shader Shader = null;

    public static float AlbedoFactor = 0.6f;
    public static float SpecularFactor = 1.0f;
    public static float SmoothnessFactor = 0.8f;
    public static float OcclusionFactor = 0.6f;
    public static float TranslucencyFactor = 0.4f;

    public static bool HasCrookedDeco(Mod mod)
    {
        foreach (string path in Directory.GetDirectories(mod.Path + "/.."))
        {
            if (path.ContainsCaseInsensitive("CrookedDeco") &&
                File.Exists(path + "/ModInfo.xml"))
                    return true;
        }
        return false;
    }

    public void InitMod(Mod mod)
    {
        if (GameManager.IsDedicatedServer) return;
        Log.Out("[OcbPrettyGrass] OCB Harmony Patch: " + GetType().ToString());
        Harmony harmony = new Harmony(GetType().ToString());
        harmony.PatchAll(Assembly.GetExecutingAssembly());
        var ShaderBundle = mod.Path + "/Resources/GrassShader.unity3d";
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Metal)
            ShaderBundle = Path.Combine(mod.Path, "Resources/GrassShader.metal.unity3d");
        if (!File.Exists(ShaderBundle))
        {
            Log.Error("[OcbPrettyGrass] Shader bundle not found: {0}", ShaderBundle);
            return;
        }
        AssetBundle bundle = AssetBundle.LoadFromFile(ShaderBundle);
        if (bundle == null)
        {
            Log.Error("[OcbPrettyGrass] Could not load shader bundle: {0}", ShaderBundle);
            return;
        }
        Shader = bundle.LoadAsset<Shader>("assets/grass.shader");
        if (Shader == null)
        {
            Log.Error("[OcbPrettyGrass] Could not load grass shader from bundle: {0}", ShaderBundle);
            return;
        }
        ModEvents.GameStartDone.RegisterHandler(ApplyGamePrefs);
    }

    static public void ApplyGamePrefs(ref ModEvents.SGameStartDoneData _)
    {
        if (GameStats.GetInt(EnumGameStats.GameState) == 0)
        {
            return;
        }

        MeshDescription.meshes[MeshDescription.MESH_GRASS].material.shader = Shader;
        int quality = GamePrefs.GetInt(EnumGamePrefs.OptionsGfxTerrainQuality);
        bool receiveShadows = quality > 0;
        bool castShadows = quality > 2;
        MeshDescription.meshes[MeshDescription.MESH_GRASS].bReceiveShadows = receiveShadows;
        MeshDescription.meshes[MeshDescription.MESH_GRASS].bCastShadows = castShadows;
        foreach (MeshRenderer mesh in Object.FindObjectsOfType<MeshRenderer>())
        {
            if (mesh.name != "grass") continue;
            mesh.receiveShadows = receiveShadows;
            mesh.shadowCastingMode = castShadows
                ? UnityEngine.Rendering.ShadowCastingMode.On
                : UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        MeshDescription.meshes[MeshDescription.MESH_GRASS].material
            .SetFloat("_AlbedoFactor", AlbedoFactor);
        MeshDescription.meshes[MeshDescription.MESH_GRASS].material
            .SetFloat("_SpecularFactor", SpecularFactor);
        MeshDescription.meshes[MeshDescription.MESH_GRASS].material
            .SetFloat("_SmoothnessFactor", SmoothnessFactor);
        MeshDescription.meshes[MeshDescription.MESH_GRASS].material
            .SetFloat("_OcclusionFactor", OcclusionFactor);
        MeshDescription.meshes[MeshDescription.MESH_GRASS].material
            .SetFloat("_TranslucencyFactor", TranslucencyFactor);
    }

    [HarmonyPatch(typeof(MeshDescription))]
    [HarmonyPatch("SetGrassQuality")]
    public class MeshDescription_SetGrassQuality
    {
        static void Postfix()
        {
            var data = new ModEvents.SGameStartDoneData();
            ApplyGamePrefs(ref data);
        }
    }

    // BlockShapeGrass/BlockShapeBillboardPlant
    [HarmonyPatch(typeof(BlockShapeBillboardPlant))]
    [HarmonyPatch("RenderSpinMesh")]
    public class BlockShapeBillboardPlant_RenderSpinMesh
    {

        static readonly ulong Seed01 = StaticRandom.RandomSeed();
        static readonly ulong Seed02 = StaticRandom.RandomSeed();
        static readonly ulong Seed03 = StaticRandom.RandomSeed();
        static readonly ulong Seed04 = StaticRandom.RandomSeed();
        static readonly ulong Seed05 = StaticRandom.RandomSeed();

        static bool Prepare(MethodBase original) =>
            ModManager.GetMod("OcbCrookedDeco") == null;

        static void Prefix(Vector3 _drawPos,
            ref BlockShapeBillboardPlant.RenderData _data)
        {
            ulong seed = Seed01;
            StaticRandom.HashSeed(ref seed, Mathf.Floor(_drawPos.x));
            StaticRandom.HashSeed(ref seed, Mathf.Floor(_drawPos.y));
            StaticRandom.HashSeed(ref seed, Mathf.Floor(_drawPos.z));
            _data.count += StaticRandom.RangeSquare(0,
                MeshDescription.GrassQualityPlanes, seed);
            StaticRandom.HashSeed(ref seed, Seed02);
            _data.scale *= StaticRandom.Range(0.8f, 1.2f, seed);
            StaticRandom.HashSeed(ref seed, Seed03);
            _data.rotation += StaticRandom.Range(-22.5f, 22.5f, seed);
            StaticRandom.HashSeed(ref seed, Seed04);
            _data.height *= StaticRandom.RangeSquare(0.9f, 1.3f, seed);
            StaticRandom.HashSeed(ref seed, Seed05);
            _data.sideShift *= StaticRandom.RangeSquare(0.8f, 1.2f, seed);
        }
    }

    // BlockShapeGrassShort
    [HarmonyPatch(typeof(BlockShapeBillboardPlant))]
    [HarmonyPatch("RenderGridMesh")]
    public class BlockShapeBillboardPlant_RenderGridMesh
    {

        static readonly ulong Seed01 = StaticRandom.RandomSeed();
        static readonly ulong Seed02 = StaticRandom.RandomSeed();
        static readonly ulong Seed03 = StaticRandom.RandomSeed();
        static readonly ulong Seed04 = StaticRandom.RandomSeed();
        static readonly ulong Seed05 = StaticRandom.RandomSeed();

        static bool Prepare(MethodBase original) =>
            ModManager.GetMod("OcbCrookedDeco") == null;

        static void Prefix(Vector3 _drawPos,
            ref BlockShapeBillboardPlant.RenderData _data)
        {
            ulong seed = Seed01;
            StaticRandom.HashSeed(ref seed, Mathf.Floor(_drawPos.z));
            StaticRandom.HashSeed(ref seed, Mathf.Floor(_drawPos.y));
            StaticRandom.HashSeed(ref seed, Mathf.Floor(_drawPos.x));
            _data.count += StaticRandom.RangeSquare(0,
                MeshDescription.GrassQualityPlanes, seed);
            StaticRandom.HashSeed(ref seed, Seed02);
            _data.scale *= StaticRandom.Range(0.8f, 1.2f, seed);
            StaticRandom.HashSeed(ref seed, Seed03);
            _data.rotation += StaticRandom.Range(-22.5f, 22.5f, seed);
            StaticRandom.HashSeed(ref seed, Seed04);
            _data.height *= StaticRandom.RangeSquare(0.9f, 1.3f, seed);
            StaticRandom.HashSeed(ref seed, Seed05);
            // Input for `sideShift` varies from 0.18 to 0.3
            _data.sideShift *= StaticRandom.RangeSquare(.8f, 1.2f, seed);
        }
    }

    [HarmonyPatch(typeof(BlockShapeGrassShort))]
    [HarmonyPatch("renderFull")]
    public class BlockShapeGrassShort_renderFull
    {
        static bool Prefix(BlockValue _blockValue, Vector3 _drawPos,
            Vector3[] _vertices, LightingAround _lightingAround, VoxelMesh[] _meshes)
        {
            Vector3 drawPos = _drawPos;
            drawPos.x += ((int)_drawPos.z & 1) * 0.2f - 0.1f;
            drawPos.z += ((int)_drawPos.x & 1) * 0.2f - 0.1f;

            int metadata = (int)_blockValue.meta2and1;
            BlockShapeBillboardPlant.RenderData data;
            data.offsetY = -0.09f;
            data.scale = 1f;
            data.height = 1f;
            switch (metadata >> 3 & 3)
            {
                case 0:
                    data.count = 1 + MeshDescription.GrassQualityPlanes * 2;
                    data.count2 = 2;
                    data.sideShift = 0.22f;
                    break;
                case 1:
                    data.count = 2 + MeshDescription.GrassQualityPlanes * 2;
                    data.count2 = 2;
                    data.sideShift = 0.26f;
                    break;
                case 2:
                    data.count = 1 + MeshDescription.GrassQualityPlanes;
                    data.count2 = 3;
                    data.sideShift = 0.18f;
                    break;
                default:
                    data.count = 2 + MeshDescription.GrassQualityPlanes;
                    data.count2 = 3;
                    data.sideShift = 0.3f;
                    break;
            }

            data.rotation = 10f + (_blockValue.rotation & 7) * 22.5f;
            Block block = _blockValue.Block;
            VoxelMesh mesh = _meshes[(int)block.MeshIndex];
            int side = (int)_blockValue.meta & 7;
            if (side >= 6) side = 0;
            Rect uv = block.getUVRectFromSideAndMetadata(
                (int)block.MeshIndex, (BlockFace)side, Vector3.zero, _blockValue);
            byte sunlight = _lightingAround[LightingAround.Pos.Middle].sun;
            byte blocklight = _lightingAround[LightingAround.Pos.Middle].block;
            BlockShapeBillboardPlant.RenderGridMesh(
                mesh, drawPos, _vertices, uv, sunlight, blocklight, data);
            BlockShapeBillboardPlant.AddCollider(mesh, _drawPos, 0.85f);
            return false;
        }
    }

}
