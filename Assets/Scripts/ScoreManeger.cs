using UnityEngine;
using TMPro;
public class ScoreManeger : MonoBehaviour
{
    
    [SerializeField] private TextMeshProUGUI scoreText;

    private float score;

    private float bairitu = 1.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.GetComponent<TextMeshProUGUI>().text = "0";
    }

    // Update is called once per frame
   

    public void AddScore()
    {
        score = score + 100 * bairitu;
       
        
    }

    public void DecreaseScore()
    {
        score = score - 100;
    }

    public void DisplayScore()
    {
        scoreText.GetComponent<TextMeshProUGUI>().text = ( score) .ToString();
    }
    public float GetScore()
    {
        return this.score;
    }

    public float SetScore(float score)
    {
        return this.score;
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