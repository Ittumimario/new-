using System;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class JadgeDroped : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    GameObject DropManeger;
    private Collider2D boxCollider2D;
    private Avirity avirity;
    [SerializeField]private HeightCheck heightCheck;
    [SerializeField]private ScoreManeger score;
    private GameObject MaxObject;
    private void Start()
    {
        DropManeger = GameObject.Find("DropManeger");
        avirity = new Avirity();
        
    }

    public void SetHeightCheck(HeightCheck heightCheck)
    {
        this.heightCheck = heightCheck;
    }

    public void SetScoreManeger(ScoreManeger score)
    {
        this.score = score;
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("地面についた");
        if (other.gameObject.tag ==  "Grand")
        {
            if (this.gameObject.tag == "Block")
            {
                this.GetComponent<Block>().SetBlockDroped(true);
                boxCollider2D = this.gameObject.GetComponentInChildren<BoxCollider2D>();
                boxCollider2D.enabled = true;
                if (GameObject.Find("DropManeger") != null)
                {
                    DropManeger.GetComponent<DropManeger>().SetBlockInstantiated(false);
                }
                this.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
                Transform transfomChild = this.gameObject.transform.GetComponentInChildren<Transform>();
                foreach (Transform item in transfomChild)
                {
                    if (item.tag == "KyoukaBlock")
                    {
                        
                        avirity.Kyouka((other.gameObject.transform.GetComponentInChildren<Transform>()));
                        Debug.Log("強化ブロックの下のブロック"　+ other.gameObject.name);
                        
                    }
                }
                heightCheck.Blocks.Add(this.gameObject);
                MaxObject = heightCheck.GetMaxObject();
                score.AddScore();
                score.DisplayScore();
                
            }
            
            

            if (this.gameObject.tag != "Grand")
            {
                this.gameObject.tag = "Grand";
            }

            if (this.gameObject.name == "土台")
            {
                DropManeger.GetComponent<DropManeger>().SetDodaiDroped(true);
            }
        }

        if (GameObject.Find("DropManeger") != null)
        {
            DropManeger.GetComponent<DropManeger>().SetBlockDroped(true);
            Debug.Log(DropManeger.GetComponent<DropManeger>().GetBlockDroped());
        }
    }
}
