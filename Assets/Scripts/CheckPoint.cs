using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class CheckPoint : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject MaxHeightObject;
    [SerializeField] private HeightCheck HeightCheck;
    private bool Blocc_Enter_CheckPoint = false;
    Vector3 HeightCheckPos;
    private GameObject MainCamera;
    Vector3 MainCameraPos;
    private Vector3 DropPointPos;
    private GameObject DropPoint;
    [SerializeField] private ScoreManeger score;
    void Start()
    {
        HeightCheck = HeightCheck.GetComponent<HeightCheck>();
        HeightCheckPos = this.transform.position;
        MainCameraPos = GameObject.FindGameObjectWithTag("MainCamera").transform.position;
        MainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        DropPoint = GameObject.FindGameObjectWithTag("DropPoint");
        DropPointPos = DropPoint.transform.position; 
    }

    // Update is called once per frame
    void Update()
    {
        if (Blocc_Enter_CheckPoint == true)
        {
            HeightCheckPos.y += 10 ;
            this.transform.position =HeightCheckPos;
            Blocc_Enter_CheckPoint = false;
            MainCameraPos.y += 10 ;
            DropPointPos.y += 10;
            MainCamera.transform.position = MainCameraPos ;
            DropPoint.transform.position = DropPointPos;
        }else if (Blocc_Enter_CheckPoint == false)
        {
            Debug.Log("チェックポイント未到達" + HeightCheck.GetMaxObject());
        }
       
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "takasahantei")
        {
            Debug.Log("チェックポイント到達" + other.name);
            Blocc_Enter_CheckPoint = true;
          score.SetBairitu(score.GetBairitu() + 0.3f);
        }
      
        
    }
}
