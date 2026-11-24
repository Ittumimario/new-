using UnityEngine;
using TMPro;
public class ScoreManeger : MonoBehaviour
{
    
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private HeightCheck heightCheck;

    private GameObject MaxObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.GetComponent<TextMeshProUGUI>().text = "0 M";
    }

    // Update is called once per frame
   

    public void Score(GameObject MaxObject)
    {
        scoreText.GetComponent<TextMeshProUGUI>().text = MaxObject.transform.position.y.ToString();
    }
}
//(MaxObject.transform.position.y * -1).