Shader "DualCore/PumpCurrents"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            struct Input { float4 pos : POSITION; half4 tint : COLOR; };
            struct Output { float4 pos : SV_POSITION; half4 tint : COLOR0; };
            Output Vert(Input v)
            {
                Output o;
                o.pos = UnityObjectToClipPos(v.pos);
                o.tint = v.tint;
                #ifndef UNITY_COLORSPACE_GAMMA
                o.tint.rgb = GammaToLinearSpace(o.tint.rgb);
                #endif
                return o;
            }
            half4 Frag(Output i) : SV_Target { return i.tint; }
            ENDHLSL
        }
    }
}
