using UnityEngine;

public class EnemyPushbox : MonoBehaviour
{
    public GameObject parent { get; private set; }

    private void Awake()
    {
        parent = GetComponentInParent<GameObject>();
    }

}
