using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class MenuManager : MonoBehaviour
{
    private GameObject mainMenu;
    private GameObject creditsMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainMenu = GameObject.FindGameObjectWithTag("MainMenuPanel");
        creditsMenu = GameObject.FindGameObjectWithTag("CreditPanel");

        if (creditsMenu != null) creditsMenu.SetActive(false);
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
    public void OnQuitClick()
    {
        Application.Quit();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
