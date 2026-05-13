using UnityEngine;

namespace SR_MXM
{

    public class ParallaxBoss : MonoBehaviour
    {
        [SerializeField] private float speed = 0.2f;
        private Material mater;
        private Vector2 offset;

        [SerializeField] private GameObject[] children;

        void Start()
        {

            mater = GetComponent<Renderer>().material;
            offset = mater.mainTextureOffset;
        }

        void Update()
        {

            offset.x += speed * Time.deltaTime;
            mater.mainTextureOffset = offset;
        }

    }

}
