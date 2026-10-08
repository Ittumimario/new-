using UnityEngine;

public class HeightCheck : MonoBehaviour
{
    public float deadHight;
    public int RaycastNum;
    public float Angle;
    public int Raidir;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Raidir = 1;
    }

    // Update is called once per frame
    void Update()
    {

        RaycastHit2D hit = Physics2D.Raycast(gameObject.transform.position, Vector3. * Raidir);
        if (hit.collider != null)
        {
                
            Debug.Log(hit.collider.name);   
        }

        Raidir++;


    }
}
