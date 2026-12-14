using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager I;

    [Header("Coins")]
    public int coins = 100;
    public TextMeshProUGUI coinsText;

    [Header("End Game UI")]
    public GameObject endGamePanel;
    public TextMeshProUGUI endGameText;

    private bool gameOver = false;

    void Awake()
    {
        if (I == null) I = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 1f;
        UpdateUI();

        if (endGamePanel != null)
            endGamePanel.SetActive(false);
    }

    public bool SpendCoins(int amount)
    {
        if (gameOver) return false;

        if (coins < amount) return false;
        coins -= amount;
        UpdateUI();
        return true;
    }

    public void AddCoins(int amount)
    {
        if (gameOver) return;
        coins += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (coinsText != null)
            coinsText.text = coins.ToString();
    }

    // 🔥 UPDATED: Dogs win → go to next level
    public void OnCatBaseDestroyed()
    {
        LoadNextLevel();
    }

    // Cats win → normal game over
    public void OnDogBaseDestroyed()
    {
        GameOver(false);
    }

    void LoadNextLevel()
    {
        if (gameOver) return;

        Time.timeScale = 1f;

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            GameOver(true); // last level → final win
        }
    }

    void GameOver(bool dogsWin)
    {
        if (gameOver) return;
        gameOver = true;

        Time.timeScale = 0f;

        if (endGamePanel != null)
            endGamePanel.SetActive(true);

        if (endGameText != null)
            endGameText.text = dogsWin ? "DOGS WIN!" : "CATS WIN!";

        Debug.Log(dogsWin ? "DOGS WIN!" : "CATS WIN!");
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}