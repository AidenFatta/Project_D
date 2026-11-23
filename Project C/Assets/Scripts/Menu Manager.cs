using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class MenuManager : MonoBehaviour
{
    private GameObject mainMenu;
    private GameObject creditsMenu;
    private GameObject gameOverMenu;
    private GameObject gameWinMenu;
    private GameObject gameHUD;

    private int lifeCount = 3;
    public TextMeshProUGUI playerLivesText;

    public static event Action onGameOver;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainMenu = GameObject.FindGameObjectWithTag("MainMenuCanvas");
        creditsMenu = GameObject.FindGameObjectWithTag("CreditsCanvas");
        gameOverMenu = GameObject.FindGameObjectWithTag("GameOverCanvas");
        gameWinMenu = GameObject.FindGameObjectWithTag("GameWinCanvas");
        gameHUD = GameObject.FindGameObjectWithTag("HUDCanvas");

        if(mainMenu != null) mainMenu.SetActive(true);
        if(creditsMenu != null) creditsMenu.SetActive(false);
        if(gameHUD != null) gameHUD.SetActive(true);
        if(gameOverMenu != null) gameOverMenu.SetActive(false);
        if(gameWinMenu != null) gameWinMenu.SetActive(false);
    }

    private void OnEnable()
    {
        BallMovement.onGoalHit += subtractLife;
        BrickManager.onGameWin += ShowGameWinMenu;
    }

    private void OnDisable()
    {
        BallMovement.onGoalHit -= subtractLife;
        BrickManager.onGameWin -= ShowGameWinMenu;
    }

    //Button functions
    public void OnStartGameClick()
    {
        SceneManager.LoadScene("Game Scene"); 
    }

    public void OnMainMenuClick()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void OnCreditsClick()
    {
        if(mainMenu != null) mainMenu.SetActive(false);
        if(creditsMenu != null) creditsMenu.SetActive(true);
    }

    public void OnCreditsBackClick()
    {
        if(mainMenu != null) mainMenu.SetActive(true);
        if(creditsMenu != null) creditsMenu.SetActive(false);
    }

    public void OnQuitClick()
    {
        Application.Quit();
    }

    private void subtractLife()
    {
        lifeCount--;
        if (playerLivesText != null) playerLivesText.text = $"{lifeCount}";
        if (lifeCount <= 0)
        {
            if(gameOverMenu != null) gameOverMenu.SetActive(true);
            if(gameHUD != null) gameHUD.SetActive(false);
            onGameOver?.Invoke();
        }
    }

    private void ShowGameWinMenu()
    {
        if(gameWinMenu != null) gameWinMenu.SetActive(true);
        if(gameHUD != null) gameHUD.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
