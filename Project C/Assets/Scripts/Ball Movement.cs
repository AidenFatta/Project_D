using System;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private BrickManager brickManager;
    private int playerHit = 0;

    private Vector2 direction;
    private float speed = 3f;
    private float maxSpeed = 6f;

    private bool movable = true;

    public static event Action onGoalHit;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movable = true;
        rb = GetComponent<Rigidbody2D>();
        brickManager = FindAnyObjectByType<BrickManager>();
        direction = new Vector2(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-0.2f, 0.2f)).normalized;
    }
    private void OnEnable()
    {
        MenuManager.onGameOver += DisableMovement;
    }
    private void OnDisable()
    {
        MenuManager.onGameOver -= DisableMovement;
    }

    private void DisableMovement()
    {
        Debug.Log("Disabling ball movement");
        movable = false;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (movable)
        {
            rb.linearVelocity = direction * speed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle") || collision.gameObject.CompareTag("Paddle 2"))
        {
            Transform paddle = collision.transform;
            float offset = (transform.position.y - paddle.position.y) / (collision.collider.bounds.size.y * 0.5f);
            offset = Mathf.Clamp(offset, -1f, 1f);

            direction.x = -direction.x;
            direction.y = offset * 0.75f;
            direction.Normalize();

            speed = Mathf.Min(speed + 0.2f, maxSpeed);
            if (collision.gameObject.CompareTag("Paddle"))
            {
                playerHit = 1;
            }
            else if (collision.gameObject.CompareTag("Paddle 2"))
            {
                playerHit = 2;
            }
        }
        else if (collision.gameObject.CompareTag("Wall"))
        {
            direction.y = -direction.y;
        }
        else if (collision.gameObject.CompareTag("Goal"))
        {
            onGoalHit?.Invoke();
            transform.position = new Vector2(0, 0);
        }
        else if (collision.gameObject.CompareTag("Brick") || collision.gameObject.CompareTag("Brick_1") || collision.gameObject.CompareTag("Brick_2"))
        {
            direction.x = -direction.x;
            if (collision.gameObject.CompareTag("Brick") && playerHit >= 0)
            {
                brickManager.ReturnBrick(collision.gameObject);
            }
            else if (collision.gameObject.CompareTag("Brick_1") && playerHit == 1)
            {
                brickManager.ReturnBrick(collision.gameObject);
            }
            else if (collision.gameObject.CompareTag("Brick_2") && playerHit == 2)
            {
                brickManager.ReturnBrick(collision.gameObject);
            }            
        }
    }
}
