using UnityEngine;

public struct BlockShapeDate
{
    public int[,] Cells;
    
}
public class BlockType : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public BlockShapeDate[] blockShapes = new BlockShapeDate[5];
    void Start()
    {
        blockShapes[0].Cells = new int[3, 3]
        {
            { 0, 0, 0 },
            { 0, 1, 1 },
            { 1, 1, 0 }
        };
        blockShapes[1].Cells = new int[3, 3]
        {
            { 0,0,0 },
            { 0,1,1 },
            { 0,1,1 }
        };
        blockShapes[2].Cells = new int[3, 3]
        {
            { 0,0,0 },
            { 0,0,1 },
            { 1,1,1 }
        };
        blockShapes[3].Cells = new int[3, 3]
        {
            { 0,1,0 },
            { 1,1,1 },
            { 0,1,0 }
        };
        blockShapes[4].Cells = new int[4, 3]
        {
            { 0,1,0 },
            { 0,1,0 },
            { 0,1,0 },
            { 0,1,0 }
        };
    }

    
}
