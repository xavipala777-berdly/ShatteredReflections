using System.Collections;
using UnityEngine;

namespace SR_MXM
{
    public class BossLaserAttackState : IState
    {
        private EnemyController _enemy;

        private bool _isFinished;
        private GameObject _portal1;
        private GameObject _portal2;
        private GameObject _laser;

        private GameObject _portalPrefab;
        private GameObject _laserPrefab;

        public BossLaserAttackState(EnemyController enemy, GameObject portalPrefab, GameObject laserPrefab)
        {
            _enemy = enemy;
            _portalPrefab = portalPrefab;
            _laserPrefab = laserPrefab;
        }

        public void OnEnter()
        {
            _isFinished = false;
            _enemy.StartCoroutine(LaserSequence());
        }

        private IEnumerator LaserSequence()
        {

            /////////////////////////////////POSICIONES POSICIOSAS
            float minX = _enemy.GetMinX();
            float maxX = _enemy.GetMaxX();
            float minY = _enemy.GetMinY();
            float maxY = _enemy.GetMaxY();

            Transform player = _enemy.GetPlayerTransform();

            if (player == null)
            {
                yield break;
            }

           
            Vector2 pos1 = GetRandomPointOnRectEdge(minX, maxX, minY, maxY);

        
            Vector2 pos2 = Vector2.zero;

            float playerX = player.position.x;
            float playerY = player.position.y;

            
            float randomOrient = Random.Range(0f, 1f);

            if (randomOrient > 0.5f)
            {
                //VERT-IGUAL Y PLAYER (no se me ocurre otra forma lol)

                float centerX = (minX + maxX) / 2f;

                if (pos1.x < centerX)
                {
                    pos2.x = maxX;
                }
                else
                {
                    pos2.x = minX;
                }

                pos2.y = playerY;
            }
            else
            {
                //VERT-IGUAL X PLAYER

                float centerY = (minY + maxY) / 2f;

                if (pos1.y < centerY)
                {
                    pos2.y = maxY;
                }
                else
                {
                    pos2.y = minY;
                }

                pos2.x = playerX;
            }

           
            _portal1 = Object.Instantiate(_portalPrefab, pos1, Quaternion.identity);
            _portal2 = Object.Instantiate(_portalPrefab, pos2, Quaternion.identity);

         
         
         ///////////////////////DIRECCION DIRECCIOSA
            Vector2 dir = pos2 - pos1;
            dir = dir.normalized;

            _portal1.transform.right = dir;
            _portal2.transform.right = -dir;

            yield return new WaitForSeconds(1.5f);

        
            _laser = Object.Instantiate(_laserPrefab, pos1, Quaternion.identity);
            _laser.transform.right = dir;

            ////////////////////ESCALAAYUDAPORFAVOR
            
            float distance = Vector2.Distance(pos1, pos2);

            SpriteRenderer sr = _laser.GetComponent<SpriteRenderer>();
            float spriteWidth = sr.sprite.bounds.size.x;

            float scaleX = distance / spriteWidth;

            _laser.transform.localScale = new Vector3(scaleX, 1.4f, 1f);

            yield return new WaitForSeconds(1f);

            Object.Destroy(_portal1);
            Object.Destroy(_portal2);
            Object.Destroy(_laser);

            _enemy.ResetHabilityTimer();
            _enemy.SetPerformingAttack(false); 
            _isFinished = true;
        }

        private Vector2 GetRandomPointOnRectEdge(float minX, float maxX, float minY, float maxY)
        {
            int edge = Random.Range(0, 4);

            if (edge == 0)
            {
                float y = Random.Range(minY, maxY);
                return new Vector2(minX, y);
            }
            else if (edge == 1)
            {
                float y = Random.Range(minY, maxY);
                return new Vector2(maxX, y);
            }
            else if (edge == 2)
            {
                float x = Random.Range(minX, maxX);
                return new Vector2(x, maxY);
            }
            else
            {
                float x = Random.Range(minX, maxX);
                return new Vector2(x, minY);
            }
        }

        public bool IsFinished()
        {
            return _isFinished;
        }

        public void Update() { }
        public void FixedUpdate() { }
        public void OnExit() { }
    }
}