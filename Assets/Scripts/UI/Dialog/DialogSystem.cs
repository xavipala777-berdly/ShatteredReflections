using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace SR_MXM
{
    public class DialogSystem : MonoBehaviour
    {
        public bool finished { get; protected set; }
        protected bool nextLineTriggered;

        protected IEnumerator WriteText(string input, TextMeshProUGUI textHolder, Color textColor, float delay)
        {
            finished = false;
            textHolder.color = textColor;
            textHolder.text = ""; 

            for (int i = 0; i < input.Length; i++)
            {
                textHolder.text += input[i];
                yield return new WaitForSeconds(delay);
            }
            
        }
    }



}

