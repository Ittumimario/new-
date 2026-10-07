using UnityEngine;

public class Block : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool BlockDroped = false;
    

    public bool GetBlockDroped()
    {
        return this.BlockDroped;
    }

    public void SetBlockDroped(bool value)
    {
        this.BlockDroped = value;
    }

   
    
}
