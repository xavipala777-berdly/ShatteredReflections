Shader "Custom/2DHologram_PerfectCenter"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Base Color", Color) = (1,1,1,1)
        _Distortion ("Fuerza de Distorsion", Range(0,0.2)) = 0.05
        _NoiseTex ("Ruido", 2D) = "white" {} 
        _NoiseScale ("Escala Ruido", Range(0.1,10)) = 2
        _Speed ("Velocidad", Range(0,5)) = 1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM //este shader como los otros tienen que tener el Wrap Mode en Repeat pq si no no se repite la animacion / implosión 
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _NoiseTex;
            float4 _Color;
            float _Distortion; //cuanto se desplaza/distorsiona de la posicion original
            float _NoiseScale; //tamaño interferencias
            float _Speed; //(no hace falta explicarlo xD)

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target {
                // Calcula dos coords de ruido que se mueven en opuestas pq no se mueva hacia una direccion (pareceria viento si no)
                float2 timeUV1 = i.uv * _NoiseScale + float2(_Time.y * _Speed, 0); //derecha
                float2 timeUV2 = i.uv * _NoiseScale - float2(_Time.y * _Speed * 0.8, _Time.y * 0.2); //izquierda y arriba
                
                // Lee el ruido de dos sitios
                float4 n1 = tex2D(_NoiseTex, timeUV1);
                float4 n2 = tex2D(_NoiseTex, timeUV2);
                
                //Se restan para contrarestarse pq si no se desplazaba epicamente en las cords derecha y arriba
             
                float2 offset = (n1.rg - n2.rg) * _Distortion;

                float2 finalUV = i.uv + offset;

                // se encarga de que no se salga del sprite pq el step devuelve 1 si el segundo parametro es mas grande que el primero
                //(si sale fuera la mascara se vuelve 0 y el pixel lo pone invisible)
                float mask = step(0, finalUV.x) * step(finalUV.x, 1) * step(0, finalUV.y) * step(finalUV.y, 1);

                fixed4 col = tex2D(_MainTex, finalUV) * _Color;
                col.a *= mask;

                return col;
            }
            ENDCG
        }
    }
}