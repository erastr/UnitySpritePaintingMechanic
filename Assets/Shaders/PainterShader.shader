Shader "Custom/Painter"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        _OriginalTex ("Original (Mask) Texture", 2D) = "white" {} 
        _Mouse ("Mouse UV", Vector) = (0,0,0,0)
        _Color ("Brush Color", Color) = (1,0,0,1)
        _BrushSize ("Brush Size", Float) = 0.05
        _Hardness ("Hardness", Float) = 0.8
        _Bounds ("Part Bounds (x,y,z,w)", Vector) = (0,0,1,1)
        _ForbiddenColor ("Forbidden Color", Color) = (0,0,0,1)
        _Tolerance ("Color Tolerance", Range(0, 1)) = 0.1
    }

    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Blend Off 

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _OriginalTex;
            float4 _Mouse;
            float4 _Color;
            float _BrushSize;
            float _Hardness;
            float4 _Bounds;
            float4 _ForbiddenColor;
            float _Tolerance;

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                fixed4 col = tex2D(_MainTex, i.uv);
                fixed4 mask = tex2D(_OriginalTex, i.uv); 

                if (i.uv.x < _Bounds.x || i.uv.x > _Bounds.z || 
                    i.uv.y < _Bounds.y || i.uv.y > _Bounds.w) return col;

                float colorDiff = distance(col.rgb, _ForbiddenColor.rgb);
                if (colorDiff < _Tolerance) return col;

                float dist = distance(i.uv, _Mouse.xy);
                float edge = 1.0 - smoothstep(_BrushSize * _Hardness, _BrushSize, dist);
                
                float paintAmount = edge * mask.a; 

                fixed3 finalRGB = lerp(col.rgb, _Color.rgb, paintAmount * _Color.a);
                
                return fixed4(finalRGB, mask.a);
            }
            ENDCG
        }
    }
}