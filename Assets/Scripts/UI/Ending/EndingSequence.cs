using PrimeTween;
using SR_MXM;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class EndingSequence : MonoBehaviour
{
    private RectTransform _rectTransform;
    private TextMeshProUGUI _textContent;
    [SerializeField] private InputActionReference _skip;
    private Sequence _seq;
    private void Awake()
    {
        _skip.action.started += Acelerar;

        _rectTransform = gameObject.GetComponent<RectTransform>();
        _textContent = gameObject.GetComponent<TextMeshProUGUI>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {

        _seq = Sequence.Create(Tween.UIAnchoredPositionY(_rectTransform, startValue: _rectTransform.anchoredPosition.y, endValue: _rectTransform.anchoredPosition.y + 3000f, duration: 60f));
        await _seq;
        //await Sequence.Create(Tween.UIAnchoredPositionY(_rectTransform, startValue: _rectTransform.anchoredPosition.y, endValue: _rectTransform.anchoredPosition.y + 3000f, duration: 60f));

      
        await Awaitable.WaitForSecondsAsync(1f);
        GameManager._instance.LoadSceneWithLoadingScreen("Menu");

    }



    async private void Acelerar(InputAction.CallbackContext context)
    {
        _seq.Stop();
       
        await Awaitable.WaitForSecondsAsync(1f);
        GameManager._instance.LoadSceneWithLoadingScreen("Menu");
    }


    private void OnDestroy()
    {
        _skip.action.started -= Acelerar;
    }

}
