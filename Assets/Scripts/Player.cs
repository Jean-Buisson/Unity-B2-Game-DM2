using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    InputAction moveAction;
    InputAction runAction;
    InputAction shootAction;
    public float moveSpeed = 1.0f;
    public float speed = 1.0f;
    public Rigidbody2D PlayerRB = null;
    [SerializeField] private GameObject shoot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        runAction = InputSystem.actions.FindAction("Sprint");
        shootAction = InputSystem.actions.FindAction("Attack");
    }
    private void FixedUpdate()
    {
        MovementInput();
    }
    void Update()
    {
        SprintInput();
        ShootInput();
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
    void ShootInput()
    {
        if (shootAction.IsPressed())
        {
            Instantiate(shoot, GetComponent<Rigidbody2D>().position , Quaternion.identity);
        }
    }
}
