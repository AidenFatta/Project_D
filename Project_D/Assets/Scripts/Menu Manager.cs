using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.Runtime.CompilerServices;

public class MenuManager : MonoBehaviour
{
    private GameObject mainMenu;
    private GameObject creditsMenu;
    private GameObject pauseMenu;

    private GameObject battleMenu;
    public TextMeshProUGUI playerLevelText, healthText, mpText, goldText, battleText;

    private int playerHealth;

    private PlayerController playerController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainMenu = GameObject.FindGameObjectWithTag("MainMenuPanel");
        creditsMenu = GameObject.FindGameObjectWithTag("CreditPanel");
        pauseMenu = GameObject.FindGameObjectWithTag("PauseMenuPanel");
        battleMenu = GameObject.FindGameObjectWithTag("BattlePanel");

        if (creditsMenu != null) creditsMenu.SetActive(false);
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (battleMenu != null) battleMenu.SetActive(false);
    }

    private void Awake()
    {
        playerController = FindAnyObjectByType<PlayerController>();
    }

    private void OnEnable()
    {
        playerController.onPause += TogglePause;
        GameManager.Instance.onBattleStart += StartBattleMenu;
        GameManager.Instance.playerDamageTaken += UpdatePlayerHealth;
        GameManager.Instance.enemyDamageTaken += ReportEnemyDamage;
    }

    private void OnDisable()
    {
        playerController.onPause -= TogglePause;
        GameManager.Instance.onBattleStart -= StartBattleMenu;
        GameManager.Instance.playerDamageTaken -= UpdatePlayerHealth;
        GameManager.Instance.enemyDamageTaken -= ReportEnemyDamage;
    }

    private void TogglePause()
    {
        if (playerController.isPaused)
        {
            OnPauseClick();
        }
        else if(!playerController.isPaused)
        {
            OnResumeClick();
        }
    }

    private void StartBattleMenu(int playerLevel, int health, int mp, int attack, int defense, int gold)
    {
        playerHealth = health; // Store the player's health for later updates
        battleMenu.SetActive(true);
        playerLevelText.text = $"{playerLevel}";
        healthText.text = $"{playerHealth}";
        mpText.text = $"{mp}";
        goldText.text = $"{gold}";
    }

    private void EndBattleMenu()
    {
        battleMenu.SetActive(false);
    }

    private void UpdatePlayerHealth(int damage)
    {
        playerHealth -= damage;
        healthText.text = $"{playerHealth}";
    }

    private void ReportEnemyDamage(int damage)
    {
        battleText.text = $"Enemy took {damage} damage!";
    }

    public void OnStartClick()
    {
        SceneManager.LoadScene("Game Scene");
    }

    public void OnCreditsClick()
    {
        if (mainMenu != null) mainMenu.SetActive(false);
        if (creditsMenu != null) creditsMenu.SetActive(true);
    }

    public void OnCreditsBackClick()
    {
        if (mainMenu != null) mainMenu.SetActive(true);
        if (creditsMenu != null) creditsMenu.SetActive(false);
    }

    public void OnPauseClick()
    {
        if (pauseMenu != null) pauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnResumeClick()
    {
        if (pauseMenu != null) pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OnMainMenuClick()
    {
        SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1f;
    }

    public void OnQuitClick()
    {
        Application.Quit();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
