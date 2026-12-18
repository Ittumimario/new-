using UnityEngine;

public class Line : MonoBehaviour
{
    [SerializeField] private GameObject LineStartPoint;
    [SerializeField] private GameObject LineEndPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LineRenderer renderer = gameObject.GetComponent<LineRenderer>();
        // 線の幅
        renderer.SetWidth(1.0f, 1.0f);
        // 頂点の数
        renderer.SetVertexCount(2);
        // 頂点を設定
        renderer.SetPosition(0, LineStartPoint.transform.position);
        renderer.SetPosition(1, LineEndPoint.transform.position);;
        this.gameObject.AddComponent<BoxCollider2D>();
        this.gameObject.AddComponent<BoxCollider2D>().isTrigger = true;
        this.gameObject.tag = "CheckPoint";
    }

    // Update is called once per frame
    
}
