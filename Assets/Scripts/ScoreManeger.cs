using UnityEngine;
using TMPro;
public class ScoreManeger : MonoBehaviour
{
    
    [SerializeField] private TextMeshProUGUI scoreText;

    private int score;

    private float bairitu = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.GetComponent<TextMeshProUGUI>().text = "0 M";
    }

    // Update is called once per frame
   

    public void UpdateScore(GameObject MaxObject)
    {
        
        scoreText.GetComponent<TextMeshProUGUI>().text = (score +100 * bairitu ) .ToString();
        
    }

    public float GetBairitu()
    {
        return this.bairitu;
    }

    public void SetBairitu(float bairitu)
    {
        this.bairitu = bairitu;
    }
}
//(MaxObject.transform.position.y * -1).