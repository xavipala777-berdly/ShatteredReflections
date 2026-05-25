using PrimeTween;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SR_MXM
{
    public class IntroductionSequence : MonoBehaviour
    {
        private RectTransform _rectTransform;
        private TextMeshProUGUI _textContent;
        [SerializeField] private GameObject _breakdown;
        [SerializeField] private InputActionReference _skip;
        private Sequence _seq;

        [Header("Sound")]
        [SerializeField] private SoundData _glassSFX;
        [SerializeField] private SoundData _backgroundMusic;
        private void Awake()
        {
            _skip.action.started += Acelerar;

            _rectTransform = gameObject.GetComponent<RectTransform>();
            _textContent = gameObject.GetComponent<TextMeshProUGUI>();
        }
        

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        async void Start()
        {
            SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_backgroundMusic).Play();
            _seq = Sequence.Create(Tween.UIAnchoredPositionY(_rectTransform, startValue: _rectTransform.anchoredPosition.y, endValue: _rectTransform.anchoredPosition.y + 3000f, duration: 60f));
            await _seq;
            //await Sequence.Create(Tween.UIAnchoredPositionY(_rectTransform, startValue: _rectTransform.anchoredPosition.y, endValue: _rectTransform.anchoredPosition.y + 3000f, duration: 60f));

            if (_breakdown != null)
            {
                _breakdown.SetActive(true);
                SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_glassSFX).WithRandomPitch().Play();
            }
            SoundManager.instance.StopSound(_backgroundMusic);
            await Awaitable.WaitForSecondsAsync(1f);
            GameManager._instance.LoadSceneWithLoadingScreen("Menu");

        }



        async private void Acelerar(InputAction.CallbackContext context)
        {
            _seq.Stop();
            if (_breakdown != null)
            {
                _breakdown.SetActive(true);

            }

            await Awaitable.WaitForSecondsAsync(1f);
            GameManager._instance.LoadSceneWithLoadingScreen("Menu");
        }

        private void OnDestroy()
        {
            _skip.action.started -= Acelerar;
        }

    }
}