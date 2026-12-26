#include "UnityPBSLighting.cginc"

#if defined(USING_STEREO_MATRICES)
float4x4 _StereoNonJitteredVP[2];
float4x4 _StereoPreviousVP[2];
#else
float4x4 _NonJitteredVP;
float4x4 _PreviousVP;
#endif
float4x4 _PreviousM;
bool _HasLastPositionData;
bool _ForceNoMotion;
float _MotionVectorDepthBias;

#include "Common.cginc"

// Add instancing support for this shader. You need to check 'Enable Instancing' on materials that use the shader.
// See https://docs.unity3d.com/Manual/GPUInstancing.html for more information about instancing.
// #pragma instancing_options assumeuniformscaling
UNITY_INSTANCING_BUFFER_START(Props)
    // put more per-instance properties here
UNITY_INSTANCING_BUFFER_END(Props)

void vert(inout appdata_full v)
{
    #undef CALC_OLD_POS
    #include "Motion.cginc"
    v.vertex = float4(posNew.xyz, v.vertex.w);
}

// Value noise with an integer hash, which the mod also implements,
// so that the colour follows the patches of taller and lower grass
float OcbHash(int2 cell)
{
    uint h = (uint)cell.x * 374761393u + (uint)cell.y * 668265263u;
    h = (h ^ (h >> 13)) * 1274126177u;
    h ^= h >> 16;
    return (h & 0xFFFFu) / 65535.0;
}

float OcbNoise(float2 pos)
{
    int2 cell = (int2)floor(pos);
    float2 f = frac(pos);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(
        lerp(OcbHash(cell), OcbHash(cell + int2(1, 0)), f.x),
        lerp(OcbHash(cell + int2(0, 1)), OcbHash(cell + int2(1, 1)), f.x),
        f.y);
}

// Lower grass gets yellower and taller grass greener,
// with some larger and darker areas on top of that
float3 OcbGrassTint(float2 pos)
{
    float height = clamp((OcbNoise(pos * 0.11) * 2.0 - 1.0) * 1.6, -1.0, 1.0);
    float3 tint = height < 0.0
        ? lerp(1.0, float3(2.0, 1.4, 0.55), -height * _OcbGrassColor)
        : lerp(1.0, float3(0.6, 0.95, 0.8), height * _OcbGrassColor);
    float shade = saturate(OcbNoise(pos * 0.045 + 37.0) * 2.5 - 1.25);
    return tint * (1.0 - 0.5 * shade * _OcbGrassColor);
}

void surf(Input i, inout SurfaceOutputStandardSpecularCustom o)
{

    // float exp = exp2(log2(unity_AmbientSky.xyz) * 2.2);
    float4 albedo = tex2D(_Albedo, i.uv_texcoord * _Albedo_ST.xy + _Albedo_ST.zw);
    o.Normal = UnpackNormal(tex2D(_Normal, i.uv_texcoord * _Normal_ST.xy + _Normal_ST.zw));

    float upper = _FadeDistance * 0.6;
    float lower = _FadeDistance * -0.4 +
        distance(i.worldPos, _WorldSpaceCameraPos);
    clip(albedo.w - clamp(lower / upper, 0.0, 1.0) - _Cutoff);

    float4 gaos = tex2D(_Gloss_AO_SSS, i.uv_texcoord * _Gloss_AO_SSS_ST.xy + _Gloss_AO_SSS_ST.zw);

    // Here most of the magic happens
    o.Albedo = albedo.xyz * _AlbedoFactor;
    // The world is rendered relative to a floating origin
    if (_OcbGrassColor > 0.0)
        o.Albedo *= OcbGrassTint(i.worldPos.xz + _OriginPos.xz);
    o.Specular = gaos.r * _SpecularFactor;
    o.Occlusion = gaos.g * _OcclusionFactor;
    o.Smoothness = gaos.b * _SmoothnessFactor;
    o.Translucency = min(pow(gaos.b, _TranslucencyFactor) / 10, 1);

    o.Alpha = 1.0;
}

inline half4 LightingStandardSpecularCustom(inout SurfaceOutputStandardSpecularCustom s, half3 viewDir, UnityGI gi)
{
    #if !DIRECTIONAL
    float3 lightAtten = gi.light.color;
    #else
    float3 lightAtten = lerp(_LightColor0.rgb, gi.light.color, _TransShadow);
    #endif
    
    // Calculate translucency by inverting the light prope vector
    // Basically checking the lighting at the other side of the plane
    half3 lightDir = gi.light.dir + s.Normal * _TransNormalDistortion;
    half transVdotL = pow(saturate(dot(viewDir, -lightDir)), _TransScattering);
    half3 translucency = lightAtten * (transVdotL * _TransDirect + gi.indirect.diffuse * _TransAmbient) * s.Translucency;
    half4 c = half4(s.Albedo * translucency * _Translucency, 0);

    SurfaceOutputStandardSpecular r;
    r.Albedo = s.Albedo;
    r.Specular = s.Specular;
    r.Normal = s.Normal;
    // r.Emission = s.Emission;
    r.Smoothness = s.Smoothness;
    r.Occlusion = s.Occlusion;
    r.Alpha = s.Alpha;
    return LightingStandardSpecular(r, viewDir, gi) + c;
}

inline void LightingStandardSpecularCustom_GI(SurfaceOutputStandardSpecularCustom s, UnityGIInput data, inout UnityGI gi)
{
    UNITY_GI(gi, s, data);
}
