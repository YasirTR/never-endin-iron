using UnityEngine;
using UnityEngine.UI;

public class KarakterSırasıSC: MonoBehaviour
{
    public Image  p1, p2, p3 /*Sıra1, Sıra2 , Sıra3*/;
    public Button Sıra1, Sıra2, Sıra3;

    void Start()
    {
        p1.gameObject.SetActive(false);
        p2.gameObject.SetActive(false);
        p3.gameObject.SetActive(false);
    }
    
    

   public void Button1()
   {
      /* Sıra3.color = Color.red;
        Sıra2.color = Color.red;
        Sıra1.color = Color.green;
        */
       p1.gameObject.SetActive(true);
       p2.gameObject.SetActive(false);
       p3.gameObject.SetActive(false);
    }

    public void Button2()
    {
        /*
        Sıra3.color = Color.red;
        Sıra1.color = Color.red;
        Sıra2.color = Color.green;
        */
        p2.gameObject.SetActive(true);
        p1.gameObject.SetActive(false);
        p3.gameObject.SetActive(false);
    }

    public void Button3()
    {
        /*
        Sıra1.color = Color.red;
        Sıra2.color = Color.red;
        Sıra3.color = Color.green;
        */
        p3.gameObject.SetActive(true);
        p2.gameObject.SetActive(false);
        p1.gameObject.SetActive(false);
    }
  
}
