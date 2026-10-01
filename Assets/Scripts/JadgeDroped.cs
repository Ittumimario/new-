using UnityEngine;

public class JadgeDroped : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject DropManeger;
    private void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("地面についた");
        if (other.gameObject.tag == "Grand")
        {
            
            if (this.gameObject.tag != "Grand")
            {
                this.gameObject.tag = "Grand";
            }
        }
        DropManeger.GetComponent<DropManeger>().SetBlockDroped(true);

        
    }
}
