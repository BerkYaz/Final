using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public PlayerController player;
    public BossController boss;
    public Slider playerHealthBar;
    public Slider bossHealthBar;
    public GameObject endGamePanel;
    public TMP_Text resultText;

    bool gameEnded;

    void Start()
    {
        if (player != null && playerHealthBar != null)
        {
            playerHealthBar.maxValue = player.maxHealth;
            playerHealthBar.value = player.maxHealth;
        }

        if (boss != null && bossHealthBar != null)
        {
            bossHealthBar.maxValue = boss.maxHealth;
            bossHealthBar.value = boss.maxHealth;
        }

        if (endGamePanel != null)
        {
            endGamePanel.SetActive(false);
        }
    }

    void Update()
    {
        if (player != null && playerHealthBar != null)
            playerHealthBar.value = player.currentHealth;

        if (boss != null && bossHealthBar != null)
            bossHealthBar.value = boss.currentHealth;

        if (!gameEnded)
        {
            if (player != null && player.isDead)
            {
                gameEnded = true;
                Invoke("ShowLose", 1.2f);
            }
            else if (boss != null && boss.isDead && GameObject.FindGameObjectsWithTag("Minion").Length == 0)
            {
                gameEnded = true;
                Invoke("ShowWin", 1.2f);
            }
        }
    }

    void ShowWin()
    {
        resultText.text = "YOU WIN";
        endGamePanel.SetActive(true);
    }

    void ShowLose()
    {
        resultText.text = "YOU LOSE";
        endGamePanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}