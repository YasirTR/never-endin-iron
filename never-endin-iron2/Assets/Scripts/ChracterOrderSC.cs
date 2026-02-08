using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class ChracterOrderSC : MonoBehaviour
{
    public GameManagerS gManager;
    public List<Image> karakterimageListesi;
    public List<Sprite> sprites;
    int chosenNumber;

    void Start()
    {

        if (gManager == null)
        {
            gManager = GameManagerS.instance;
        }


    }
   

    public void SetUI()
    {
        List<GameObject> bb= new List<GameObject>();
        bb = new List<GameObject>(gManager.Chars);
       
        for (int i = 0; i < karakterimageListesi.Count; i++)
        {
            karakterimageListesi[i].gameObject.SetActive(false);
        }
        if (gManager.Chars.Count > 0)
        {
            Debug.Log(bb.Count);
            for (int i = 0; i < bb.Count; i++)
            {
               
                karakterimageListesi[i].gameObject.SetActive(true);
                karakterimageListesi[i].sprite = sprites[bb[i]
                .GetComponent<Character_Stats>().CS.Type];
            }

        }
        chosenNumber++;
        if (chosenNumber >= gManager.Chars.Count)
        {
            chosenNumber = 0;
        }

    }

}
