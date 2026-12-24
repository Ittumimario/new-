using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class HeightCheck : MonoBehaviour
{
    public float deadHight;
    public int RaycastNum;
    public float Angle;
    public int Raidir;
    private float this_Gameobject_x;
    private float speed = 10f;
    [SerializeField] GameObject DropManeger;
    public List<GameObject> Blocks;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Raidir = 1;
        this_Gameobject_x = this.gameObject.transform.position.x;
        Blocks = new List<GameObject>();
    }

    // Update is called once per frame
    void Update()
    {
    /*
        this_Gameobject_x = 6.04f*Mathf.Sin(Time.time*speed);
        
        this.transform.position = new Vector3(this_Gameobject_x, this.transform.position.y, this.transform.position.z);
        RaycastHit2D[] hit = Physics2D.RaycastAll(gameObject.transform.position, new Vector2(0,-1),100f);
        Debug.DrawRay(gameObject.transform.position, new Vector2(0,-1)*100f ,Color.red);
        float[] Block_Y = new float[hit.Length];
        for (int i = 0; i < hit.Length; i++)
        {
            Block_Y[i] = hit[i].transform.position.y;
        }
        Debug.Log(Block_Y.Max());
        */
    /*
        bool Block_Droped = DropManeger.GetComponent<DropManeger>().GetBlockDroped();
        if (Block_Droped == true)
        {
            Blocks.Add(GameObject.FindGameObjectsWithTag("Grand")[0]);
            //Debug.Log(GetMaxObject().name);

        }
        */
    }
    /*
    public GameObject GetMaxObject()
    {
        GameObject MaxHeightObject = Blocks[0];
        for (int i = 1; i < Blocks.Count; i++)
        {
            if (Blocks[i].transform.position.y > MaxHeightObject.transform.position.y)
            {
                MaxHeightObject = Blocks[i];
            }
        }
        Debug.Log("リストの数は" + Blocks.Count　);
        return MaxHeightObject;
    }
    */
}
