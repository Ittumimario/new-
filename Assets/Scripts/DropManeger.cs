using System;
using UnityEngine;
using Random = System.Random;

public class DropManeger : MonoBehaviour
{
    [SerializeField]private GameObject dodai;
    [SerializeField] private GameObject Block;
    [SerializeField]private GameObject Block_1;
    [SerializeField]private GameObject Block_2;
    [SerializeField]private GameObject Block_3;
    [SerializeField]private GameObject Block_4;
    [SerializeField] private GameObject Block_5;
    [SerializeField] private Transform DropPoint;
    [SerializeField] private BlockType blockType;
    [SerializeField]private float cooldown;
    private float cooldownTimer = 3;
    private bool dodaiDroped = true;
    private bool Blockinstantiated = false;
    public GameObject NowBlock; 
    
    private BlockGenerator generator;
    private GameObject[] blocks;

    private GameObject MaxObject;
    public static DropManeger Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // 既にいるなら、後から来た方を消す
            Destroy(gameObject);
            return;
        }

        Instance = this;
        blocks = new GameObject[5];
        blocks[0] = Block_1;
        blocks[1] = Block_2;
        blocks[2] = Block_3;
        blocks[3] = Block_4;
        blocks[4] = Block_5;
        generator = this.GetComponent<BlockGenerator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*
        if (dodaiDroped == false)
        {
            Instantiate(dodai, DropPoint.position,Quaternion.identity);
            dodaiDroped = true;
        }
        */
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("BlockInstantiated : " + Blockinstantiated);
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
            //Debug.Log(cooldownTimer);
        }else if (cooldownTimer <= 0)
        {
                if (GameManeger.Instance.objectState.objectState == ObjectState.State.none && Blockinstantiated == false)
                {
                    
                    //Block_Seisei();
                    int i =   UnityEngine.Random.Range(1, 7);
                    Debug.Log("ブロックのタイプ:" + i);
                    //int i =   UnityEngine.Random.Range(0, blocks.Length);
                    //GameObject Block = Instantiate(blocks[i], DropPoint.position,Quaternion.identity);
                    //Block.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                    NowBlock = generator.BlockGen(i,DropPoint);;
                    GameManeger.Instance.objectState.objectState = ObjectState.State.move;
                    
                    //Debug.Log(Blockinstantiated);
                }
                //Debug.Log("壁生成");
                cooldownTimer = cooldown;
            /*
            if (dodaiDroped == true)
            {
                
           
            }
            */
        }
        
        
    }

    private void Block_Seisei()
    {
        if (dodaiDroped == true)
        {
            if (Blockinstantiated == false)
            {
                //generator.BlockGen(1,DropPoint);
                int i =   UnityEngine.Random.Range(0, blocks.Length);
                GameObject Block = Instantiate(blocks[i], DropPoint.position,Quaternion.identity);
                Block.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                NowBlock = Block;
                Blockinstantiated = true;
            }
            //Debug.Log("壁生成");
            cooldownTimer = cooldown;
           
        }
    }
    public bool GetBlockDroped()
    {
        return this.dodaiDroped;
    }

    public void SetBlockDroped(bool value)
    {
        this.dodaiDroped = value;
    }

    public bool GetDodaiDroped()
    {
        return this.dodaiDroped;
    }

    public void SetDodaiDroped(bool value)
    {
        this.dodaiDroped = value;
    }
    
    public void SetBlockInstantiated(bool value)
    {
        this.Blockinstantiated = value;
    }
}
