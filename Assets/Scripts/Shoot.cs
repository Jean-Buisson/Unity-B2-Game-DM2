using UnityEngine;
using UnityEngine.Windows;

public class Shoot : MonoBehaviour
{
    private Vector2 input;
    public Rigidbody2D bulletRB ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bulletRB = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        bulletRB.MovePosition(bulletRB.position + input * (1 * Time.fixedDeltaTime));
    }
}
