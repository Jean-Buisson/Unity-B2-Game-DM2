using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    InputAction moveAction;
    InputAction runAction;
    public float moveSpeed = 1.0f;
    public float speed = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        runAction = InputSystem.actions.FindAction("Sprint");
    }
    // Update is called once per frame
    void Update()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        Vector2 input = new Vector3();
        //GetComponent<Rigidbody2D>().AddForce(moveValue * moveSpeed * Time.deltaTime);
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
        Rigidbody2D.MovePosition(Rigidbody.position + input * (speed * Time.fixedDeltaTime));

        //movevalue.x, movevalue.y
    }
}
