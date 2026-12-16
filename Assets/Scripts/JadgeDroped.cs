using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.InputSystem;
public class JadgeDroped : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //GameObject DropManeger;
    private Collider2D boxCollider2D;
    private Avirity avirity;
    [SerializeField]private HeightCheck heightCheck;
    //[SerializeField]private ScoreManeger score;
    private GameObject MaxObject;
    private bool isJudged = false;
    

   
   /* 
    private void OnCollisionStay2D(Collision2D other)
    {
        Debug.Log(this.gameObject.name);
        TryJudgeDroped(other);
        if (this.isJudged == true)
        {
            
            Debug.Log(this.gameObject.name + "地面についた");
        }
    }
    /*

    private void TryJudgeDroped(Collision2D other)
    {
        if (isJudged) return;
        if (other.gameObject.tag != "Grand") return;

        // 下から支えられた時だけ「置いた」にする
        bool isSupported = false;
        foreach (ContactPoint2D contact in other.contacts)
        {
            if (contact.normal.y > 0.7f &&                    // 上向きの面に当たった
                contact.point.y < transform.position.y)       // 接点が自分の中心より下
            {
                isSupported = true;
                break;
            }
        }
        if (!isSupported) return; // 側面・下からの衝突はここで終了。タグ変更もしない

        isJudged = true;

        // ここに今までの処理をそのまま入れる
        // SetBlockDroped(true)、bodyType = Dynamic、タグを Grand に変更、
        // HeightCheck、Score の加算 など
    }
    */
    private void Start()
    {
        //DropManeger = GameObject.Find("DropManeger");
        avirity = new Avirity();
        
    }

    public void SetHeightCheck(HeightCheck heightCheck)
    {
        this.heightCheck = heightCheck;
    }
    
    
    private void OnCollisionEnter2D(Collision2D other)
    {
            Debug.Log("地面についた");
            
            if (other.gameObject.tag == "Grand" && GameManeger.Instance.objectState.objectState == ObjectState.State.drop)
            {
                
                    GameManeger.Instance.objectState.objectState = ObjectState.State.none;
                    DropManeger.Instance.SetBlockDroped(false);
                    DropManeger.Instance.SetBlockInstantiated(false);
                 
                if (this.gameObject.tag == "Block")
                {
                    
                  
                    this.GetComponent<Block>().SetBlockDroped(true);
                    boxCollider2D = this.gameObject.GetComponentInChildren<BoxCollider2D>();
                    boxCollider2D.enabled = true;
                    /*
                    if (GameObject.Find("DropManeger") != null)
                    {
                        DropManeger.GetComponent<DropManeger>().SetBlockInstantiated(false);
                    }
                    */

                    
                    Transform transfomChild = this.gameObject.transform.GetComponentInChildren<Transform>();
                    foreach (Transform item in transfomChild)
                    {
                        if (item.tag == "KyoukaBlock")
                        {

                            avirity.Kyouka((other.gameObject.transform.GetComponentInChildren<Transform>()));
                            Debug.Log("強化ブロックの下のブロック"　+ other.gameObject.name);
                        }
                    }
                }
                    heightCheck.Blocks.Add(this.gameObject);
                    MaxObject = heightCheck.GetMaxObject();
                    Debug.Log("スコア加算");
                    ScoreManeger.Instance.AddScore();
                    Debug.Log("スコア" + ScoreManeger.Instance.GetScore());
                    ScoreManeger.Instance.DisplayScore();



                if (this.gameObject.tag != "Grand")
                {
                    this.gameObject.tag = "Grand";
                }

                if (this.gameObject.name == "土台")
                {
                    DropManeger.Instance.GetComponent<DropManeger>().SetDodaiDroped(true);
                }
            }

            if (GameObject.Find("DropManeger") != null)
            {
                DropManeger.Instance.GetComponent<DropManeger>().SetBlockDroped(true);
                Debug.Log(DropManeger.Instance.GetComponent<DropManeger>().GetBlockDroped());
            }
        
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            Debug.Log("スペースキーが押されました");
            this.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            this.GetComponent<Block>().SetBlockDroped(true);
            GameManeger.Instance.objectState.objectState = ObjectState.State.drop;
        }
    }
    
}
