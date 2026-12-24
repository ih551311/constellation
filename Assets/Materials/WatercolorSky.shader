// 6장짜리 우주 하늘을 번지게 해서 자잘한 별을 지우고, 남색 바탕 위에 성운 색만 얹는다.
Shader "Constellation/Watercolor Sky"
{
    Properties
    {
        _Night ("Night", Color) = (0.05, 0.075, 0.18, 1)
        _Strength ("Nebula Strength", Range(0, 2)) = 0.8
        _Color ("Keep Color", Range(0, 1)) = 0.55
        _Blur ("Blur", Range(0, 0.1)) = 0.028
        [NoScaleOffset] _FrontTex ("Front", 2D) = "black" {}
        [NoScaleOffset] _BackTex ("Back", 2D) = "black" {}
        [NoScaleOffset] _LeftTex ("Left", 2D) = "black" {}
        [NoScaleOffset] _RightTex ("Right", 2D) = "black" {}
        [NoScaleOffset] _UpTex ("Up", 2D) = "black" {}
        [NoScaleOffset] _DownTex ("Down", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        CGINCLUDE
        #include "UnityCG.cginc"

        fixed4 _Night;
        half _Strength, _Color, _Blur;

        struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        struct v2f { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };

        v2f vert(appdata v)
        {
            v2f o;
            UNITY_SETUP_INSTANCE_ID(v);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            o.vertex = UnityObjectToClipPos(v.vertex);
            o.uv = v.uv;
            return o;
        }

        // 해바라기 씨 모양으로 24곳을 찍어 섞어서 자잘한 별을 지운다
        half3 Smear(sampler2D face, float2 uv)
        {
            half3 sum = 0;
            for (int i = 0; i < 24; i++)
            {
                float angle = i * 2.39996, far = sqrt((i + 0.5) / 24.0) * _Blur;
                sum += tex2Dlod(face, float4(uv + far * float2(cos(angle), sin(angle)), 0, 3)).rgb;
            }
            return sum / 24;
        }

        fixed4 Paint(half3 nebula)
        {
            half bright = dot(nebula, half3(0.3, 0.45, 0.25));
            nebula = lerp(bright * half3(0.6, 0.75, 1.3), nebula, _Color); // 튀는 색을 푸른 쪽으로 모은다
            nebula = nebula / (1 + nebula * 1.5);                          // 너무 밝은 줄기를 눌러 준다
            return fixed4(_Night.rgb + nebula * _Strength, 1);
        }
        ENDCG

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            sampler2D _FrontTex;
            fixed4 frag(v2f i) : SV_Target { return Paint(Smear(_FrontTex, i.uv)); }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            sampler2D _BackTex;
            fixed4 frag(v2f i) : SV_Target { return Paint(Smear(_BackTex, i.uv)); }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            sampler2D _LeftTex;
            fixed4 frag(v2f i) : SV_Target { return Paint(Smear(_LeftTex, i.uv)); }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            sampler2D _RightTex;
            fixed4 frag(v2f i) : SV_Target { return Paint(Smear(_RightTex, i.uv)); }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            sampler2D _UpTex;
            fixed4 frag(v2f i) : SV_Target { return Paint(Smear(_UpTex, i.uv)); }
            ENDCG
        }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            sampler2D _DownTex;
            fixed4 frag(v2f i) : SV_Target { return Paint(Smear(_DownTex, i.uv)); }
            ENDCG
        }
    }
}
