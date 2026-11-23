using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle2 : PaddleMovement
{
    private Vector2 moveInput;

    public void OnP2Move(InputValue value)
    {
        Debug.Log("P2 Move Input: " + value.Get<Vector2>());
        moveInput = value.Get<Vector2>();
    }

    protected override Vector2 GetMoveInput()
    {
        return moveInput;
    }
}
