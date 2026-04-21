using System.Collections;
using UnityEngine;

namespace SR_MXM
{

    public class DialogHolder : MonoBehaviour
    {

        private void OnEnable()
        {

            StartCoroutine(dialogueSequence());   
        }

        private IEnumerator dialogueSequence()
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                Deactivate();
                transform.GetChild(i).gameObject.SetActive(true);
                yield return new WaitUntil(() => transform.GetChild(i).GetComponent<DialogLine>().finished);
            }
            gameObject.SetActive(false);
        }

        private void Deactivate()
        {
            for(int i = 0;i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(false);

            }
        }

    }


}
