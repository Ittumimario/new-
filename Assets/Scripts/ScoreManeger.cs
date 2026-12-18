using UnityEngine;
using TMPro;
public class ScoreManeger : MonoBehaviour
{
    
    [SerializeField] private TextMeshProUGUI scoreText;

    private float score;

    private float bairitu = 1.0f;
    public static ScoreManeger Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // 既にいるなら、後から来た方を消す
            Destroy(gameObject);
            return;
        }

        Instance = this;
        scoreText.GetComponent<TextMeshProUGUI>().text = "0";
    }

    void Start()
    {
        
    }

    // Update is called once per frame
   

    public void AddScore()
    {
        score = score + 100 * bairitu;
        Debug.Log("スコア" + score);
        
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