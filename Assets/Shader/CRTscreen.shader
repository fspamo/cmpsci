Shader "Custom/CRTScreen" {
    Properties {
        // Main texture (your terminal render)
        _MainTex ("Screen Texture", 2D) = "white" {}
        
        // Color tint for vintage look
        _Color ("Tint", Color) = (0.2, 1, 0.2, 1)
        
        // Scanline intensity
        _ScanlineIntensity ("Scanline Intensity", Range(0, 1)) = 0.1
        
        // Screen distortion
        _Distortion ("Screen Distortion", Range(0, 0.1)) = 0.02
    }
    
    SubShader {
        Tags { "RenderType"="Opaque" "Queue"="Geometry"}
        LOD 100

        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _ScanlineIntensity;
            float _Distortion;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                
                // Apply slight distortion to UVs
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.uv.x += sin(o.uv.y * 100) * _Distortion;
                
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target {
                // Sample texture
                fixed4 col = tex2D(_MainTex, i.uv);
                
                // Apply color tint
                col *= _Color;
                
                // Add scanline effect
                float scanline = sin(i.uv.y * 300) * _ScanlineIntensity;
                col.rgb -= scanline;

                return col;
            }
            ENDCG
        }
    }
}
