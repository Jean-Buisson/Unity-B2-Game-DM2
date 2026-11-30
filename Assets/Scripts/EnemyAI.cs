using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int damage = 1;
    public float speed = 1.0f;
    private Player player = null;
    private Rigidbody2D enemyrigidbody = null;
    private UIManager uimanager;

    private void Awake()

    {
        enemyrigidbody = GetComponent<Rigidbody2D>();

        //On cherche le joueur dans la scène 
        player = FindAnyObjectByType<Player>();
        uimanager = FindAnyObjectByType<UIManager>();
    }
    private void FixedUpdate()
    {
        Vector2 PlayerDirection = (player.transform.position - transform.position).normalized;
        //playerDirection.Normalize(); 

        enemyrigidbody.MovePosition(enemyrigidbody.position + PlayerDirection * (speed * Time.fixedDeltaTime));
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //On vérifie si on entre en collision anvec le joueur
        if (collision.gameObject == player.gameObject)
        {
            HP playerHealth = player.GetComponent<HP>();
            playerHealth.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (collision.gameObject.tag == "bullet")
        {
            uimanager.AddScore(1);
            Destroy(collision.gameObject);
            Destroy(gameObject);

        }
    }
}