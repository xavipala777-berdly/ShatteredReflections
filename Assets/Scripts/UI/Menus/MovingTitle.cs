using PrimeTween;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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

        private readonly List<RectTransform> _letters = new();

        private void Awake()
        {
            for (int i = 0; i < title.Length; i++)
            {
                GameObject go = Instantiate(letterPrefab, transform);
                var rect = go.GetComponent<RectTransform>();
                var tmp = go.GetComponent<TextMeshProUGUI>();

                tmp.text = title[i].ToString();
                tmp.alpha = 0f;

                _letters.Add(rect);

                Tween.Alpha(tmp, endValue: 1f, duration: fadeDuration, startDelay: fadeStagger * i);
            }
        }

        private void Start()
        {
            for (int i = 0; i < _letters.Count; i++)
            {
                RectTransform rect = _letters[i];

                Tween.UIAnchoredPositionY(
                        target: rect,
                        startValue: amplitude,
                        endValue: -amplitude,
                        duration: duration,
                        ease: easing,
                        startDelay: letterDelay * i,
                        useUnscaledTime: true
                    )
                    .OnComplete(() => StartWaveLoop(rect));
            }
        }

        private void StartWaveLoop(RectTransform rect)
        {
            Tween.UIAnchoredPositionY(
                target: rect,
                startValue: -amplitude,
                endValue: amplitude,
                duration: duration,
                ease: easing,
                cycles: -1,
                cycleMode: CycleMode.Yoyo,
                useUnscaledTime: true
            );
        }
    }
}
