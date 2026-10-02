using System;
using UnityEngine;

public class DropManeger : MonoBehaviour
{
    [SerializeField]private GameObject dodai;
    [SerializeField]private GameObject Block_1;
    [SerializeField] private Transform DropPoint;
    [SerializeField]private float cooldown;
    private bool BlockDroped = false;
    private float cooldownTimer = 3;
    private bool dodaiDroped = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (dodaiDroped == false)
        {
            Instantiate(dodai, DropPoint.position,Quaternion.identity);
            dodaiDroped = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
            Debug.Log(cooldownTimer);
        }else if (cooldownTimer <= 0)
        {
            Block_Seisei();
            cooldownTimer = cooldown;
        }

        
    }

    private void Block_Seisei()
    {
        Debug.Log("Block_Seisei");
       

        if (BlockDroped == true)
        {
            Instantiate(Block_1, DropPoint.position,Quaternion.identity);
            Debug.Log("壁生成");
            cooldownTimer = cooldown;
            BlockDroped = false;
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

    
}
