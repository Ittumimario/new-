using UnityEngine;

public class SkilManager : MonoBehaviour
{
    private float cooldown;
    private bool Skil_CanUse;
    private Avirity avirity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        cooldown = 5f;
        Skil_CanUse = false;
        avirity = new Avirity();
    }

    private void Update()
    {
        /*
        Debug.Log("Skil_CanUse : " +  Skil_CanUse);
        if (Input.GetKey(KeyCode.E) && Skil_CanUse == true)
        {
            avirity.Skil();
            cooldown = 5f;
            Skil_CanUse = false;
        }
        cooldown -= Time.deltaTime;
        if (cooldown <= 0f)
        {
            Skil_CanUse = true;
            Debug.Log("Skil_CanUse : " +  Skil_CanUse);
        }
        */
    }
    
    
}
