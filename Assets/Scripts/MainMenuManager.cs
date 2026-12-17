using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "SampleScene";

    [Header("Panels")]
    [SerializeField] private GameObject howToPlayPanel;

    private void Start()
    {
        Time.timeScale = 1f;
        howToPlayPanel.SetActive(false);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void ToggleHowToPlay(bool show)
    {
        howToPlayPanel.SetActive(show);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}