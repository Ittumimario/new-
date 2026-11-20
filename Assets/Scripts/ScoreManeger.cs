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
    }

    // Update is called once per frame
    void Update()
    {
        MaxObject = heightCheck.GetMaxObject();
        scoreText.GetComponent<TextMeshProUGUI>().text = (MaxObject.transform.position.y * -1).ToString();
    }
}
