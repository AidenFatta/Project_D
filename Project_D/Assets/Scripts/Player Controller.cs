using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    private float moveSpeed = 5f;
    private Vector2 moveInput;
    private Rigidbody2D rb;

    public bool isPaused = false;
    public bool isFighting = false;
    public event Action onPause;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        GameManager.Instance.onBattleStart += ToggleBattle; 
    }

    private void OnDisable()
    {
        GameManager.Instance.onBattleStart -= ToggleBattle; 
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (isPaused || isFighting)
        {
            moveInput = Vector2.zero;
            return;
        }

        if (context.performed)
        {
            moveInput = context.ReadValue<Vector2>();
        }
        else if (context.canceled)
        {
            moveInput = Vector2.zero;
        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed && !isPaused)
        {
            isPaused = true;
            onPause?.Invoke();
        }
        else if (context.performed && isPaused)
        {
            isPaused = false;
            onPause?.Invoke();
        }
    }

    private void ToggleBattle(int playerLevel, int health, int mp, int attack, int defense, int gold)
    {
        if (!isFighting)
        {
            isFighting = true;
            moveInput = Vector2.zero; 
        }
        else
        {
            isFighting = false;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, moveInput.y * moveSpeed);
    }
}
