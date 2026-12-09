// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "CriMana/AndroidH264DummySupportCheck"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
}
SubShader {
Tags {  }
LOD 0
Pass {
Tags {  }
Blend One Zero, One Zero
BlendOp Add, Add
ColorMask RGBA
Cull Off
ZTest Always
ZWrite Off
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
			in vec4 _glesVertex;
			void main()
			{
				highp vec4 tmpvar;
				tmpvar.w = 1.0;
				tmpvar.xyz = _glesVertex.xyz;
				gl_Position = (unity_MatrixVP * (unity_ObjectToWorld * tmpvar)); // UnityObjectToClipPos(*)
			}
#endif
#ifdef FRAGMENT
#version 300 es
#define gl_FragData _glesFragData
layout(location = 0) out mediump vec4 _glesFragData[1];
precision highp float;
			void main()
			{
#if (defined(SHADER_API_GLES3) && defined(GL_OES_EGL_image_external_essl3)) || defined(GL_OES_EGL_image_external)
				gl_FragData[0].x = gl_FragData[0].y = gl_FragData[0].z = 1.0f;
#else
				gl_FragData[0].x = gl_FragData[0].y = gl_FragData[0].z = 0.0f;
				Dummy code for shader compilation failure.
#endif
			}
#endif
ENDGLSL
}
}
}
