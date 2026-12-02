Shader "Custom/ToonPeau"
{
    Properties
    {
        _Color ("Couleur Principale", Color) = (1,1,1,1)
        _MainTex ("Texture (Albedo)", 2D) = "white" {}
        _ShadowColor ("Couleur de l'Ombre", Color) = (0.55, 0.55, 0.65, 1)
        _ShadowThreshold ("Seuil d'Ombre", Range(0, 1)) = 0.5
        _ShadowSmoothness ("Douceur du Bord", Range(0.001, 0.2)) = 0.02
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        #pragma surface surf ToonRamp fullforwardshadows

        sampler2D _MainTex;
        fixed4 _Color;
        fixed4 _ShadowColor;
        float _ShadowThreshold;
        float _ShadowSmoothness;

        struct Input
        {
            float2 uv_MainTex;
        };

        half4 LightingToonRamp (SurfaceOutput s, half3 lightDir, half atten)
        {
            half NdotL = dot(s.Normal, lightDir);
            half lightIntensity = smoothstep(_ShadowThreshold - _ShadowSmoothness, _ShadowThreshold + _ShadowSmoothness, NdotL * atten);
            half3 ramp = lerp(_ShadowColor.rgb, half3(1,1,1), lightIntensity);

            half4 c;
            c.rgb = s.Albedo * _LightColor0.rgb * ramp;
            c.a = s.Alpha;
            return c;
        }

        void surf (Input IN, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = c.rgb;
            o.Alpha = c.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
