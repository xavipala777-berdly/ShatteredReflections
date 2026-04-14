using SR_MXM;
using UnityEngine;


public class SmokePuff : MonoBehaviour
{

        public GameObject smokeQuadPrefab; 
        public float smokeInterval = 0.1f; //Tiempo entre cada cosa de humo
        private float timer;
        private PlayerMovement pjMov;

    void Start() {
        pjMov = GetComponent<PlayerMovement>(); 
    }

        void Update()
        {
            if (true)//MUY TEMPORAL
            {
                timer -= Time.deltaTime;
                if (timer <= 0)
                {
                    //Spawnear el humo en los pies
                    GameObject smoke = Instantiate(smokeQuadPrefab, transform.position, Quaternion.identity);
                    Destroy(smoke, 0.5f);
                    timer = smokeInterval;
                }
            }
        }
    
}
