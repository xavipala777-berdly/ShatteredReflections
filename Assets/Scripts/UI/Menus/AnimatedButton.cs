using PrimeTween;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SR_MXM
{
    public class AnimatedButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public void OnPointerClick(PointerEventData eventData)
        {
            Tween.Scale(transform, startValue: Vector3.one, endValue: Vector3.one * 1.7f, duration: 0.2f, cycleMode: CycleMode.Yoyo);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Tween.Scale(transform, startValue: Vector3.one, endValue: Vector3.one * 1.5f, duration: 0.2f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Tween.Scale(transform, startValue: Vector3.one * 1.5f, endValue: Vector3.one, duration: 0.2f);
        }
    }
}