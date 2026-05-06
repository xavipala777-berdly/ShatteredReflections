using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;
using Random = UnityEngine.Random;

namespace SR_MXM
{
    public class BossFlyState : IState
    {
        private EnemyController _enemy;
        private Rigidbody2D _rb;
        private Vector2 _targetPos;
        private float _speed = 4f;
        private float _changeTargetTimer;

        private Vector2 _currentVelocity; 
        private float _smoothTime = 1f;

        private float attackTimer;
        private float attackCooldown = 3f;

   
        private GameObject _portal1;
        private GameObject _portal2;
        private GameObject _laser;

        private GameObject _portalPrefab;
        private GameObject _laserPrefab;

        public BossFlyState(EnemyController enemy, GameObject portalPrefab, GameObject laserPrefab)
        {
            _enemy = enemy;
            _rb = enemy.GetComponent<Rigidbody2D>();
            _portalPrefab = portalPrefab;
            _laserPrefab = laserPrefab;
        }

        public void OnEnter()
        {
            _rb.gravityScale = 0;
            _rb.linearVelocity = Vector2.zero;
            SetNewRandomTarget();
        }

        public void Update()
        {
            _changeTargetTimer -= Time.deltaTime;
            attackTimer -= Time.deltaTime;

            if (Vector2.Distance(_enemy.transform.position, _targetPos) < 0.5f || _changeTargetTimer <= 0)
            {
                SetNewRandomTarget();
            }

            if (attackTimer <= 0f && !_enemy.IsPerformingAttack())
                {
                _enemy.StartCoroutine(LaserWhileFlying());
                attackTimer = attackCooldown + Random.Range(0f, 0.5f);
            }
        }

        public void FixedUpdate()
        {
          
            _rb.position = Vector2.SmoothDamp(
                _rb.position,
                _targetPos,
                ref _currentVelocity,
                _smoothTime,
                _speed,
                Time.fixedDeltaTime
            );
        }

        private IEnumerator LaserWhileFlying()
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

        private void SetNewRandomTarget()
        {
            float minX = _enemy.GetMinX();
            float maxX = _enemy.GetMaxX();
            float minY = _enemy.GetMinY();
            float maxY = _enemy.GetMaxY();

            Vector2 newPos = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));

           
            if (Vector2.Distance(_enemy.transform.position, newPos) < 3f)
            {
                newPos += new Vector2(2f, 2f);
            }

            _targetPos = newPos;

            _changeTargetTimer = Random.Range(2f, 4f);
        }

        public void OnExit() { }
    }

}

