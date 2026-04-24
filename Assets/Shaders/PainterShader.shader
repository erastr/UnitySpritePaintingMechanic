Shader "Custom/Painter"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _Mouse ("Mouse UV", Vector) = (0,0,0,0)
        _Color ("Brush Color", Color) = (1,0,0,1)
        _BrushSize ("Brush Size", Float) = 0.05
        _Hardness ("Hardness", Float) = 0.8
        _Bounds ("Part Bounds (x,y,z,w)", Vector) = (0,0,1,1)
        
        // YENÝ: Yasaklý Renk ve Tolerans
        _ForbiddenColor ("Forbidden Color", Color) = (0,0,0,1)
        _Tolerance ("Color Tolerance", Range(0, 1)) = 0.1
    }

    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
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
            float4 _Mouse;
            float4 _Color;
            float _BrushSize;
            float _Hardness;
            float4 _Bounds;
            float4 _ForbiddenColor;
            float _Tolerance;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                fixed4 col = tex2D(_MainTex, i.uv);

                // 1. SINIR KONTROLÜ
                if (i.uv.x < _Bounds.x || i.uv.x > _Bounds.z || 
                    i.uv.y < _Bounds.y || i.uv.y > _Bounds.w) 
                {
                    return col;
                }

                // 2. RENK KORUMA KONTROLÜ (YENÝ)
                // Mevcut piksel ile yasaklý renk arasýndaki farký hesapla
                float colorDiff = distance(col.rgb, _ForbiddenColor.rgb);
                if (colorDiff < _Tolerance)
                {
                    return col; // Eðer renk yasaklýysa fýrçayý görmezden gel
                }

                // 3. FIRÇA HESABI
                float dist = distance(i.uv, _Mouse.xy);
                if (dist > _BrushSize) return col;

                float edge = smoothstep(_BrushSize, _BrushSize * _Hardness, dist);
                
                // Boyama iþlemi
                fixed4 finalCol = lerp(col, _Color, edge);
                finalCol.a = col.a;
                
                return finalCol;
            }
            ENDCG
        }
    }
}