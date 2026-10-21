using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject MaxHeightObject;
    [SerializeField] private HeightCheck HeightCheck;
    void Start()
    {
        HeightCheck = HeightCheck.GetComponent<HeightCheck>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Block")
        {
            Debug.Log("チェックポイント到達" + HeightCheck.GetMaxObject());
        }
    }
}
