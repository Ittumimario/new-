using UnityEngine;
using System.Linq;

public class FindMaxPointBlock : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject MaxPointBlock;
    private GameObject[] GrandBlocks;
    private Vector3[] GrandBlockPositions;
    private float[] GrandBlockPositions_y;
    private GameObject MaxBlock;
    public static FindMaxPointBlock Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // 既にいるなら、後から来た方を消す
            Destroy(gameObject);
            return;
        }

        Instance = this;
        
    }

    private void Update()
    {
        //GrandBlocks = GameObject.FindGameObjectsWithTag("Grand");
        //Debug.Log("オブジェクトの数" + GrandBlocks.Length);
        //System.Array.IndexOf(GrandBlockPositions_y,GrandBlockPositions_y.Max());
        //GameObject MaxBlock = GetMaxBlock(out float topy);
        //Debug.Log("最高地点のオブジェクトの高さ : " +  MaxBlock.GetComponent<CompositeCollider2D>().bounds.max.y);
        
    }

    public GameObject GetMaxBlock(out float Topy)
    {
        GameObject MaxBlock = null;
        GrandBlocks = GameObject.FindGameObjectsWithTag("Grand");
        Topy = float.MinValue;
        foreach (GameObject obj in GrandBlocks)
        {
            if(obj.GetComponent<JadgeDroped>() == null) continue;
            float y = obj.GetComponent<CompositeCollider2D>().bounds.max.y;
            if (y > Topy )
            {
                Topy = y;
                MaxBlock = obj;
            }
        }
        
        return MaxBlock;
    }
    
}

