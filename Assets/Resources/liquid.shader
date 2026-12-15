Shader "Klei/Liquid" {
	Properties {
		_LiquidSelectStart ("liquid start", Range(0, 1)) = 0.438
		_LiquidSelectRangeNear ("liquid range near", Range(0, 1)) = 0.438
		_LiquidSelectRangeFar ("liquid range far", Range(0, 1)) = 0.438
		_LiquidSelectRangeNearOrthoSize ("liquid range near ortho size", Range(0, 200)) = 0.438
		_LiquidSelectRangeFarOrthoSize ("liquid range far ortho size", Range(0, 200)) = 0.438
		[Header(Debug)] [Toggle(DEBUG_INSPECT)] _DebugInspect ("Debug Inspect", Float) = 1
		[Header(Textures Settings)] _TextureColumnSliceCount ("Textures Column Slice Count", Float) = 8
		[Header(Visibility Settings)] _Opacity ("Opacity", Range(0, 1)) = 0.77
		_OpaqueLiquidsOpacity ("Opaque Liquids Opacity", Range(0, 1)) = 0.95
		[Header(Inspection Settings)] _ZoomedOutOpacity ("Zoomed Out Inspection Opacity", Range(0, 1)) = 0.6
		_ZoomedInOpacity ("Zoomed In Inspection Opacity", Range(0, 1)) = 0.3
		_ZoomedOutOpacityInfluenceRadius ("Zoomed Out Inspection Radius", Float) = 20
		_ZoomedInOpacityInfluenceRadius ("Zoomed In Inspection Radius", Float) = 10
		[Header(Sample Filtering)] [KeywordEnum(Bicubic Hermite, Bilinear, None)] _SampleFiltering ("SampleFiltering", Float) = 0
		[Header(Caustics)] [Toggle(ENABLE_CAUSTIC)] _EnableCaustics ("Enable Caustics", Float) = 1
		_CausticSpeed ("caustic speed", Range(0, 10)) = 1.21
		_CausticFrequency ("caustic frequency", Range(0, 2)) = 0.5
		_CausticCount ("caustic count", Range(2, 10)) = 5
		_CausticScale ("caustic scale", Range(0, 10)) = 1.4
		[Header(Surface Waves)] [Toggle(ENABLE_WAVE)] _EnableWaves ("Enable Waves", Float) = 1
		_WaveSpeed ("wave speed", Range(0, 10)) = 1
		_WaveFrequency ("wave frequency", Range(0, 10)) = 1
		_WaveCount ("wave count", Range(2, 10)) = 5
		_WaveHeight ("wave height", Range(0, 20)) = 5
		[Header(Distortion)] _DistortionStrength ("strength", Range(0, 0.8)) = 0.018
		_DistortionFrequency ("frequency", Range(0, 5)) = 1
		_DistortionSpeed ("speed", Range(0, 5)) = 1
		[Header(Temperature Effects)] _BoilingTreshold ("boiling treshold", Range(0.6, 0.998)) = 0.94
		_FreezingTreshold ("freezing treshold", Range(0.001, 0.4)) = 0.1
		[Space] _BoilOverride_DistortionStrength ("boiling distortion strength override", Range(0, 0.1)) = 0.048
		_BoilOverride_DistortionFrequency ("boiling distortion frequency override", Range(0, 5)) = 0.84
		_BoilOverride_DistortionSpeed ("boiling distortion speed override", Range(0.8, 1.1)) = 1.002
		[Space] [Toggle(FREEZING_NON_LINEAR)] _EnableFreezingSqr ("Non Linear Freeze", Float) = 1
		_FreezeOverride_SolidColorStrength ("freezing color strength", Range(0, 1)) = 0.4
		_FreezeOverride_OpacityStrength ("freezing opacity strength", Range(0, 1)) = 0.6
		_FreezeOverride_DistortionStrength ("freezing distortion strength override", Range(0, 0.1)) = 0
		_FreezeOverride_DistortionFrequency ("freezing distortion frequency override", Range(0, 5)) = 0
		_FreezeOverride_DistortionSpeed ("freezing distortion speed override", Range(0, 5)) = 0
		[Header(Molten Metals)] _MoltenMetalColor ("Molten Metal Color", Vector) = (1,1,0.3,1)
		[Header(Boiling Bubbles)] [Space] _AirBubbleMinBoilingPointRequired ("air bubble sample 1 visibility treshold", Range(0, 1)) = 0.7
		_AirBubbleLargeMinBoilingPointRequired ("air bubble sample 2 visibility treshold", Range(0, 1)) = 0.85
		[Space] _BubbleDistortionStrengthModifier ("bubble distortion strength modifier", Range(0, 10)) = 7
		[Space] _DistortionBubbles_Sample1_SizeModifier ("distortion bubble sample 1 size", Range(0, 10)) = 1
		_DistortionBubbles_Sample1_SpeedModifier ("distortion bubble sample 1 speed", Range(0, 4)) = 0.9
		[Space] _DistortionBubbles_Sample2_SizeModifier ("distortion bubble sample 2 size", Range(0, 10)) = 5
		_DistortionBubbles_Sample2_SpeedModifier ("distortion bubble sample 2 speed", Range(0, 4)) = 0.3
		[Space] _AirBubbles_Sample1_MaxOpacity ("air bubble sample 1 max opacity", Range(0, 1)) = 1
		_AirBubbles_Sample2_MaxOpacity ("air bubble sample 2 max opacity", Range(0, 1)) = 1
		[Space] _AirBubbles_Sample1_SizeModifier ("air bubble sample 1 size", Range(0, 10)) = 0.83333
		_AirBubbles_Sample1_SpeedModifier ("air bubble sample 1 speed", Range(0, 4)) = 1
		[Space] _AirBubbles_Sample2_SizeModifier ("air bubble sample 2 size", Range(0, 10)) = 1.25
		_AirBubbles_Sample2_SpeedModifier ("air bubble sample 2 speed", Range(0, 4)) = 1.1
		[Space] _BoilingBubblesTex ("boiling Bubbles Texture", 2D) = "white" {}
		_Textures ("Textures", 2DArray) = "" {}
		_SpecularMapTextures ("SpecularMap Textures", 2DArray) = "" {}
		[Header(Shine)] _NormalNoise ("Normal Noise", 2D) = "white" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
}