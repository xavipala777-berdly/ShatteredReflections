Shader "Custom/SpriteGlowOutline"
{
Properties
{
    [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
    [HDR] _Color ("Tint", Color) = (1,1,1,1)
    [HDR] _GlowColor ("Glow Color", Color) = (1,0,0,1)
    _GlowSize ("Glow Size", Range(0,0.05)) = 0.01
}

SubShader
{
    Tags
    {
        "Queue"="Transparent"
        "IgnoreProjector"="True"
        "RenderType"="Transparent"
        "CanUseSpriteAtlas"="True"
    }

    Cull Off
    Lighting Off
    ZWrite Off
    Blend SrcAlpha OneMinusSrcAlpha

    Pass
    {
        CGPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "UnityCG.cginc"

        sampler2D _MainTex;
        float4 _MainTex_TexelSize;

        float4 _Color;
        float4 _GlowColor;
        float _GlowSize; //grosor brillo

        //los structs en los shaders son para decirle a la grafica como quieres tu modelo cosa
        struct appdata
        {
            float4 vertex : POSITION;
            float2 texcoord : TEXCOORD0;
            float4 color : COLOR;
        };

        struct v2f
        {
            float4 vertex : SV_POSITION;
            float2 uv : TEXCOORD0;
            float4 color : COLOR;
        };

        v2f vert (appdata v)
        {
            v2f o;
            o.vertex = UnityObjectToClipPos(v.vertex);
            o.uv = v.texcoord;
            o.color = v.color;
            return o;
        }

        fixed4 frag (v2f i) : SV_Target
        {
            // color original 
            fixed4 col = tex2D(_MainTex, i.uv) * i.color * _Color;

            // glow alrededor
            float4 glow = float4(0,0,0,0);
            int samples = 8;
            float2 offsets[8] = { //8 direcciones norte, sud, etc...  para recorrerlas en el for desplazandose desde el pixel actual hacia esa con el glow y bajandole 
                float2(_GlowSize,0), float2(-_GlowSize,0), //usando el alfa .a  para mirar si el que hay al lado no es transparente se suma el color del brillo a la variable glow
                float2(0,_GlowSize), float2(0,-_GlowSize),
                float2(_GlowSize,_GlowSize), float2(-_GlowSize,_GlowSize),
                float2(_GlowSize,-_GlowSize), float2(-_GlowSize,-_GlowSize)
            };

            for(int s=0; s<samples; s++)
            {
                glow += tex2D(_MainTex, i.uv + offsets[s]).a * _GlowColor;
            }

            glow /= samples; // dividir resultado en 8 para que se difumine y no sea un bloque tieso de un color plano

            // compara el color original y el glow calculado, si el pixel es del sprite el max elige el color, si es transparente y está en borde elige tambien el color del resplandor
            return max(col, glow);
        }

        ENDCG
    }
}
}