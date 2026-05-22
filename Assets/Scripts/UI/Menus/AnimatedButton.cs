using PrimeTween;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SR_MXM
{
    public class AnimatedButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        private Image image;
        [SerializeField] private float alpha = 0.8f;
        [SerializeField] private float scale = 1.5f;
        [SerializeField] private float duration = 0.2f;
        [SerializeField] SoundData buttonPressSFX;
        [SerializeField] SoundData buttonHoverSFX;

        private void Awake()
        {
            image = GetComponent<Image>();
            image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(buttonPressSFX).WithRandomPitch().Play();
            Tween.Scale(transform, startValue: Vector3.one, endValue: Vector3.one * scale, duration: duration, cycleMode: CycleMode.Yoyo, useUnscaledTime: true);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(buttonHoverSFX).WithRandomPitch().Play();
            Tween.Scale(transform, startValue: Vector3.one, endValue: Vector3.one * scale, duration: duration, useUnscaledTime: true);
            Tween.Alpha(image, startValue: 0f, endValue: alpha, duration: duration, useUnscaledTime: true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Tween.Scale(transform, startValue: Vector3.one * scale, endValue: Vector3.one, duration: duration, useUnscaledTime: true);
            Tween.Alpha(image, startValue: alpha, endValue: 0f, duration: duration, useUnscaledTime: true);
        }
    }

}