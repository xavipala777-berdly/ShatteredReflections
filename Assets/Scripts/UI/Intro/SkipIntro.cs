using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


namespace SR_MXM
{
    public class SkipIntro : MonoBehaviour
    {
        [SerializeField] private InputActionReference _skip;
        [SerializeField] private GameObject _breakdown;

        private void Awake()
        {
            _skip.action.started += Acelerar;

        }


        async private void Acelerar(InputAction.CallbackContext context)
        {
            _breakdown.SetActive(true);
            await Awaitable.WaitForSecondsAsync(1f);
            SceneManager.LoadScene("Menu");
        }

    }
}
