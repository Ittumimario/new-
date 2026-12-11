using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class MoveBlock : MonoBehaviour
{
    private float Speed = 2f;
    private float rotateSpeed = 90f; 
    private float DownSpeed = 10f;
    private CompositeCollider2D collider;
    private Vector3 Center;
   

    //private Co collider2D;
    private void Start()
    {
       
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Update()
    {
        collider = GetComponent<CompositeCollider2D>();
        Center = collider.bounds.center;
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

            if (Input.GetKey(KeyCode.Q))
            {
                transform.RotateAround(Center, Vector3.forward, rotateSpeed * Time.deltaTime);
                
            }

            if (Input.GetKey(KeyCode.E))
            {
                transform.RotateAround(Center, Vector3.forward, -rotateSpeed * Time.deltaTime);
                GameManeger.Instance.objectState.objectState = ObjectState.State.drop;

            }

            
        }
        
    }
}
