using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Image playerHealth = null;
    public void SetPlayerHealth(float ratio)
    {
        playerHealth.fillAmount = ratio;
    }

}
