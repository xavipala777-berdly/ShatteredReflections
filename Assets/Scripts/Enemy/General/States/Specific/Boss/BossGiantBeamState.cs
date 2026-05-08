using System.Collections;
using UnityEngine;

namespace SR_MXM
{
    public class BossGiantBeamState : IState
    {
        private EnemyController _enemy;
        private GameObject _laserPrefab;
        private bool _isFinished;

        public BossGiantBeamState(EnemyController enemy, GameObject laserPrefab)
        {
            _enemy = enemy; _laserPrefab = laserPrefab;
        }

        public void OnEnter()
        {
            _isFinished = false;
            _enemy.StartCoroutine(GiantBeamRoutine());
        }

        private IEnumerator GiantBeamRoutine()
        {
            bool isVertical = UnityEngine.Random.value > 0.5f;
            Vector2 spawnPos;
            float angle = 0;
            Vector3 targetScale;

            if (isVertical)
            {
                bool leftSide = UnityEngine.Random.value > 0.5f;
               
                float xPos = leftSide ? _enemy.GetMinX() : _enemy.bossAreaCenter.x;
                spawnPos = new Vector2(xPos, _enemy.bossAreaCenter.y);
                angle = 0; // Apunta a la derecha
                targetScale = new Vector3(_enemy.bossAreaSize.x / 2f, _enemy.bossAreaSize.y, 1f);

                _enemy.transform.position = new Vector2(leftSide ? _enemy.GetMaxX() - 2 : _enemy.GetMinX() + 2, _enemy.bossAreaCenter.y);
            }
            else
            {
                bool topSide = UnityEngine.Random.value > 0.5f;
                float yPos = topSide ? _enemy.GetMaxY() : _enemy.bossAreaCenter.y;
                spawnPos = new Vector2(_enemy.bossAreaCenter.x, yPos);
                angle = -90f; 
                targetScale = new Vector3(_enemy.bossAreaSize.y / 2f, _enemy.bossAreaSize.x, 1f);

                _enemy.transform.position = new Vector2(_enemy.bossAreaCenter.x, topSide ? _enemy.GetMinY() + 2 : _enemy.GetMaxY() - 2);
            }

            GameObject laser = UnityEngine.Object.Instantiate(_laserPrefab, spawnPos, Quaternion.Euler(0, 0, angle));
            laser.transform.localScale = new Vector3(0, targetScale.y, 1); 

            yield return PrimeTween.Tween.ScaleX(laser.transform, targetScale.x, 0.5f).ToYieldInstruction();
            yield return new WaitForSeconds(3f);
            yield return PrimeTween.Tween.ScaleX(laser.transform, 0, 0.5f).ToYieldInstruction();

            UnityEngine.Object.Destroy(laser);
            _isFinished = true;
        }

        public bool IsFinished() => _isFinished;
        public void Update() { }
        public void FixedUpdate() { }
        public void OnExit() { }

    }

}
