Shader "Custom/CrownShader" 
{
    Properties 
    {
        _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {} //imagen a pintar (maldito unity lo hace automatico)
        _NoiseTex ("Base (RGB) Trans (A)", 2D) = "white" {}
        _SpriteColor ("Color Tint Mult", Color) = (1,1,1,1)
    }
    
    SubShader
    {
        Tags {"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent"} //para que haya partes transparentes que se dibujen despues y
                                                                                        //si ver a traves
        Blend SrcAlpha OneMinusSrcAlpha //para poder tocar el alpha (transparencia)
        
        Pass //primera dibujada (eso son los pass lol) Distorsion
        {
            CGPROGRAM
            #pragma vertex vert_vct  //coge pos en 3D y la vuelve 2D para la pantalla
            #pragma fragment frag_mult //pintor pixeles
            #pragma fragmentoption ARB_precision_hint_fastest
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _NoiseTex;
            float4 _MainTex_ST;
            float4 _NoiseTex_ST;

            struct vct
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            vct vert_vct(vct v)  //pasa las coordenadas UV para decir como poner la imagen en el modelo
            {
                vct o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.texcoord = v.texcoord;
                return o;
            }

            fixed4 frag_mult(vct i) : COLOR  //en vez de leer la textura se crea shim que usa el UV y las cordenadas usando el tiempo de Unity para darle el efecto temblor/distorsion
            {
                float2 shim = i.texcoord + float2( 
                    tex2D(_NoiseTex, i.vertex.xy/250 - float2(_Time.w/7.2, 0)).x,
                    tex2D(_NoiseTex, i.vertex.xy/250 - float2(0, _Time.w/7.2)).y
                )/ 20;

                shim *= float2(0.97, 0.91);
                shim -= float2(0.01, 0);

                fixed4 col = tex2D(_MainTex, shim) * i.color; //se multiplica por el color del sprite renderer y se pinta la textura con el movimiento
                return col;
            }
            
            ENDCG
        } 
        Pass //segundo pass pequeño (no se porque no se ve, ayuda Hector )
        {
            CGPROGRAM
            #pragma vertex vert_vct
            #pragma fragment frag_mult 
            #pragma fragmentoption ARB_precision_hint_fastest
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _NoiseTex;
            float4 _MainTex_ST;
            float4 _NoiseTex_ST;

            float4 _SpriteColor;

            struct vct  
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            vct vert_vct(vct v) //prepara posiciones again
            {
                vct o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.texcoord = v.texcoord;
                return o;
            }

            fixed4 frag_mult(vct i) : COLOR //hace la operacion para encogerl la imagen un 10%, lee la nueva imagen encogida y la pinta
            {
                float2 uv = i.texcoord;
                uv -= 0.5;
                uv *= 1.5;
                uv += 0.5;

                fixed4 col = tex2D(_MainTex, uv);
                col.rgb = _SpriteColor.rgb;

                return col;
            }
            
            ENDCG
        } 
    }
}