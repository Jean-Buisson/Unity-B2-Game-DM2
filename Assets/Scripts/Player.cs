using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    InputAction moveAction;
    InputAction runAction;
    public float moveSpeed = 1.0f;
    public float speed = 1.0f;
    public Rigidbody2D PlayerRB = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        runAction = InputSystem.actions.FindAction("Sprint");
    }
    private void FixedUpdate()
    {
        MovementInput();
    }
    void Update()
    {
        SprintInput();
    }
    void MovementInput()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        Vector2 input = new Vector3();
        if (moveValue.x > 0)
        {
            input.x = 1;
        }
        if (moveValue.x < 0)
        {
            input.x = -1;
        }
        if (moveValue.y > 0)
        {
            input.y = 1;
        }
        if (moveValue.y < 0)
        {
            input.y = -1;
        }
        Debug.Log(input);
        Debug.Log(PlayerRB.position);
        PlayerRB.MovePosition(PlayerRB.position + input * (speed * Time.fixedDeltaTime));

    }
    void SprintInput()
    {
        if (runAction.IsPressed())
        {
            speed = 2f;
        }
        else
        {
            speed = 1f;
        }
    }
}
