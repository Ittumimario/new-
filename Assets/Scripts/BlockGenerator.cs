using UnityEngine;

public class BlockGenerator : MonoBehaviour
{
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private BlockType blockType;
    [SerializeField] private HeightCheck heightCheck;
    [SerializeField] private ScoreManeger score;
    private GamengaiHantei gamengaiHantei;
    private GameObject block;
    private float center;
    public GameObject BlockGen(int num, Transform dropPoint)
    {
       
        GameManeger.Instance.objectState.objectState = ObjectState.State.start;
        Debug.Log("Drop_X" + dropPoint.position.x + "Drop_Y" + dropPoint.position.y);
        GameObject parentBlock = new GameObject("ParentBlock");
        parentBlock.transform.position = dropPoint.position; 
        parentBlock.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        parentBlock.AddComponent<JadgeDroped>();
        parentBlock.AddComponent<MoveBlock>();
        parentBlock.AddComponent<Block>();
        //parentBlock.AddComponent<GamengaiHantei>();
        //gamengaiHantei = parentBlock.GetComponent<GamengaiHantei>();
        //gamengaiHantei.scoreManeger = score;
        parentBlock.GetComponent<Rigidbody2D>().mass = 5f;
        parentBlock.GetComponent<Rigidbody2D>().linearDamping = 0.5f;
        parentBlock.GetComponent<Rigidbody2D>().angularDamping = 5f;
        parentBlock.GetComponent<Rigidbody2D>().collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        parentBlock.GetComponent<Rigidbody2D>().interpolation = RigidbodyInterpolation2D.Interpolate;
        parentBlock.GetComponent<Rigidbody2D>().linearDamping = 1f;
        
        //parentBlock.AddComponent<Renderer>();
        parentBlock.AddComponent<CompositeCollider2D>();
        //parentBlock.AddComponent<ObjectState>();
        parentBlock.tag = "ParentBlock";
        parentBlock.layer = LayerMask.NameToLayer("Block");
        JadgeDroped jadgeDroped = parentBlock.GetComponent<JadgeDroped>();
        jadgeDroped.SetHeightCheck(heightCheck);
       
        blockType = new BlockType();
        // 配列の縦と横の大きさを取得
        int height = blockType.GetBlockShape(num).GetLength(0);
        int width = blockType.GetBlockShape(num).GetLength(1);
        Debug.Log("配列の縦"　+ height);
        Debug.Log("配列の横" + width);
        // ブロック1個分の大きさ
        float blockWidth =
            blockPrefab.GetComponent<Renderer>().bounds.size.x;

        float blockHeight =
            blockPrefab.GetComponent<Renderer>().bounds.size.y;
        // 配列全体の中心位置を計算
        float offsetX = (width * blockWidth) / 2f;
        float offsetY = (height * blockHeight) / 2f;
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

                    // 中心がDropPointになるように補正
                    position.x += (x + 0.5f) * blockWidth - offsetX;
                    position.y -= (y + 0.5f) * blockHeight - offsetY;
                    block = Instantiate(
                        blockPrefab,
                        position,
                        Quaternion.identity,
                        dropPoint
                    );
                    
                    block.transform.SetParent(parentBlock.transform);
                }
                
            }
        }
        GameObject Kyouka_Hantei = new GameObject("Kyouka_Hantei");
        Kyouka_Hantei.transform.SetParent(parentBlock.transform);
        Kyouka_Hantei.tag = "MikyoukaBlock";
        DropManeger.Instance.SetBlockInstantiated(true);
        return parentBlock;
    }
}
