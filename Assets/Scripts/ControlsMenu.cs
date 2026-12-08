
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ControlsMenu : MonoBehaviour
{
    [SerializeField] private string nomeMenu = "MenuPrincipal";

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(nomeMenu);
        }
    }
}
