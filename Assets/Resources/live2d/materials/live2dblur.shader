// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/Live2D/Live2DBlur"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
_Color ("Tint", Color) = (1,1,1,1)
_Blur ("Blur", Range(1,3)) = 1
}
SubShader {
Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 100
Pass {
Tags { "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
BlendOp Add, Add
ColorMask RGBA
Cull Back
ZTest LEqual
ZWrite On
ZClip True
AlphaToMask Off
Offset 0, 0
Stencil {
Ref 0
ReadMask 255
WriteMask 255
}
GLSLPROGRAM
#ifdef VERTEX
#version 300 es
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _Color;
uniform 	vec4 _MainTex_ST;
in highp vec4 in_POSITION0;
in highp vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    u_xlat0 = in_COLOR0 * _Color;
    vs_COLOR0 = u_xlat0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1 = in_POSITION0;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	float _Blur;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_1;
float u_xlat2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
mediump vec4 u_xlat16_5;
vec2 u_xlat6;
float u_xlat8;
bool u_xlatb8;
vec3 u_xlat9;
float u_xlat14;
float u_xlat15;
float u_xlat18;
float u_xlat20;
bool u_xlatb20;
void main()
{
    u_xlat0.x = max(_Blur, 1.0);
    u_xlat6.xy = u_xlat0.xx / _ScreenParams.xy;
    u_xlat16_1.x = float(0.0);
    u_xlat16_1.y = float(0.0);
    u_xlat16_1.z = float(0.0);
    u_xlat16_1.w = float(0.0);
    u_xlat18 = 0.0;
    u_xlat2 = (-u_xlat0.x);
    while(true){
        u_xlatb8 = u_xlat0.x<u_xlat2;
        if(u_xlatb8){break;}
        u_xlat3.x = u_xlat6.x * u_xlat2;
        u_xlat16_4 = u_xlat16_1;
        u_xlat8 = u_xlat18;
        u_xlat14 = (-u_xlat0.x);
        while(true){
            u_xlatb20 = u_xlat0.x<u_xlat14;
            if(u_xlatb20){break;}
            u_xlat3.y = u_xlat6.y * u_xlat14;
            u_xlat20 = dot(u_xlat3.xy, u_xlat3.xy);
            u_xlat20 = u_xlat20 * -0.721347511;
            u_xlat20 = exp2(u_xlat20);
            u_xlat15 = u_xlat20 * 0.159154981;
            u_xlat8 = u_xlat20 * 0.159154981 + u_xlat8;
            u_xlat9.xz = u_xlat3.xy + vs_TEXCOORD0.xy;
            u_xlat16_5 = texture(_MainTex, u_xlat9.xz);
            u_xlat4 = u_xlat16_5 * vec4(u_xlat15) + u_xlat16_4;
            u_xlat14 = u_xlat14 + 1.0;
            u_xlat16_4 = u_xlat4;
        }
        u_xlat16_1 = u_xlat16_4;
        u_xlat18 = u_xlat8;
        u_xlat2 = u_xlat2 + 1.0;
    }
    u_xlat0 = u_xlat16_1 / vec4(u_xlat18);
    SV_Target0 = u_xlat0 * vs_COLOR0;
    return;
}
#endif
ENDGLSL
}
}
}
