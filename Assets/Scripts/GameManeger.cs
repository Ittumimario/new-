using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManeger : MonoBehaviour
{
    [SerializeField] private Life life;
    public ObjectState objectState;
    public static GameManeger Instance { get; private set; }
    
    private GameObject beemprefub;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // 既にいるなら、後から来た方を消す
            Destroy(gameObject);
            return;
        }

        Instance = this;
        objectState = new ObjectState();
        DontDestroyOnLoad(gameObject);
        objectState.objectState = ObjectState.State.none;
        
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
