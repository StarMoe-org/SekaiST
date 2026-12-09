// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "CriMana/OSXH264Yuv"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
[HideInInspector] _MovieTexture_ST ("MovieTexture_ST", Vector) = (1,1,0,0)
[HideInInspector] _TextureRGB ("TextureRGB", 2D) = "white" {}
[HideInInspector] _TextureA ("TextureA", 2D) = "white" {}
[HideInInspector] _SrcBlendMode ("SrcBlendMode", Float) = 0
[HideInInspector] _DstBlendMode ("DstBlendMode", Float) = 0
[HideInInspector] _CullMode ("CullMode", Float) = 2
[HideInInspector] _ZWriteMode ("ZWriteMode", Float) = 1
}
SubShader {
Tags { "PreviewType"="Plane" "QUEUE"="Transparent" }
LOD 0
Pass {
Tags { "PreviewType"="Plane" "QUEUE"="Transparent" }
Blend [_SrcBlendMode] [_DstBlendMode], [_SrcBlendMode] [_DstBlendMode]
BlendOp Add, Add
ColorMask RGBA
Cull [_CullMode]
ZTest [unity_GUIZTestMode]
ZWrite [_ZWriteMode]
ZClip True
AlphaToMask Off
Offset 0, 0
Stencil {
Ref 0
ReadMask 255
WriteMask 255
}
GLSLPROGRAM
#pragma multi_compile _ CRI_ALPHA_MOVIE
#pragma multi_compile _ CRI_APPLY_TARGET_ALPHA
#pragma multi_compile _ CRI_LINEAR_COLORSPACE
#pragma multi_compile _ UNITY_UI_CLIP_RECT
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
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#endif
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#endif
#endif
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#endif
#endif
uniform 	vec4 _MainTex_ST;
uniform 	vec4 _MovieTexture_ST;
in highp vec4 in_POSITION0;
in mediump vec2 in_TEXCOORD0;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
in highp vec4 in_COLOR0;
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
in highp vec4 in_COLOR0;
#endif
#endif
out mediump vec2 vs_TEXCOORD0;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
out highp vec4 vs_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD3;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD3;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD3;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD3;
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
out highp vec4 vs_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD3;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD3;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD3;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD3;
#endif
#endif
#endif
#endif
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
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
#endif
#endif
#endif
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    vs_TEXCOORD0.xy = u_xlat0.xy;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
    vs_COLOR0 = in_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD3 = u_xlat0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD3 = u_xlat0;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD3 = u_xlat0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD3 = u_xlat0;
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
    vs_COLOR0 = in_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD3 = u_xlat0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD3 = u_xlat0;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD3 = u_xlat0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD3 = u_xlat0;
#endif
#endif
#endif
#endif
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
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#endif
#endif
uniform 	mediump float _Transparency;
UNITY_LOCATION(0) uniform mediump sampler2D _TextureRGB;
#if defined(CRI_ALPHA_MOVIE)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureA;
#endif
in mediump vec2 vs_TEXCOORD0;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
in highp vec4 vs_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD3;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD3;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD3;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD3;
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
in highp vec4 vs_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD3;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD3;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD3;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD3;
#endif
#endif
#endif
#endif
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat0;
#else
float u_xlat0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat0;
#else
float u_xlat0;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat0;
#endif
#endif
#endif
mediump vec3 u_xlat16_0;
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
mediump vec3 u_xlat16_1;
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_3;
#endif
#else
mediump float u_xlat16_1;
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_3;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
mediump vec3 u_xlat16_1;
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_3;
#endif
#else
mediump float u_xlat16_1;
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_3;
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat0;
#else
float u_xlat0;
#endif
mediump vec4 u_xlat16_0;
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_1;
mediump vec3 u_xlat16_2;
mediump float u_xlat16_4;
float u_xlat9;
#else
mediump vec3 u_xlat16_1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
mediump float u_xlat16_3;
float u_xlat6;
#else
mediump float u_xlat16_0;
mediump vec4 u_xlat16_1;
float u_xlat7;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat0;
#endif
mediump vec4 u_xlat16_0;
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_1;
mediump vec3 u_xlat16_2;
mediump float u_xlat16_4;
#else
mediump vec3 u_xlat16_1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
mediump float u_xlat16_3;
#else
mediump float u_xlat16_0;
mediump vec4 u_xlat16_1;
#endif
#endif
#endif
#endif
void main()
{
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if !defined(UNITY_UI_CLIP_RECT)
    u_xlat16_0.xyz = texture(_TextureRGB, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = max(u_xlat16_0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
#else
    u_xlat16_0.xyz = texture(_TextureRGB, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = max(u_xlat16_0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat0.y * u_xlat0.x;
#endif
#endif
#endif
    u_xlat16_0.x = texture(_TextureA, vs_TEXCOORD0.xy).x;
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = u_xlat16_0.x * vs_COLOR0.w;
#else
    u_xlat0 = u_xlat16_0.x * vs_COLOR0.w;
#endif
    u_xlat16_1.x = (-_Transparency) + 1.0;
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_1.x = u_xlat0.x * u_xlat16_1.x;
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_3 = u_xlat0.y * u_xlat0.x;
    SV_Target0.w = u_xlat16_3 * u_xlat16_1.x;
    u_xlat16_0.xyz = texture(_TextureRGB, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = max(u_xlat16_0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
#else
    SV_Target0.w = u_xlat0 * u_xlat16_1.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = u_xlat16_0.x * vs_COLOR0.w;
#else
    u_xlat0 = u_xlat16_0.x * vs_COLOR0.w;
#endif
    u_xlat16_1 = (-_Transparency) + 1.0;
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_1 = u_xlat0.x * u_xlat16_1;
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_3 = u_xlat0.y * u_xlat0.x;
    SV_Target0.w = u_xlat16_3 * u_xlat16_1;
#else
    SV_Target0.w = u_xlat0 * u_xlat16_1;
#endif
    u_xlat16_0.xyz = texture(_TextureRGB, vs_TEXCOORD0.xy).xyz;
    SV_Target0.xyz = u_xlat16_0.xyz;
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_3 = (-_Transparency) + 1.0;
    u_xlat16_3 = u_xlat16_0.x * u_xlat16_3;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_3;
    u_xlat16_0.xyz = texture(_TextureRGB, vs_TEXCOORD0.xy).xyz;
    u_xlat16_1.xyz = max(u_xlat16_0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_0.x * u_xlat16_1.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_3 = (-_Transparency) + 1.0;
    u_xlat16_3 = u_xlat16_0.x * u_xlat16_3;
    SV_Target0.w = u_xlat16_1 * u_xlat16_3;
#else
    u_xlat16_1 = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_0.x * u_xlat16_1;
#endif
    u_xlat16_0.xyz = texture(_TextureRGB, vs_TEXCOORD0.xy).xyz;
    SV_Target0.xyz = u_xlat16_0.xyz;
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
#endif
    u_xlat16_0 = texture(_TextureRGB, vs_TEXCOORD0.xy);
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat9 = u_xlat16_0.w * vs_COLOR0.w;
    u_xlat16_2.xyz = max(u_xlat16_0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_2.xyz = log2(u_xlat16_2.xyz);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_2.xyz);
    u_xlat16_4 = u_xlat16_4 * u_xlat9;
    SV_Target0.w = u_xlat16_1 * u_xlat16_4;
#else
    u_xlat16_1.xyz = max(u_xlat16_0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat0 = u_xlat16_0.w * vs_COLOR0.w;
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat0 * u_xlat16_1.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat0.y * u_xlat0.x;
    u_xlat16_3 = (-_Transparency) + 1.0;
    u_xlat16_0 = texture(_TextureRGB, vs_TEXCOORD0.xy);
    u_xlat6 = u_xlat16_0.w * vs_COLOR0.w;
    SV_Target0.xyz = u_xlat16_0.xyz;
    u_xlat16_3 = u_xlat16_3 * u_xlat6;
    SV_Target0.w = u_xlat16_1 * u_xlat16_3;
#else
    u_xlat16_0 = (-_Transparency) + 1.0;
    u_xlat16_1 = texture(_TextureRGB, vs_TEXCOORD0.xy);
    u_xlat7 = u_xlat16_1.w * vs_COLOR0.w;
    SV_Target0.xyz = u_xlat16_1.xyz;
    SV_Target0.w = u_xlat16_0 * u_xlat7;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
#endif
    u_xlat16_0 = texture(_TextureRGB, vs_TEXCOORD0.xy);
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_4 = u_xlat16_4 * u_xlat16_0.w;
    u_xlat16_2.xyz = max(u_xlat16_0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_2.xyz = log2(u_xlat16_2.xyz);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_2.xyz);
    SV_Target0.w = u_xlat16_1 * u_xlat16_4;
#else
    u_xlat16_1.xyz = max(u_xlat16_0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_0.w * u_xlat16_1.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD3.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat0.y * u_xlat0.x;
    u_xlat16_3 = (-_Transparency) + 1.0;
    u_xlat16_0 = texture(_TextureRGB, vs_TEXCOORD0.xy);
    u_xlat16_3 = u_xlat16_3 * u_xlat16_0.w;
    SV_Target0.xyz = u_xlat16_0.xyz;
    SV_Target0.w = u_xlat16_1 * u_xlat16_3;
#else
    u_xlat16_0 = (-_Transparency) + 1.0;
    u_xlat16_1 = texture(_TextureRGB, vs_TEXCOORD0.xy);
    SV_Target0.w = u_xlat16_0 * u_xlat16_1.w;
    SV_Target0.xyz = u_xlat16_1.xyz;
#endif
#endif
#endif
#endif
    return;
}
#endif
ENDGLSL
}
}
}
