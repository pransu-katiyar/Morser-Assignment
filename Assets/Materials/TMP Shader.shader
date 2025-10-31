Shader "Custom/TMP Always Visible"
{
    Properties
    {
        _FaceColor("Face Color", Color) = (1,1,1,1)
        _MainTex("Font Atlas", 2D) = "white" {}
        _OutlineColor("Outline Color", Color) = (0,0,0,1)
        _OutlineWidth("Outline Width", Range(0, 1)) = 0.0
        _FaceDilate("Face Dilate", Range(-1, 1)) = 0.0
    }

    SubShader
    {
        Tags { "Queue"="Overlay" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Lighting Off
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed4 _FaceColor;
            fixed4 _OutlineColor;
            float _OutlineWidth;
            float _FaceDilate;

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv);
                float distance = c.a + _FaceDilate;
                float smoothing = fwidth(distance);
                float alpha = smoothstep(0.5 - smoothing, 0.5 + smoothing, distance);
                fixed4 color = _FaceColor;
                color.a *= alpha;
                return color;
            }
            ENDCG
        }
    }
}
