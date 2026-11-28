using TMPro.EditorUtilities;
using UnityEngine;

public class HP : MonoBehaviour
{
    public int hp = 2;
    private UIManager uimanager = null;
    public bool isPlayer = false;
    public int maxHp = 2;
    public AudioClip hitSound = null;
    private AudioSource audioSource = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void TakeDamage(int amount)
    {
        hp -= amount;

        if (hp <= 0)
        {
            if (isPlayer)
            {
                float healthRatio = hp / maxHp;
                uimanager.SetPlayerHealth(healthRatio);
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
