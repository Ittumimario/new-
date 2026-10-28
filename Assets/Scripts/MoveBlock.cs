using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class MoveBlock : MonoBehaviour
{
    private float Speed = 2f;
    private float DownSpeed = 10f;
    
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Update()
    {
        if (this.gameObject.GetComponent<Block>().GetBlockDroped() == false)
        {
            if (Input.GetKey(KeyCode.RightArrow))
            {

                this.transform.position += new Vector3(1, 0, 0) * Time.deltaTime * Speed;
            }

            if (Input.GetKey(KeyCode.LeftArrow))
            {
                this.transform.position += new Vector3(-1, 0, 0) * Time.deltaTime * Speed;
            }

            if (Input.GetKey(KeyCode.DownArrow))
            {
                this.transform.position += new Vector3(0, -1, 0) * Time.deltaTime * DownSpeed;
            }
        }
        
    }
}
