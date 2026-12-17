using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    [Header("HUD Texts")]
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private TMP_Text waveBannerText;

    [Header("Wave Banner Settings")]
    [SerializeField] private float waveStayDuration = 1.2f;
    [SerializeField] private float waveFadeDuration = 0.8f;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Dependencies")]
    [SerializeField] private PlayerController player;
    [SerializeField] private WaveManager waveManager;

    private Coroutine waveFadeRoutine;

    private void OnEnable()
    {
        GameManager.Instance.OnGameOver += ShowGameOverScreen;
        GameManager.Instance.OnGameWin += ShowVictoryScreen;

        player.OnCoinsChanged += UpdateCoins;
        waveManager.OnWaveChanged += ShowWaveBanner;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnGameOver -= ShowGameOverScreen;
        GameManager.Instance.OnGameWin -= ShowVictoryScreen;

        player.OnCoinsChanged -= UpdateCoins;
        waveManager.OnWaveChanged -= ShowWaveBanner;
    }

    private void Start()
    {
        gameOverPanel.SetActive(false);
        victoryPanel.SetActive(false);
        waveBannerText.alpha = 0f;
        coinsText.gameObject.SetActive(true);
        waveBannerText.gameObject.SetActive(true);

        UpdateCoins(player.coins);
    }

    private void UpdateCoins(int amount)
    {
        coinsText.text = $"Gold: {amount}";
    }

    private void ShowWaveBanner(int current, int total, string waveName)
    {
        waveBannerText.text = $"WAVE {current}";

        if (waveFadeRoutine != null) StopCoroutine(waveFadeRoutine);
        waveFadeRoutine = StartCoroutine(FadeWaveBanner());
    }

    private IEnumerator FadeWaveBanner()
    {
        waveBannerText.alpha = 1f;
        yield return new WaitForSeconds(waveStayDuration);

        float elapsed = 0f;
        while (elapsed < waveFadeDuration)
        {
            elapsed += Time.deltaTime;
            waveBannerText.alpha = Mathf.Lerp(1f, 0f, elapsed / waveFadeDuration);
            yield return null;
        }

        waveBannerText.alpha = 0f;
    }

    private void ShowGameOverScreen()
    {
        gameOverPanel.SetActive(true);
    }

    private void ShowVictoryScreen()
    {
        victoryPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}