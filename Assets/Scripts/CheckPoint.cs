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
    private GameObject LineStartPoint;
    private GameObject LineEndPoint;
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
            LineStartPoint = Line.Instance.GetLineStartPoint();
            LineEndPoint = Line.Instance.GetLineEndPoint();
            LineStartPoint.transform.position += new Vector3(0,10);
            LineEndPoint.transform.position += new Vector3(0,10);
            Line.Instance.SetLineStartPoint(LineStartPoint);
            Line.Instance.SetLineEndPoint(LineEndPoint);
            //Line.Instance.DrowLine(LineStartPoint, LineEndPoint);
            MainCameraPos.y += 10 ;
            DropPointPos.y += 10;
            MainCamera.transform.position = MainCameraPos ;
            DropPoint.transform.position = DropPointPos;
        }
        
       
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (GameManeger.Instance.objectState.objectState == ObjectState.State.none)
        {
            Debug.Log("チェックポイント到達" + other.name);
            Blocc_Enter_CheckPoint = true;
          ScoreManeger.Instance.SetBairitu(ScoreManeger.Instance.GetBairitu() + 0.3f);
        }
    }
}
