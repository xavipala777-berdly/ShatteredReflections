using PrimeTween;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Unity.Burst.Intrinsics.X86.Avx;

namespace SR_MXM
{
    [RequireComponent(typeof(HorizontalLayoutGroup))]
    public class BeatingTitle : MonoBehaviour
    {

        [Header("Animacion")]
        [SerializeField] private float amplitude = 30f;
        [SerializeField] private float duration = 1f;
        [SerializeField] private Ease easing = Ease.InOutSine;
        private void Awake()
        {
            Tween.Scale(transform, startValue: 1f, endValue: amplitude, duration: duration, easing, cycles: -1, cycleMode: CycleMode.Yoyo, useUnscaledTime: true);
        }
    }

    //Kirkaso
    #region
    /*
     * WE ARE CHARLIE KIRCK WE CARRY THE BLAME
     */
    #endregion
}
