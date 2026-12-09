
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class DeathScene : MonoBehaviour
{
    [Header("Configurações")]
    [SerializeField] private string nomeMenu = "MenuPrincipal";
    [SerializeField] private float tempoDeTransicao = 2f;

    [Header("Interface")]
    [SerializeField] private GameObject textoEnter;

    private bool podeContinuar;

    private void Start()
    {
        Time.timeScale = 1f;

        if (textoEnter != null)
            textoEnter.SetActive(false);

        StartCoroutine(AguardarTransicao());
    }

    private IEnumerator AguardarTransicao()
    {
        yield return new WaitForSeconds(tempoDeTransicao);

        if (textoEnter != null)
            textoEnter.SetActive(true);

        podeContinuar = true;
    }

    private void Update()
    {
        if (!podeContinuar)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.enterKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(nomeMenu);
        }
    }
}
