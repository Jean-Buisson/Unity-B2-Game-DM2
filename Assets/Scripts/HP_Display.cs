using UnityEngine;

public class HP_Display : MonoBehaviour
{
    public int Heart_Index;
    public GameObject Player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.GetComponent<HP>().hp == Heart_Index)
        {
            Destroy(gameObject);
        }
    }
}
