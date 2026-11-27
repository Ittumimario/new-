using TMPro;
using UnityEngine;

public class Life : MonoBehaviour
{
   private int Hp = 100;
   [SerializeField] TextMeshProUGUI HpTxt;

   public void damage(int damage)
   {
      this.Hp -= damage;
   }
   public int  getHp()
   {
      return this.Hp;
   }

   public void DisplayHp()
   {
      HpTxt.text = this.Hp.ToString();
   }
}
