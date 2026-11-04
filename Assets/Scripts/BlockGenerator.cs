using UnityEngine;

public class BlockGenerator : MonoBehaviour
{
    private BlockType blockType;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public void BlockGen(int num)
    {
        blockType = new BlockType();
        int height = blockType.BlockTypes.GetLength(1);
        int width = blockType.BlockTypes.GetLength(2);

        
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                Debug.Log(blockType.BlockTypes[num, i, j]);

            }
        }

    }
}
