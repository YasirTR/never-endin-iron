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
        for (int i = 0; i < karakterimageListesi.Count; i++)
        {
            karakterimageListesi[i].gameObject.SetActive(false);
        }
        if (gManager.Chars.Count > 0)
        {
          
            for (int i = 0; i < gManager.Chars.Count; i++)
            {
                karakterimageListesi[i].gameObject.SetActive(true);
                karakterimageListesi[i].sprite = sprites[gManager.Chars[i]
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
