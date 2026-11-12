
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject[] panels;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject mainMenuPanel;

    [Header("Settings")]
    [Tooltip("Jedyne miejsce z nazwą sceny menu - przyciski powrotu używają LoadMainMenu()")]
    [SerializeField] private string menuSceneName = "MainMenu";

    private bool isPaused = false;

    private void Start()
    {
        // Po załadowaniu sceny ustawiamy odpowiednie UI
        if (SceneManager.GetActiveScene().name == menuSceneName)
        {
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(true);

            if (pausePanel != null)
                pausePanel.SetActive(false);
        }
        else
        {
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(false);

            if (pausePanel != null)
                pausePanel.SetActive(false);
        }

        isPaused = false;
        Time.timeScale = 1f;
    }

    public void ShowPanel(GameObject panelToShow)
    {
        foreach (GameObject panel in panels)
        {
            if (panel != null)
                panel.SetActive(false);
        }

        if (panelToShow != null)
            panelToShow.SetActive(true);
    }

    public void PauseGame()
    {
        if (pausePanel == null) return;

        isPaused = true;
        Time.timeScale = 0f;
        ShowPanel(pausePanel);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // Escape działa tylko w scenie gry
            if (SceneManager.GetActiveScene().name == menuSceneName)
                return;

            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void LoadMainMenu()
    {
        LoadSceneByName(menuSceneName);
    }

    public void LoadSceneByName(string sceneName)
    {
        // Literówka w Inspectorze lub zmiana nazwy sceny - czytelny błąd zamiast cichej awarii
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"[UIManager] Nie można załadować sceny \"{sceneName}\" - brak w Build Settings lub zła nazwa.", this);
            return;
        }

        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(sceneName);
    }

    public void LoadSceneByIndex(int sceneIndex)
    {
        if (sceneIndex < 0 || sceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError($"[UIManager] Brak sceny o indeksie {sceneIndex} w Build Settings.", this);
            return;
        }

        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(sceneIndex);
    }
}
