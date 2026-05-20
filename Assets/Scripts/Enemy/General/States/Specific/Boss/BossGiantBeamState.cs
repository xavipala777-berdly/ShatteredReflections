using System.Collections;
using UnityEngine;
using PrimeTween;



namespace SR_MXM
{
    public class BossGiantBeamState : IState
    {
        private EnemyController _enemy;
        private GameObject _laserPrefab;
        private bool _isFinished;
        private float _bossOutsideOffset = 4f;
        private SpriteRenderer _spriteRenderer;
        private SoundData chargeGiantBeamSFX;
        private SoundData tpSFX;
        private SoundData giantBeamSFX;

        public BossGiantBeamState(EnemyController enemy, GameObject laserPrefab, SoundData _giantBeamSFX, SoundData _chargeGiantBeamSFX, SoundData _tpSFX)
        {
            _enemy = enemy;
            _laserPrefab = laserPrefab;
            _spriteRenderer = _enemy.GetComponent<SpriteRenderer>();
            giantBeamSFX = _giantBeamSFX;
            tpSFX = _tpSFX;
            chargeGiantBeamSFX = _chargeGiantBeamSFX ;
           
        }

        public void OnEnter()
        {
            _isFinished = false;
            _enemy.StartCoroutine(GiantBeamRoutine());
        }

        private IEnumerator GiantBeamRoutine()
        {
          
            int attackSide = UnityEngine.Random.Range(0, 4);
            Vector2 bossPos = Vector2.zero;
            float rotationZ = 0f;
            Vector3 targetScale = Vector3.one;

            float areaMinX = _enemy.GetMinX();
            float areaMaxX = _enemy.GetMaxX();
            float areaMinY = _enemy.GetMinY();
            float areaMaxY = _enemy.GetMaxY();

            float halfWidth = _enemy.bossAreaSize.x / 2f;
            float halfHeight = _enemy.bossAreaSize.y / 2f;
            float quarterWidth = _enemy.bossAreaSize.x / 4f;
            float quarterHeight = _enemy.bossAreaSize.y / 4f;

            switch (attackSide)
            {
                case 0: // MITAD IZQUIERDA
                    bossPos = new Vector2(_enemy.bossAreaCenter.x - quarterWidth, areaMaxY + _bossOutsideOffset);
                    rotationZ = -90f;
                    targetScale = new Vector3(bossPos.y - areaMinY, halfWidth, 1f);
                    break;
                case 1: // MITAD DERECHA
                    bossPos = new Vector2(_enemy.bossAreaCenter.x + quarterWidth, areaMaxY + _bossOutsideOffset);
                    rotationZ = -90f;
                    targetScale = new Vector3(bossPos.y - areaMinY, halfWidth, 1f);
                    break;
                case 2: // MITAD ARRIBA
                    bossPos = new Vector2(areaMinX - _bossOutsideOffset, _enemy.bossAreaCenter.y + quarterHeight);
                    rotationZ = 0f;
                    targetScale = new Vector3(areaMaxX - bossPos.x, halfHeight, 1f);
                    break;
                case 3: // MITAD ABAJO
                    bossPos = new Vector2(areaMinX - _bossOutsideOffset, _enemy.bossAreaCenter.y - quarterHeight);
                    rotationZ = 0f;
                    targetScale = new Vector3(areaMaxX - bossPos.x, halfHeight, 1f);
                    break;
            }

            _enemy.transform.position = bossPos;


            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(tpSFX).WithRandomPitch().Play();
            yield return Tween.Scale(_enemy.transform, endValue: 0f, duration: 0.2f, ease: Ease.InBack).ToYieldInstruction();

           
            _enemy.transform.position = bossPos;
         

      
            Vector3 normalScale = new Vector3(_enemy.getFacing(), 1, 1);
            yield return Tween.Scale(_enemy.transform, endValue: normalScale, duration: 0.2f, ease: Ease.OutBack).ToYieldInstruction();

         
            Tween.Color(_spriteRenderer, Color.red, 1.5f);
            Tween.ShakeLocalPosition(_enemy.transform, strength: new Vector3(0.3f, 0.3f, 0), duration: 1.5f);
            
            yield return new WaitForSeconds(1.5f);


            GameObject laser = Object.Instantiate(_laserPrefab, bossPos, Quaternion.Euler(0, 0, rotationZ));

            laser.transform.localScale = new Vector3(0.02f, 0.2f, 1f);

            Tween.ScaleX(laser.transform, endValue: targetScale.x, duration: 0.5f);
            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(chargeGiantBeamSFX).WithRandomPitch().Play();
            yield return new WaitForSeconds(2.5f);
            Tween.ShakeLocalPosition(laser.transform, strength: new Vector3(0, 0.2f), duration: 2.5f, frequency: 30);
            Tween.ScaleY(laser.transform, endValue: targetScale.y, duration: 0.3f, ease: Ease.OutExpo);
            SoundManager.instance.CreateSound().WithPosition(_enemy.transform.position).WithSoundData(giantBeamSFX).WithRandomPitch().Play();


            yield return new WaitForSeconds(2.3f);


            yield return Tween.ScaleY(laser.transform, endValue: 0f, duration: 0.3f).ToYieldInstruction();

            Object.Destroy(laser);

            _enemy.ConsumeAbility(); 
            _enemy.ResetHabilityTimer(); 
            _isFinished = true;
        }

        public void OnExit()
        {
            Tween.Color(_spriteRenderer, Color.white, 0.5f);
        }

        public bool IsFinished() => _isFinished;
        public void Update() { }
        public void FixedUpdate() { }
    }
}