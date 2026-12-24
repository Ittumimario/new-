using UnityEngine;

public class Line : MonoBehaviour
{
    [SerializeField] private GameObject LineStartPoint;
    [SerializeField] private GameObject LineEndPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static Line Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // 既にいるなら、後から来た方を消す
            Destroy(gameObject);
            return;
        }
        Instance = this;
        LineRenderer renderer = gameObject.GetComponent<LineRenderer>();
        // 線の幅
        renderer.SetWidth(1.0f, 1.0f);
        // 頂点の数
        renderer.SetVertexCount(2);
        // 頂点を設定
        renderer.SetPosition(0, LineStartPoint.transform.position);
        renderer.SetPosition(1, LineEndPoint.transform.position);;
        renderer.textureMode = LineTextureMode.Tile;
        
        this.gameObject.AddComponent<BoxCollider2D>();
        this.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
        this.gameObject.tag = "CheckPoint";
    }

    private void Update()
    {
        
        
    }

    public GameObject GetLineStartPoint()
    {
        return this.LineStartPoint;   
    }

    public GameObject GetLineEndPoint()
    {
        return this.LineEndPoint;
    }

    public void SetLineStartPoint(GameObject lineStartPoint)
    {
        this.LineStartPoint = lineStartPoint;
    }
    public void SetLineEndPoint (GameObject lineEndPoint)
    {
        this.LineEndPoint = lineEndPoint;
    }

    public void DrowLine(GameObject LineStartPoint, GameObject LineEndPoint)
    {
        LineRenderer renderer = gameObject.GetComponent<LineRenderer>();
        // 線の幅
        renderer.SetWidth(1.0f, 1.0f);
        // 頂点の数
        renderer.SetVertexCount(2);
        // 頂点を設定
        
        renderer.SetPosition(0, LineStartPoint.transform.position);
        renderer.SetPosition(1, LineEndPoint.transform.position);;
        this.gameObject.tag = "CheckPoint";
    }

   
    // Update is called once per frame
    
}
