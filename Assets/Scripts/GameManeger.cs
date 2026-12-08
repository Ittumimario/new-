using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManeger : MonoBehaviour
{
    [SerializeField] private Life life;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (life.getHp() == 0)
        {
            SceneManager.LoadScene("リザルト");
        }
    }
}
