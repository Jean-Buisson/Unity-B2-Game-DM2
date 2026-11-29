using UnityEngine;

public class HP : MonoBehaviour
{
    private UIManager UIManager;
    public int hp = 2;
    
    public bool isPlayer = false;
    public int maxHp = 2;
    public AudioClip hitSound = null;
    private AudioSource audioSource = null;
    public void TakeDamage(int damage)
    {
        hp -= damage;

        if (hp <= 0)
        {
            if (isPlayer)
            {
                audioSource.PlayOneShot(hitSound);
            }
            else
            {
                if (hp == 0)
                Destroy(gameObject);
            }


        }
    }
}
