using PrimeTween;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SR_MXM
{
    [RequireComponent(typeof(HorizontalLayoutGroup))]
    public class MainMenuTitle : MonoBehaviour
    {
        [SerializeField] private string title;
        [SerializeField] private GameObject letterPrefab;
        private List<RectTransform> _letters = new();


        void Start()
        {
            for (int i = 0; i < title.Length; i++)
            {
                GameObject go = Instantiate(letterPrefab, transform);
                var rect = go.GetComponent<RectTransform>();
                TextMeshProUGUI letter = go.GetComponent<TextMeshProUGUI>();
                letter.text = title[i].ToString();
                _letters.Add(rect);
            }

            /*var seq = Sequence.Create();
            for (int i = 0; i < _letters.Count; i++)
            {
                seq.ChainDelay(0.1f);
                seq.Group(
                    Tween.Custom(
                        startValue: 0f,
                        endValue: 20f,
                        duration: 1f,
                        cycles: -1,
                        cycleMode: CycleMode.Yoyo,
                        ease: Ease.InOutSine,
                        onValueChange: val => _letters[i].anchoredPosition = new Vector2(_letters[i].anchoredPosition.x, val)
                    )
                );
            }*/
        }
    }
}