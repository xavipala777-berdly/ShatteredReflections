using PrimeTween;
using SR_MXM;
using UnityEngine;

public class FlashScreen : MonoBehaviour
{
    [SerializeField] private MissatgeGlobal _eventChangePhase;
    [SerializeField] private MissatgeGlobal _endFight;
    [SerializeField] private SpriteRenderer frontFlash;
    [SerializeField] private float flashDuration = 0.25f;

    [SerializeField] private SoundData _changePhaseSFX;

    
    private void OnEnable()
    {
        _eventChangePhase.OnEvent += FlashPhase;
        _endFight.OnEvent += FlashPhase;
    }
    private void OnDisable()
    {
        _eventChangePhase.OnEvent -= FlashPhase;
        _endFight.OnEvent -= FlashPhase;
    }

    private void Start()
    {
        if (frontFlash != null)
        {
            Color c = frontFlash.color;
            c.a = 0;
            frontFlash.color = c;
        }
    }

    private void FlashPhase()
    {
        Sequence.Create()

               .Group(Tween.Alpha(frontFlash, startValue: 0, endValue: 1, duration: flashDuration))

               .ChainCallback(() => {
                
                   SoundManager.instance.CreateSound().WithPosition(transform.position).WithSoundData(_changePhaseSFX).WithRandomPitch().Play();

               })
               .Chain(Tween.Alpha(frontFlash, startValue: 1, endValue: 0, duration: flashDuration));
    }
   




}
