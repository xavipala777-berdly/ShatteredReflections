using PrimeTween;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SR_MXM
{
    public struct LetterData
    {
        public RectTransform rectT;
        public TextMeshProUGUI text;
    }

    [RequireComponent(typeof(HorizontalLayoutGroup))]
    public class MovingTitle : MonoBehaviour
    {
        [SerializeField] private string title;
        //[SerializeField] private float fontSize;
        [SerializeField] private float distance;
        [SerializeField] private float time;
        [SerializeField] private Ease easing;
        [SerializeField] private GameObject letterPrefab;
        private List<LetterData> _letters = new();

        private void Awake()
        {
            for (int i = 0; i < title.Length; i++)
            {
                GameObject go = Instantiate(letterPrefab, transform);
                var rect = go.GetComponent<RectTransform>();
                TextMeshProUGUI letter = go.GetComponent<TextMeshProUGUI>();
                letter.text = title[i].ToString();
                //letter.fontSize = fontSize;
                _letters.Add(new LetterData { rectT = rect, text = letter });
            }
        }

        /*void Start()
        {
            //var yOrigin = _letters[0].transform.position.y;

            for (int i = 0; i < _letters.Count; i++)
            {
                var rect = _letters[i];
                Tween.Custom(0f, 1f, 4f, val =>
                {
                    rect.text.alpha = val;
                });

                float ypos = Mathf.Sin((i / (float)_letters.Count)) * distance;
                print((i / (float)_letters.Count));

                Tween.UIAnchoredPositionY(rect.rectT,startDelay: .2f*i, duration: time, startValue: 0, endValue: distance, ease: easing, useUnscaledTime: true)
                    .OnComplete(() => suicidio(rect));
            }
        }

        private void suicidio(LetterData rect)
        {
            Sequence seq = Sequence.Create(cycles: -1, cycleMode: Sequence.SequenceCycleMode.Yoyo)
                .Chain(Tween.UIAnchoredPositionY(rect.rectT, duration: time, startValue: distance, endValue: 0, ease: easing, useUnscaledTime: true))
                .Chain(Tween.UIAnchoredPositionY(rect.rectT, duration: time, startValue: 0, endValue: distance, ease: easing, useUnscaledTime: true));
        }*/
    }
}