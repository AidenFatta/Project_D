using TMPro;
using System;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour, IInteractable
{
    public EnemyData enemyData;
    public TMP_Text nameText;
    public Sprite enemySprite;
    public float health, attack, defense;
    public bool isActive;

    private bool isPaused = false;
    private PlayerController playerController;
    private InteractionDetector interactionDetector;

    public bool canInteract()
    {
        return !isActive;
    }

    public void Interact()
    {
        if (enemyData == null)
        {
            return;
        } 
        else
        {
            health = enemyData.health;
            attack = enemyData.attack;
            defense = enemyData.defense;
            isActive = true;
            GameManager.Instance.StartBattle(this);
        }
    }
}
