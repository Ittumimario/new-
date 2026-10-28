using System;
using UnityEngine;
using Random = System.Random;

public class DropManeger : MonoBehaviour
{
    [SerializeField]private GameObject dodai;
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
    

    private GameObject[] blocks;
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
        blocks = new GameObject[5];
        blocks[0] = Block_1;
        blocks[1] = Block_2;
        blocks[2] = Block_3;
        blocks[3] = Block_4;
        blocks[4] = Block_5;
        
        for (int i = 0; i <  blockType.blockShapes[0].Cells.GetLength(1); i++)
        {
            Debug.Log(" ブロックの形" + blockType.blockShapes[0].Cells[0,i]);
        } 
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
            //Debug.Log(cooldownTimer);
        }else if (cooldownTimer <= 0)
        {
            Block_Seisei();
           
            cooldownTimer = cooldown;
        }

        
    }

    private void Block_Seisei()
    {
        if (dodaiDroped == true)
        {
            if (Blockinstantiated == false)
            {
                int i =   UnityEngine.Random.Range(0, blocks.Length);
                GameObject Block = Instantiate(blocks[i], DropPoint.position,Quaternion.identity);
                Block.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
                NowBlock = Block;
                Blockinstantiated = true;
            }
            Debug.Log("壁生成");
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
