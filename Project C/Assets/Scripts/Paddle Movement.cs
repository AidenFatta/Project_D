using UnityEngine;

public abstract class PaddleMovement : MonoBehaviour
{
    private float speed = 5f;
    private float boundaryY = 3.5f;
    private Rigidbody2D rb;

    private bool movable = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movable = true;
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        MenuManager.onGameOver += DisableMovement;
        BrickManager.onGameWin += DisableMovement;
    }

    private void OnDisable()
    {
        MenuManager.onGameOver -= DisableMovement;
        BrickManager.onGameWin -= DisableMovement;
    }

    private void DisableMovement()
    {
        Debug.Log("Disabling paddle movement");
        movable = false;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector2 moveInput = GetMoveInput();
        if (movable)
        {
            float newY = transform.position.y + (moveInput.y * speed * Time.deltaTime);
            if (newY > boundaryY) newY = boundaryY;
            if (newY < -boundaryY) newY = -boundaryY;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }       
    }

    protected abstract Vector2 GetMoveInput();
}
