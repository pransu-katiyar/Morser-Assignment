Shader "Custom/UnlitAlwaysOnTop"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,0,1)
    }

    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Opaque" }
        Lighting Off
        ZWrite Off
        ZTest Always
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Color [_Color]
        }
    }
}
