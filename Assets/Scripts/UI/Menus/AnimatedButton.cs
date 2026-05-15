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
        private void Awake()
        {
            image = GetComponent<Image>();
            image.color = new Color(image.color.r, image.color.g, image.color.b, 0f);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Tween.Scale(transform, startValue: Vector3.one, endValue: Vector3.one * 1.7f, duration: 0.2f, cycleMode: CycleMode.Yoyo, useUnscaledTime: true);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Tween.Scale(transform, startValue: Vector3.one, endValue: Vector3.one * 1.5f, duration: 0.2f, useUnscaledTime: true);
            Tween.Alpha(image, startValue: 0f, endValue: 0.8f, duration: 0.2f, useUnscaledTime: true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Tween.Scale(transform, startValue: Vector3.one * 1.5f, endValue: Vector3.one, duration: 0.2f, useUnscaledTime: true);
            Tween.Alpha(image, startValue: 0.8f, endValue: 0f, duration: 0.2f, useUnscaledTime: true);
        }
    }
}