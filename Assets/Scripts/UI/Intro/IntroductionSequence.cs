using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SR_MXM
{
    public class IntroductionSequence : MonoBehaviour
    {
        private RectTransform _rectTransform;
        private TextMeshProUGUI _textContent;
        
        private void Awake()
        {
            _rectTransform = gameObject.GetComponent<RectTransform>();
            _textContent = gameObject.GetComponent<TextMeshProUGUI>();
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //var seq = Sequence.Create();
            //seq.Group();
            Sequence.Create(Tween.UIAnchoredPositionY(_rectTransform, startValue: _rectTransform.anchoredPosition.y, endValue: _rectTransform.anchoredPosition.y + 3000f, duration: 20f).OnComplete(() => SceneManager.LoadScene("Menu")));
            //Tween.UIAnchoredPosition3DZ(_rectTransform, startValue: 0, endValue: _rectTransform.localPosition.z + 1000f, duration: 10f);
            //Tween.LocalRotation(_rectTransform, startValue: new Vector3(0f, 0f, 0f), endValue: new Vector3(90f, 0f, 0f), duration: 7f);
            //Tween.TextFontSize(_textContent, startValue: 54, endValue: 44f, duration: 8f);
            //Tween.Scale(transform, startValue: 1, endValue: 0.6f, duration: 10f);


        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}