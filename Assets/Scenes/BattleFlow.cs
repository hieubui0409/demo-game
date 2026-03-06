using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleFlow : MonoBehaviour
{
    public GameObject gameOverUI;

    public GameObject gameWinUI;

    public PlayerHealth playerHealth;

    public GameObject bgMusic;
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    void Start()
    {
        gameOverUI.SetActive(false);

        gameWinUI.SetActive(false);

        playerHealth.onDead += OnGameOver;
    }

    void Update()
    {
        if (EnemyHealth.LivingEnemyCount <= 0)
        {
            OnGameWin();
        }
    }

    void OnGameOver()
    {
        gameOverUI.SetActive(true);

        bgMusic.SetActive(false);
    }

    void OnGameWin()
    {
        gameWinUI.SetActive(true);

        bgMusic.SetActive(false);

        playerHealth.gameObject.SetActive(false);
    }
    
}