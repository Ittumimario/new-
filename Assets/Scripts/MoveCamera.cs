using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    GameObject MaxBlock;

    private float PosZ;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update(){
        MaxBlock = FindMaxPointBlock.Instance.GetMaxBlock(out float topy);
        PosZ = -10f;
        this.transform.position = MaxBlock.transform.position;
    }
}
