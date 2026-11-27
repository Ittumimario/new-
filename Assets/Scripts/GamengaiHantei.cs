using UnityEngine;

public class GamengaiHantei : MonoBehaviour
{
    [SerializeField] public ScoreManeger scoreManeger;
    private float score;

    private Life life;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = scoreManeger.GetScore();
        life = GameObject.Find("Life").GetComponent<Life>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.transform.parent.transform.parent.tag == "Grand")
        {
            Destroy(collision.gameObject);
            Debug.Log("画面外に落ちました");
            scoreManeger.DecreaseScore();
            scoreManeger.DisplayScore();
            life.damage(10);
            life.DisplayHp();
        }
       

    }
}
