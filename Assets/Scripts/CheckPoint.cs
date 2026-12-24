using TMPro;
using Unity.VisualScripting;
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
    private GameObject LineStartPoint;
    private Vector3 LineStartPos;
    private GameObject LineEndPoint;
    private Vector3 LineEndPos;
    private bool colliderEnter = false;
    
    void Start()
    {
        //HeightCheck = HeightCheck.GetComponent<HeightCheck>();
        HeightCheckPos = this.transform.position;
        MainCameraPos = GameObject.FindGameObjectWithTag("MainCamera").transform.position;
        MainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        DropPoint = GameObject.FindGameObjectWithTag("DropPoint");
        DropPointPos = DropPoint.transform.position; 
    }

    // Update is called once per frame
    void Update()
    {
        /*
        if (Blocc_Enter_CheckPoint == true)
        {
           
        }

        Blocc_Enter_CheckPoint = false;

        */
    }

    private void OnTriggerStay2D(Collider2D other)
    {
       
        
        if (other.gameObject.tag == "Grand")
        { 
            Debug.Log(GameManeger.Instance.objectState.objectState);
            Debug.Log("チェックポイント到達" + other.name);
            HeightCheckPos.y += 10 ;
            this.transform.position =HeightCheckPos;
            Blocc_Enter_CheckPoint = false;
            LineStartPoint = Line.Instance.GetLineStartPoint();
            LineEndPoint = Line.Instance.GetLineEndPoint();
            LineStartPos = LineStartPoint.transform.position;
            LineEndPos = LineEndPoint.transform.position;
            LineStartPos.y += 10;
            LineEndPos.y += 10;
            LineStartPoint.transform.position = LineStartPos;
            LineEndPoint.transform.position = LineEndPos;
            Line.Instance.SetLineStartPoint(LineStartPoint);
            Line.Instance.SetLineEndPoint(LineEndPoint);
            Line.Instance.DrowLine(LineStartPoint, LineEndPoint);
            MainCameraPos.y += 10 ;
            DropPointPos.y += 10;
            MainCamera.transform.position = MainCameraPos ;
            DropPoint.transform.position = DropPointPos;
            //Blocc_Enter_CheckPoint = true;
          ScoreManeger.Instance.SetBairitu(ScoreManeger.Instance.GetBairitu() + 0.3f);
          colliderEnter = true;
        }
    }
}
