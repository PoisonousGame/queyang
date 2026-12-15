Shader "Klei/Stars " {
	Properties {
		[Toggle(ENABLE_STAR_TRAVELLING)] _EnableStarTravelling ("Enable Star Travel", Float) = 1
		_TravelStars ("Travel Stars", 2D) = "white" {}
		_Tex0 ("Tex0 (RGB)", 2D) = "white" {}
		_Tex1 ("Tex1 (RGB)", 2D) = "white" {}
		_Tex2 ("Tex2 (RGB)", 2D) = "white" {}
		_TexDay0 ("TexDay0 (RGB)", 2D) = "white" {}
		_TexDay1 ("TeDayx1 (RGB)", 2D) = "white" {}
		_TexDay2 ("TexDay2 (RGB)", 2D) = "white" {}
		_Parallax0 ("Parallax 0", Float) = 1.025
		_Parallax1 ("Parallax 1", Float) = 1.1
		_StarTravelAcceleration ("Star Travel acceleration", Float) = 1
		_StarTravelMaxSpeed ("Star travel Max Speed", Float) = 1
		_Tint0 ("Tint0", Vector) = (1,1,1,1)
		_Tint1 ("Tint1", Vector) = (1,1,1,1)
		_Tint2 ("Tint1", Vector) = (1,1,1,1)
		_TimeOfDayOverride ("Time Of Day Override", Range(-1, 1)) = -1
		_TimeOfDayMultiplier ("Time Of Day Multiplier", Float) = 1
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