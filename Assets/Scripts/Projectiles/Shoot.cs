using UnityEngine;
using UnityEngine.Windows;

public class Shoot : MonoBehaviour
{
    public Vector2 input;
    private Rigidbody2D bulletRB;
    public GameObject Player;
    public int shootSpeed;
    private Enemy enemy = null;

    void Start()
    {
        bulletRB = GetComponent<Rigidbody2D>();
        //enemy = FindAnyObjectByType<Enemy>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        bulletRB.MovePosition(bulletRB.position + input * (shootSpeed * Time.fixedDeltaTime));
    }
    //private void OnCollisionEnter2D(Collision2D collision)
    //{
        //On vérifie si on entre en collision anvec le joueur
        //if (collision.gameObject == enemy.gameObject)
        //{
            //Si oui, onlui retire des point de vie
            // playerHealth = player.GetComponent<Health>();
            //playerHealth.TakeDamage(damage);
            //Puis on detruit l'ennemi
            //Destroy(this.gameObject);
        //}
    //}
}
