using PrimeTween;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Unity.Burst.Intrinsics.X86.Avx;

namespace SR_MXM
{
    [RequireComponent(typeof(HorizontalLayoutGroup))]
    public class MovingTitle : MonoBehaviour
    {
        [Header("Contenido")]
        [SerializeField] private string title;
        [SerializeField] private GameObject letterPrefab;

        [Header("Animacion")]
        [SerializeField] private float amplitude = 30f;
        [SerializeField] private float duration = 1f;
        [SerializeField] private float letterDelay = 0.1f;
        [SerializeField] private Ease easing = Ease.InOutSine;

        [Header("Fade-in")]
        [SerializeField] private float fadeDuration = 1f;
        [SerializeField] private float fadeStagger = 0.05f;

        private readonly List<Letter> _letters = new();
        //private Sequence sequence;
        public struct Letter
        {
            public RectTransform rect;
            public TextMeshProUGUI tmp;
        }
        private void Awake()
        {
            for (int i = 0; i < title.Length; i++)
            {
                GameObject go = Instantiate(letterPrefab, transform);
                var rect = go.GetComponent<RectTransform>();
                var tmp = go.GetComponent<TextMeshProUGUI>();

                tmp.text = title[i].ToString();
                tmp.alpha = 0f;

                _letters.Add(new Letter
                {
                    rect = rect,
                    tmp = tmp
                });               
            }
        }

        async void Start()
        {
            //GameManager._instance.onPreUnloadScene += StopSequence;
            
            await Awaitable.NextFrameAsync();
            //sequence = Sequence.Create();
            for (int i = 0; i < _letters.Count; i++)
            {
                RectTransform rect = _letters[i].rect;
                int putaLamda = i;
                Tween.UIAnchoredPositionY(
                        target: rect,
                        startValue: amplitude,
                        endValue: -amplitude,
                        duration: duration,
                        ease: easing,
                        startDelay: letterDelay * i,
                        useUnscaledTime: true
                    )
                    .OnComplete(() => StartWaveLoop(putaLamda));
            }
        }

        /*private void StopSequence(string scene)
        {
            if (gameObject.scene.name == scene) sequence.Stop();
        }*/

        private void StartWaveLoop(int index)
        {
            RectTransform rect = _letters[index].rect;
            TextMeshProUGUI tmp =_letters[index].tmp;
            //sequence.Group(
                Tween.UIAnchoredPositionY(
                target: rect,
                startValue: -amplitude,
                endValue: amplitude,
                duration: duration,
                ease: easing,
                cycles: -1,
                cycleMode: CycleMode.Yoyo,
                useUnscaledTime: true
            );//);
            Tween.Alpha(tmp, endValue: 1f, duration: fadeDuration, startDelay: fadeStagger * index);
        }
    }
}
