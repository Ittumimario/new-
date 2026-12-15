using UnityEngine;

public class Avirity : MonoBehaviour
{
    public bool Skil_Bottom = false;
    DropManeger DropManeger;
    private float cooldown;
    
    public void Skil()
    {
        //DropManeger = GameObject.Find("DropManeger").GetComponent<DropManeger>();
        Debug.Log("スキル発動");
        Debug.Log("現在のブロック" + DropManeger.Instance.NowBlock.name);
        GameObject[] NowBlockChildren = new GameObject[DropManeger.Instance.NowBlock.transform.childCount];
        Kyouka(DropManeger.Instance.NowBlock.transform.GetComponentInChildren<Transform>());
    }

    public void Kyouka(Transform Kyouka_Suru_Block)
    {
        foreach (Transform item in Kyouka_Suru_Block)
        {
            if (item.tag == "MikyoukaBlock")
            {
                item.tag = "KyoukaBlock";
                Kyouka_Suru_Block.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
                //Kyouka_Suru_Block.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            }
        }
    }
}
