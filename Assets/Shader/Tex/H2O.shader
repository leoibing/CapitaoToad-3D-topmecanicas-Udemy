Shader "Custom/H2O"{
 Properties
    {
		_ReflTex("Reflection texture", CUBE) = "white" {}
		_Waves("Waves", 2D) = "bump" {}
		_WavesDetail("Waves detail", 2D) = "bump" {}
		[HideInInspector]
		_WavesOffset("", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
			#include "UnityLightingCommon.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
				float3 normal : NORMAL;
				fixed4 diff : COLOR0;
                float2 uv : TEXCOORD0;
				float4 tangent : TANGENT;
            };

            struct v2f
            {
				float3 worldPos : TEXCOORD0;
                float2 uv : TEXCOORD1;
				float2 uv2 : TEXCOORD2;

				half3 tspace0 : TEXCOORD3;
				half3 tspace1 : TEXCOORD4;
				half3 tspace2 : TEXCOORD5;

				fixed4 diff : COLOR0;
                float4 vertex : SV_POSITION;
            };

			samplerCUBE _ReflTex;
			sampler2D _Waves;
			sampler2D _WavesDetail;
			float4 _WavesOffset;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = half2(v.uv.x - _WavesOffset.x * 0.05, v.uv.y - _WavesOffset.y * 0.05);
				o.uv2 = half2(v.uv.x + _WavesOffset.z * 0.05, v.uv.y - _WavesOffset.w * 0.05);

				//o.pos = UnityObjectToClipPos(vertex);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				half3 wNormal = UnityObjectToWorldNormal(v.normal);
				half3 wTangent = UnityObjectToWorldDir(v.tangent.xyz);

				// compute bitangent from cross product of normal and tangent
				half tangentSign = v.tangent.w * unity_WorldTransformParams.w;
				half3 wBitangent = cross(wNormal, wTangent) * tangentSign;

				// output the tangent space matrix
				o.tspace0 = half3(wTangent.x, wBitangent.x, wNormal.x);
				o.tspace1 = half3(wTangent.y, wBitangent.y, wNormal.y);
				o.tspace2 = half3(wTangent.z, wBitangent.z, wNormal.z);

				half nl = dot(wNormal, _WorldSpaceLightPos0.xyz);
				o.diff = nl * _LightColor0;

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
				half3 tnormal = UnpackNormal((tex2D(_Waves, i.uv) + tex2D(_WavesDetail, i.uv2)) /2);

				half3 worldNormal;
				worldNormal.x = dot(i.tspace0, tnormal);
				worldNormal.y = dot(i.tspace1, tnormal);
				worldNormal.z = dot(i.tspace2, tnormal);

				half3 worldViewDir = normalize(UnityWorldSpaceViewDir(i.worldPos));
				half3 worldRefl = reflect(-worldViewDir, worldNormal);

				return 1.5*texCUBE(_ReflTex, worldRefl) * (i.diff + UNITY_LIGHTMODEL_AMBIENT);
            }
            ENDCG
        }
    }
}
