#ifndef _INCLUDE_SPRITEUTILS
#define _INCLUDE__INCLUDE_SPRITEUTILS


float3 linearToSRGB(float3 c)
{
    c = saturate(c); 
    float3 lin = c * 12.92;
    float3 gamma = 1.055 * pow(c, 1.0 / 2.4) - 0.055;
    float3 t = step(0.0031308, c);
    return lerp(lin, gamma, t);
}

#endif