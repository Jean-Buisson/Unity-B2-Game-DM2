using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    InputAction moveAction;
    InputAction runAction;
    InputAction shootAction;
    InputAction slashAction;
    public float moveSpeed = 1.0f;
    public float speed = 1.0f;

    public Rigidbody2D PlayerRB = null;
    //private Health playerHealth = null;
    public int damage = 1;
    [SerializeField] private GameObject shootUp;
    [SerializeField] private GameObject shootDown;
    [SerializeField] private GameObject shootLeft;
    [SerializeField] private GameObject shootRight;
    [SerializeField] private GameObject shootUpRight;
    [SerializeField] private GameObject shootUpLeft;
    [SerializeField] private GameObject shootDownRight;
    [SerializeField] private GameObject shootDownLeft;
    public Animator animator;
    private Vector2 lastMovement;
    private float shootCD;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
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
    public void MovementInput()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        Vector2 direction = new Vector3();
        if (moveValue.x > 0)
        {
            direction.x = 1;

        }
        if (moveValue.x < 0)
        {
            direction.x = -1;
        }
        if (moveValue.y > 0)
        {
            direction.y = 1;
        }
        if (moveValue.y < 0)
        {
            direction.y = -1;
        }
        if (animator != null)
        {
            if (direction != Vector2.zero)
            {
                animator.SetFloat("horizontal", direction.x);
                animator.SetFloat("vertical", direction.y);
                animator.SetBool("walk", true);

            }
            else
            {
                animator.SetBool("walk", false);
            }
        }

        PlayerRB.MovePosition(PlayerRB.position + direction * (speed * Time.fixedDeltaTime));
        if (direction != Vector2.zero)
        {
            lastMovement = direction;
        }
    }
    void SprintInput()
    {
        if (runAction.IsPressed())
        {
            speed = 6f;
        }
        else
        {
            speed = 4f;
        }
    }
    void ShootInput()
    {
        if (shootAction.IsPressed() && (shootCD <= 0))
        {
            if (lastMovement == new Vector2(0, -1))
                Instantiate(shootDown, GetComponent<Rigidbody2D>().position, Quaternion.identity);

            if (lastMovement == new Vector2(0, 1))
                Instantiate(shootUp, GetComponent<Rigidbody2D>().position, Quaternion.identity);

            if (lastMovement == new Vector2(1, 0))
                Instantiate(shootRight, GetComponent<Rigidbody2D>().position, Quaternion.identity);

            if (lastMovement == new Vector2(-1, 0))
                Instantiate(shootLeft, GetComponent<Rigidbody2D>().position, Quaternion.identity);

            if (lastMovement == new Vector2(1, 1))
                Instantiate(shootUpRight, GetComponent<Rigidbody2D>().position, Quaternion.identity);

            if (lastMovement == new Vector2(-1, 1))
                Instantiate(shootUpLeft, GetComponent<Rigidbody2D>().position, Quaternion.identity);

            if (lastMovement == new Vector2(1, -1))
                Instantiate(shootDownRight, GetComponent<Rigidbody2D>().position, Quaternion.identity);

            if (lastMovement == new Vector2(-1, -1))
                Instantiate(shootDownLeft, GetComponent<Rigidbody2D>().position, Quaternion.identity);
            shootCD = 1f;
        }
        shootCD -= Time.deltaTime;
    }
}