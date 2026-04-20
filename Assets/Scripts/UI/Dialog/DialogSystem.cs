using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace SR_MXM
{
    public class DialogSystem : MonoBehaviour
    {
        public bool finished { get; private set; }

        protected IEnumerator WriteText(string input, TextMeshProUGUI textHolder, Color textColor, float delay, float delayBetweenLines)
        {
            


            for (int i = 0; i < input.Length; i++)
            {
                textHolder.text += input[i];
                //play SONIDO XAVI U, en el video sale el audiomanager
                yield return new WaitForSeconds(delay);
            }
            yield return new WaitForSeconds(delayBetweenLines);
            finished = true;
        }
    }

    

}

