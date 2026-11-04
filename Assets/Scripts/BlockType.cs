using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BlockType
{
    public int[,,] BlockTypes =
    {
        {
            { 0,0,0,0 },
            { 0,0,1,1 },
            { 0,1,1,0 },
        },
        {
            {0,0,0,0},
            {0,1,1,0},
            {0,1,1,0}
        },
        {
            {0,1,0,0},
            {1,1,1,0},
            {0,1,0,0}
        },
        {
            {0,1,0,0},
            {1,1,0,0},
            {0,1,0,0}
        },
    };

}



/*
public struct ShapeStatus
{
    public int ShapeID;
    public int[,] blockShapes;
    public ShapeStatus(int shapeID, int[,] blockShapes)
    {
        this.ShapeID = shapeID;
        this.blockShapes = blockShapes;
    }
}
public class BlockType : ScriptableObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private ShapeStatus shapeStatus = new ShapeStatus(0, new int[,]
    {
        { 0, 0, 0 },
        { 0, 1, 1 },
        { 1, 1, 0 }}
    );
    
    
    
      
/*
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
    */




