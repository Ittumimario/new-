using UnityEngine;

public class BlockGenerator : MonoBehaviour
{
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private BlockType blockType;

    public void BlockGen(int num, Transform dropPoint)
    {
        GameObject parentBlock = new GameObject("ParentBlock");
        parentBlock.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        parentBlock.AddComponent<JadgeDroped>();
        parentBlock.AddComponent<MoveBlock>();
        parentBlock.AddComponent<Block>();
        parentBlock.AddComponent<JadgeDroped>();
        parentBlock.GetComponent<Rigidbody2D>().angularDamping = 3;
        parentBlock.GetComponent<Rigidbody2D>().collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        parentBlock.tag = "Block";
        parentBlock.layer = LayerMask.NameToLayer("Block");
        blockType = new BlockType();
        // 配列の縦と横の大きさを取得
        int height = blockType.GetBlockShape(num).GetLength(0);
        int width = blockType.GetBlockShape(num).GetLength(1);

        // ブロック1個分の大きさ
        float blockWidth =
            blockPrefab.GetComponent<Renderer>().bounds.size.x;

        float blockHeight =
            blockPrefab.GetComponent<Renderer>().bounds.size.y;

        // 配列を左上から順番に調べる
        for (int y = 0; y < height; y++)
        {
            Debug.Log("y = " + y);
            for (int x = 0; x < width; x++)
            {
                // 配列の値が1なら生成
                if (blockType.GetBlockShape(num)[y, x] == 1)
                {
                    Vector3 position = dropPoint.position;

                    position.x += x * blockWidth;
                    position.y -= y * blockHeight;
                    GameObject block = Instantiate(
                        blockPrefab,
                        position,
                        Quaternion.identity,
                        dropPoint
                    );
                    
                    block.transform.SetParent(parentBlock.transform);
                }
                
            }
        }
        //
        //
        
    }
}