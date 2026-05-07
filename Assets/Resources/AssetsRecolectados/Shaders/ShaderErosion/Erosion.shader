Shader "Unlit/Erosion"
{
    Properties
    {
        //Mezcla de origen (cómo se mezcla el color del shader)
        [Enum(UnityEngine.Rendering.BlendMode)]
        _ScrFactor("Src Factor", Float) = 5

        //Mezcla de destino (cómo se mezcla con lo que ya está en pantalla)
        [Enum(UnityEngine.Rendering.BlendMode)]
        _DstFactor("Dst Factor", Float) = 10

        //Operación de blending
        [Enum(UnityEngine.Rendering.BlendOp)]
        _Opp("Operation", Float) = 0

        //Textura principal
        _MainTex ("Texture", 2D) = "white" {}

        //Textura máscara de la erosión
        _MaskTex ("Mask Texture", 2D) = "white" {}

        //Valor que controla cuánto del objeto está revelado
        _RevealValue("Reveal", float) = 0

        //Grosor del borde de la erosión
        _Feather("Feather", float) = 0

        //Color que aparece en la zona erosionada
        [HDR] _ErodeColor("Erode Color", color) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }

        LOD 100

        Blend [_ScrFactor] [_DstFactor]
        BlendOp [_Opp]

        Pass
        {
            CGPROGRAM

            //Funciones:
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;   //Posición del vértice
                float2 uv : TEXCOORD0;      //Coordenadas UV
            };

            struct v2f
            {
                float4 vertex : SV_POSITION; //Posición en pantalla
                float2 uvMain : TEXCOORD0;   //UV para textura principal
                float2 uvMask : TEXCOORD1;   //UV para textura máscara
            };

            //Textura principal
            sampler2D _MainTex;
            float4 _MainTex_ST;

            //Textura de máscara
            sampler2D _MaskTex;
            float4 _MaskTex_ST;

            //Parámetros de erosión
            float _RevealValue;
            float _Feather;

            //Color de erosión
            float4 _ErodeColor;

            v2f vert(appdata v)
            {
                v2f o;

                // Convierte la posición del objeto a coordenadas de pantalla
                o.vertex = UnityObjectToClipPos(v.vertex);

                // Transforma las UV (incluye tiling y offset)
                o.uvMain = TRANSFORM_TEX(v.uv, _MainTex);
                o.uvMask = TRANSFORM_TEX(v.uv, _MaskTex);

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                //Sampleamos la textura principal (leer la textura/ obtener el color)
                fixed4 col = tex2D(_MainTex, i.uvMain);

                //Sampleamos la máscara 
                fixed4 mask = tex2D(_MaskTex, i.uvMask);

                //Generamos una animación automática con el tiempo (0 a 1)
                float revealAnim = sin(_Time.y * 2.0) * 0.5 + 0.5;

                //Parte superior del borde de erosión
                float revealAmountTop = step(mask.r, revealAnim + _Feather);

                //Parte inferior del borde de erosión
                float revealAmountBottom = step(mask.r, revealAnim - _Feather);

                //Ladiferencia entre ambas define solo el borde
                float revealDifference = revealAmountTop - revealAmountBottom;

                //Mezcla entre el color original y el color de erosión
                //revealDifference actúa como máscara del borde
                float3 finalCol = lerp(col.rgb, _ErodeColor.rgb, revealDifference);

                return fixed4(finalCol, col.a * revealAmountTop);
            }

            ENDCG
        }
    }
}