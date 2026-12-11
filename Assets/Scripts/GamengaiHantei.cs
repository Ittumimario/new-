using UnityEngine;

public class GamengaiHantei : MonoBehaviour
{
    [SerializeField] public ScoreManeger scoreManeger;
    private float score;

    [SerializeField]private GameObject life;
    private Life HP;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = scoreManeger.GetScore();
        HP = life.GetComponent<Life>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.tag == "ParentBlock" || collision.tag == "Grand")
        {
            Destroy(collision.gameObject);
            Debug.Log("画面外に落ちました");
            scoreManeger.DecreaseScore();
            scoreManeger.DisplayScore();
            HP.damage(10);
            HP.DisplayHp();
        }
       

    }
}
