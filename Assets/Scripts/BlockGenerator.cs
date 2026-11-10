using UnityEngine;

public class BlockGenerator : MonoBehaviour
{
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private BlockType blockType;

    public void BlockGen(int num, Transform dropPoint)
    {
        
        // 配列の縦と横の大きさを取得
        int height = blockType.GetBlockShape(num).GetLength(1);
        int width = blockType.GetBlockShape(num).GetLength(2);

        // ブロック1個分の大きさ
        float blockWidth =
            blockPrefab.GetComponent<Renderer>().bounds.size.x;

        float blockHeight =
            blockPrefab.GetComponent<Renderer>().bounds.size.y;

        // 配列を左上から順番に調べる
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // 配列の値が1なら生成
                if (blockType.GetBlockShape(num)[y, x] == 1)
                {
                    Vector3 position = dropPoint.position;

                    position.x += x * blockWidth;
                    position.y -= y * blockHeight;

                    Instantiate(
                        blockPrefab,
                        position,
                        Quaternion.identity,
                        dropPoint
                    );
                }
            }
        }
    }
}