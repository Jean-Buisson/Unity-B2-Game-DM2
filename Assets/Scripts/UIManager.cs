using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int score;
    public Image playerHealth = null;
    [SerializeField] TMP_Text scoreText;
    public void SetPlayerHealth(float ratio)
    {
        playerHealth.fillAmount = ratio;
    }
    public void AddScore(int AddedScore)
    {
        score += AddedScore;
        scoreText.SetText(""+score);
    }

}
