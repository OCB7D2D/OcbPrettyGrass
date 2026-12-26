using HarmonyLib;
using OCB;
using System.Collections.Generic;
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

    // Older versions of OcbCrookedDeco randomize the grass on their own
    public static bool HandlesGrass()
    {
        System.Version version = ModManager.GetMod("OcbCrookedDeco")?.Version;
        return version == null || version >= new System.Version(0, 8);
    }

    public void InitMod(Mod mod)
    {
        if (GameManager.IsDedicatedServer) return;
        Log.Out("[OcbPrettyGrass] OCB Harmony Patch: " + GetType().ToString());
        if (HandlesGrass()) GrassDetail.Load();
        else Log.Warning("[OcbPrettyGrass] Update OcbCrookedDeco to 0.8.0 " +
            "or later to get the Grass Detail video option");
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

        static bool Prepare() => HandlesGrass();

        static void Prefix(ref Vector3 _drawPos,
            ref BlockShapeBillboardPlant.RenderData _data)
        {
            Vector3 worldPos = GrassVariation.ToWorld(_drawPos);
            ulong seed = Seed01;
            StaticRandom.HashSeed(ref seed, Mathf.Floor(worldPos.x));
            StaticRandom.HashSeed(ref seed, Mathf.Floor(worldPos.y));
            StaticRandom.HashSeed(ref seed, Mathf.Floor(worldPos.z));
            _data.count += StaticRandom.RangeSquare(
                GrassDetail.MinExtraPlanes, GrassDetail.MaxExtraPlanes, seed);
            StaticRandom.HashSeed(ref seed, Seed02);
            _data.scale *= StaticRandom.Range(0.8f, 1.2f, seed);
            StaticRandom.HashSeed(ref seed, Seed03);
            _data.rotation += StaticRandom.Range(-22.5f, 22.5f, seed);
            StaticRandom.HashSeed(ref seed, Seed04);
            _data.height *= StaticRandom.RangeSquare(0.9f, 1.3f, seed);
            StaticRandom.HashSeed(ref seed, Seed05);
            _data.sideShift *= StaticRandom.RangeSquare(0.8f, 1.2f, seed);
            float patch = GrassVariation.PatchFactor(worldPos);
            _data.height *= patch;
            _data.scale *= (1f + patch) / 2f;
            GrassVariation.ApplyJitter(ref _drawPos, seed);
        }

        // Fill the lower middle of the plant with a small grid
        static void Postfix(VoxelMesh _mesh, Vector3 _drawPos, Vector3[] _vertices,
            Rect uvTex, byte _sunlight, byte _blocklight,
            BlockShapeBillboardPlant.RenderData _data)
        {
            int size = GrassDetail.BaseGridSize;
            if (size == 0) return;
            _data.count = size;
            _data.count2 = size;
            _data.sideShift = 0.24f;
            _data.height *= 0.6f;
            GrassDetail.IsDrawingBaseGrid = true;
            BlockShapeBillboardPlant.RenderGridMesh(_mesh, _drawPos,
                _vertices, uvTex, _sunlight, _blocklight, _data);
            GrassDetail.IsDrawingBaseGrid = false;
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

        static bool Prepare() => HandlesGrass();

        static void Prefix(ref Vector3 _drawPos,
            ref BlockShapeBillboardPlant.RenderData _data)
        {
            Vector3 worldPos = GrassVariation.ToWorld(_drawPos);
            ulong seed = Seed01;
            StaticRandom.HashSeed(ref seed, Mathf.Floor(worldPos.z));
            StaticRandom.HashSeed(ref seed, Mathf.Floor(worldPos.y));
            StaticRandom.HashSeed(ref seed, Mathf.Floor(worldPos.x));
            if (!GrassDetail.IsDrawingBaseGrid)
                _data.count += StaticRandom.RangeSquare(
                    GrassDetail.MinExtraPlanes, GrassDetail.MaxExtraPlanes, seed);
            StaticRandom.HashSeed(ref seed, Seed02);
            _data.scale *= StaticRandom.Range(0.8f, 1.2f, seed);
            StaticRandom.HashSeed(ref seed, Seed03);
            _data.rotation += StaticRandom.Range(-22.5f, 22.5f, seed);
            StaticRandom.HashSeed(ref seed, Seed04);
            _data.height *= StaticRandom.RangeSquare(0.9f, 1.3f, seed);
            StaticRandom.HashSeed(ref seed, Seed05);
            // Input for `sideShift` varies from 0.18 to 0.3
            _data.sideShift *= StaticRandom.RangeSquare(.8f, 1.2f, seed);
            if (GrassDetail.IsDrawingBaseGrid) return;
            _data.height *= GrassVariation.PatchFactor(worldPos);
            GrassVariation.ApplyJitter(ref _drawPos, seed);
        }
    }

    [HarmonyPatch]
    public class BlockShape_renderFull
    {
        static bool Prepare() => HandlesGrass();

        static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(BlockShapeGrass), "renderFull");
            yield return AccessTools.Method(typeof(BlockShapeBillboardPlant), "renderFull");
        }

        static void Prefix(Vector3i _worldPos) => GrassVariation.Origin = _worldPos;
    }

    [HarmonyPatch(typeof(BlockShapeGrassShort))]
    [HarmonyPatch("renderFull")]
    public class BlockShapeGrassShort_renderFull
    {
        static bool Prefix(Vector3i _worldPos, BlockValue _blockValue, Vector3 _drawPos,
            Vector3[] _vertices, LightingAround _lightingAround, VoxelMesh[] _meshes)
        {
            GrassVariation.Origin = _worldPos;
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
