using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BlockType:MonoBehaviour
{   private int[,] block00 = new int[4, 4]
    {
        { 0, 0, 0, 0 },
        { 0, 0, 0, 0 },
        { 0, 0, 0, 0 },
        { 0, 0, 0, 0 }
    };
    
    private int[,] block01 = new int[4, 4]
    {
        { 0, 0, 0, 0 },
        { 0, 0, 0, 0 },
        { 0, 0, 1, 1 },
        { 0, 1, 1, 0 }
    };

    private int[,] block02 = new int[4, 4]
    {
        {0,0,0,0},
        {0,0,0,0},
        {0,1,1,0},
        {0,1,1,0}
    };
    private int[,] block03 = new int[4, 4]
    {
        {1,0,0,0},
        {1,0,0,0},
        {1,0,0,0},
        {1,0,0,0}
    };
    private int[,] block04= new int[4, 4]
    {
        {0,0,0,0},
        {0,0,0,0},
        {0,1,1,0},
        {0,0,1,0}
    };
    private int[,] block05= new int[5, 5]
    {
        {0,0,0,0,0 },
        {0,0,0,0,0},
        {0,1,1,0,0},
        {0,0,1,0,0},
        {0,1,1,0,0}
        
    };
    private int[,] block06= new int[5, 5]
    {
        {0,0,0,0,0 },
        {0,0,0,0,0},
        {0,1,1,0,0},
        {0,1,1,1,1},
        {0,1,1,1,1}
        
    };
    private int[,] block07= new int[5, 5]
    {
        {1,0,0,0,1 },
        {0,1,0,1,0},
        {0,0,1,0,0},
        {0,1,0,1,0},
        {1,0,0,0,1}
        
    };
    public int[,] GetBlockShape(int num)
    {
        if (num == 1)
        {
            return this.block01;
        }else if (num == 2)
        {
            return this.block02;
        }else if (num == 3)
        {
            return this.block03;
        }else if (num == 4)
        {
            return this.block04;
        }else if (num == 5)
        {
            return this.block05;
        }else if (num == 6)
        {
            return this.block06;
        }else if (num == 7)
        {
            return this.block07;
        }


        return this.block00;
    }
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




