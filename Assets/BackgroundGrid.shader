Shader "Custom/ZoomGrid"
{
    Properties
    {
        _BgColor ("Background", Color) = (0.1,0.1,0.12,1)
        _LineColor ("Line Color", Color) = (1,1,1,1)
        _BaseCell ("Base Cell Size (world units)", Float) = 1
        _Subdivisions ("Subdivisions per level", Float) = 10
        _LineWidth ("Line Width (px)", Float) = 1
        _TargetCellPx ("Target Cell Size (px)", Float) = 80
        _PixelsPerUnit ("Pixels Per World Unit", Float) = 100
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Opaque" }
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _BgColor, _LineColor;
            float _BaseCell, _Subdivisions, _LineWidth, _TargetCellPx, _PixelsPerUnit;

            struct v2f { float4 pos : SV_POSITION; float2 world : TEXCOORD0; };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.world = mul(unity_ObjectToWorld, v.vertex).xy;
                return o;
            }

            float gridLine(float2 p, float cell, float widthPx)
            {
                float2 coord = p / cell;
                float2 fw = fwidth(coord);
                float2 d = abs(frac(coord - 0.5) - 0.5);
                float2 l = saturate(1.0 - d / (fw * widthPx));
                return max(l.x, l.y);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // How many world units should one cell cover to be ~TargetCellPx on screen?
                float idealCell = _TargetCellPx / _PixelsPerUnit;

                float logV = log(idealCell / _BaseCell) / log(_Subdivisions);
                float level = floor(logV);
                float t = frac(logV);

                float cellFine   = _BaseCell * pow(_Subdivisions, level);
                float cellCoarse = cellFine * _Subdivisions;

                float fine   = gridLine(i.world, cellFine,   _LineWidth) * (1.0 - t);
                float coarse = gridLine(i.world, cellCoarse, _LineWidth);

                float g = saturate(max(fine, coarse));
                return lerp(_BgColor, _LineColor, g * _LineColor.a);
            }
            ENDCG
        }
    }
}