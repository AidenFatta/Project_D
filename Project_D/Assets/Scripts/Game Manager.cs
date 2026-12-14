using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int playerLevel =1, health = 30, mp = 15, attack = 2, defense = 1, gold = 847;
    private bool actable = true;

    private EnemyBehavior currentEnemy;

    public event Action<int, int, int, int, int, int> onBattleStart;
    public event Action<int> playerDamageTaken;
    public event Action<int> enemyDamageTaken;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        
        Instance = this;       
    }

    public void StartBattle(EnemyBehavior enemy)
    {
        currentEnemy = enemy;
        onBattleStart?.Invoke(playerLevel, health, mp, attack, defense, gold);
    }

    public void AttackEnemy()
    {
        if (currentEnemy == null)
            return;

        int damage = (int)Math.Max(1, UnityEngine.Random.Range(attack - 1, attack + 1) - currentEnemy.defense);
        currentEnemy.health -= damage;
        playerDamageTaken?.Invoke(damage);

        if (currentEnemy.health <= 0)
        {
            WinBattle();
            return;
        }
        
        actable = false;
        EnemyAttack();
    }

    private void EnemyAttack()
    {
        if (currentEnemy == null)
            return;

        int damage = (int)Math.Max(1, UnityEngine.Random.Range(currentEnemy.attack - 1, currentEnemy.attack + 1) - defense);
        health -= damage;

        enemyDamageTaken?.Invoke(damage);
        if (health <= 0)
        {
            LoseBattle();
        }

        actable = true;
    }

    public void PlayerFlee()
    {
        SceneManager.LoadScene("Game Scene");
    }

    private void WinBattle()
    {
        SceneManager.LoadScene("Main Menu");
    }

    private void LoseBattle()
    {
        SceneManager.LoadScene("Main Menu");
    }
}




