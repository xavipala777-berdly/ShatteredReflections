Shader "Custom/Wter"
{
    Properties
    {
        _MainTex ("Screen Texture", 2D) = "white" {}
        _Noise1 ("Noise 1", 2D) = "white" {}
        _Noise2 ("Noise 2", 2D) = "white" {}
        _Scroll1 ("Scroll 1", Vector) = (0.05, 0.05, 0, 0)
        _Scroll2 ("Scroll 2", Vector) = (-0.05, -0.05, 0, 0)
        _DistortionStrength ("Distortion Strength", Range(-1,1)) = 0.2
    }
    SubShader
    {
        Tags { 
        "Queue"="Transparent"
        "RenderType"="Transparent"
        "CanUseSpriteAtlas"="True"
        }

        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM

            // Definición de funciones shader
            #pragma vertex vert
            #pragma fragment frag

            // Librería básica de Unity
            #include "UnityCG.cginc"

            // Variables accesibles desde Properties
            sampler2D _MainTex;
            sampler2D _Noise1;
            sampler2D _Noise2;
            float4 _Scroll1;
            float4 _Scroll2;
            float _DistortionStrength;

            // Datos que vienen del mesh
            struct appdata
            {
                float4 vertex : POSITION; // posición del vértice
                float2 uv : TEXCOORD0;    // coordenadas UV
            };

            // Datos que se pasan del vertex al fragment shader
            struct v2f
            {
                float2 uv : TEXCOORD0;    // UV interpoladas
                float4 pos : SV_POSITION; // posición en pantalla
            };

            // Vertex Shader: transforma los vértices
            v2f vert (appdata v)
            {
                v2f o;

                // Convierte el vértice al espacio de clip (pantalla)
                o.pos = UnityObjectToClipPos(v.vertex);

                // Pasa las UV sin modificar
                o.uv = v.uv;

                return o;
            }

            // Fragment Shader: calcula el color final de cada píxel
            fixed4 frag (v2f i) : SV_Target
            {

                // Desplaza las UV con el tiempo (_Time.y) para animar el ruido
                float2 scrollUV1 = i.uv + _Scroll1.xy * _Time.y;
                float2 scrollUV2 = i.uv + _Scroll2.xy * _Time.y;

                // Multiplica dos ruidos para generar un patrón más complejo
                float depth = tex2D(_Noise1, scrollUV1).r *
                              tex2D(_Noise2, scrollUV2).r;

                // Usa el valor de depth para distorsionar las UV
                float2 distortedUV = i.uv + _DistortionStrength * depth;

                // Muestra la textura principal con las UV distorsionadas
                fixed4 col = tex2D(_MainTex, distortedUV);

                return col;
            }

            ENDCG
        }
    }
}