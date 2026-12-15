using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndUI : MonoBehaviour
{
    public static GameEndUI Instance { get; private set; }

    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;

    private void Awake()
    {
        Instance = this;
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (defeatPanel != null) defeatPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ShowVictory()
    {
        if (victoryPanel == null) return;
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowDefeat()
    {
        if (defeatPanel == null) return;
        defeatPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}