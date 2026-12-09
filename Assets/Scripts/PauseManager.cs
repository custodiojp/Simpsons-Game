
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Interface")]
    [SerializeField] private GameObject pausePanel;

    [Header("Cenas")]
    [SerializeField] private string nomeMenu = "MenuPrincipal";

    private bool isPaused;

    private void Start()
    {
        Time.timeScale = 1f;

        isPaused = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    
private void Update()
{
    if (Keyboard.current == null)
    {
        Debug.LogWarning("Teclado não detectado!");
        return;
    }

    if (Keyboard.current.escapeKey.wasPressedThisFrame)
    {
        Debug.Log("ESC FOI PRESSIONADO!");

        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }
}


    public void PauseGame()
    {
        isPaused = true;

        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(nomeMenu);
    }
}
