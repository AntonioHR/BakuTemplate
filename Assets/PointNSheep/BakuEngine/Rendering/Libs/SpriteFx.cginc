// SpriteFx.cginc - Shader include file for sprite effects like outlines, flashing and color replacement
#ifndef _INCLUDE_SPRITEFX
#define _INCLUDE_SPRITEFX

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Utils.cginc"

#define LUT_COLOR_COUNT 32
#define EFFECT_COUNT 4
#define EFFECT_INDEX_NONE 0
#define EFFECT_INDEX_REPLACE 1
#define EFFECT_INDEX_DODGE 2

TEXTURE2D(_fx_Lut);
SAMPLER(sampler_fx_Lut);

struct FXSetup
{
    float colorUvX;
    float effectAlpha;
    int   effectIndex;   // integer on purpose: never compare floats with ==
};

FXSetup SetupFromColor(float3 color)
{
    FXSetup result;
    color = linearToSRGB(color);
    result.colorUvX    = color.r + .5 / LUT_COLOR_COUNT;
    result.effectAlpha = saturate(1 - color.g);
    result.effectIndex = (int)floor(color.b * EFFECT_COUNT + 0.5);
    return result;
}

half3 CalculateColor(FXSetup setup, half3 spriteColor)
{
    half3 lutColor = SAMPLE_TEXTURE2D(_fx_Lut, sampler_fx_Lut, float2(setup.colorUvX, 0)).rgb;
    half3 colorReplace = lerp(spriteColor, lutColor, (half)setup.effectAlpha);

    // Default is the untouched sprite
    half3 result = spriteColor;
    if (setup.effectIndex == EFFECT_INDEX_REPLACE)
        result = colorReplace;
    // EFFECT_INDEX_DODGE: not implemented yet
    return result;
}
#endif
