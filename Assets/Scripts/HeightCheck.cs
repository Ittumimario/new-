using UnityEngine;

public class HeightCheck : MonoBehaviour
{
    public float deadHight;
    public int RaycastNum;
    public float Angle;
    public int Raidir;
    private float this_Gameobject_x;
    private float speed = 100f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Raidir = 1;
        this_Gameobject_x = this.gameObject.transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {

        this_Gameobject_x = 6.04f*Mathf.Sin(Time.deltaTime) * speed;
        
        this.transform.position = new Vector3(this_Gameobject_x, this.transform.position.y, this.transform.position.z);
        RaycastHit2D hit = Physics2D.Raycast(gameObject.transform.position, new Vector2(0,-1),100f);
        Debug.DrawRay(gameObject.transform.position, new Vector2(0,-1)*100f ,Color.red);
        if (hit.collider != null)
        {
                
            Debug.Log(hit.collider.name);   
        }


    }
}
