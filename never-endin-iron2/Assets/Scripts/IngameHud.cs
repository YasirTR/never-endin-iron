using UnityEngine;
using UnityEngine.UI;
public class IngameHud : MonoBehaviour
{

    public CharClass cStats;
    public Slider hSlider, okSlider, staminaSlider, manaSlider;
    //public int Type; // 1=Savaşçı, 2=Büyücü, 3=Okçu, 4=Suikastçi


    //public GameObject StatsCanvas;
    
    void Start()
    {
        cStats = transform.parent.GetComponent<Character_Stats>().CS ;
        hSlider.maxValue = cStats.maxHealth;
        okSlider.maxValue = cStats.maxArrows;
        staminaSlider.maxValue = cStats.maxStamina;
        manaSlider.maxValue = cStats.maxMana;
       
        
        hSlider.gameObject.SetActive(false);
        okSlider.gameObject.SetActive(false);
        staminaSlider.gameObject.SetActive(false);
        manaSlider.gameObject.SetActive(false);
        
        KarakterBarları();
    }

    void KarakterBarları()
    {
        if (cStats.Type==1)
        {
            hSlider.gameObject.SetActive(true);
            staminaSlider.gameObject.SetActive(true);
        }


        if (cStats.Type == 2)
        {
            hSlider.gameObject.SetActive(true);
            manaSlider.gameObject.SetActive(true);
        }

        if (cStats.Type == 3)
        {
            hSlider.gameObject.SetActive(true);
            okSlider.gameObject.SetActive(true);
        }

        if (cStats.Type == 4)
        {
            hSlider.gameObject.SetActive(true);
        }
    }
    
    void Update()
    {
        //hSlider.value = cStats.Health;

        if (hSlider.gameObject.activeSelf)
        {
            hSlider.value = cStats.Health;
        }

        if (staminaSlider.gameObject.activeSelf)
        {
            staminaSlider.value = cStats.Stamina; ;
        }

        if (manaSlider.gameObject.activeSelf)
        {
            manaSlider.value = cStats.Mana;
        }

        if (okSlider.gameObject.activeSelf)
        {
            okSlider.value = cStats.Arrows;
        }
            
    }
    
}
