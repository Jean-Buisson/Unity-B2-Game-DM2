using UnityEngine;
using UnityEngine.Windows;

public class Shoot : MonoBehaviour
{
    public Vector2 input;
    private Rigidbody2D bulletRB;
    public GameObject Player;

    void Start()
    {
        bulletRB = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        bulletRB.MovePosition(bulletRB.position + input * (1 * Time.fixedDeltaTime));
    }
}
