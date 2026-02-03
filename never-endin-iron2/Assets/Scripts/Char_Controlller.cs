using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class Char_Controlller : MonoBehaviour
{
    public CharClass CS;
    public GameManagerS GM;
    public YasirAbalityScript ablScript;
    public bool isactive, isShieldActive;
    public GameObject selectE, fireArea;
    public GameObject skillButtons;
    public List<int> attackTurn;
    public int Turn, upgradeTurn;
    List<GameObject> chars2;
    
    public bool wildBuffActive;
    public int wildBuffCounter;
    public bool invPotActive = false;
    public int invPotCounter;
    public bool bullPotActive = false;
    public int bullPotCounter;
    void Start()
    {
        CS = gameObject.GetComponent<Character_Stats>().CS;

        GM = GameManagerS.instance;
        if (CS.Type == 2)
        {
            fireArea = GameObject.Find("Fire area");
        }
        skillButtons = GM.skillButtons;
        chars2 = new List<GameObject>(GM.Chars);
        for (int i = 0; i < chars2.Count; i++)
        {
            if (chars2[i].CompareTag("Char"))
            {
                chars2.RemoveAt(i);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isactive)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    if (hit.collider.CompareTag("Enemy"))
                    {
                        if (selectE != null)
                        {
                            Transform firstobje = selectE.transform.GetChild(0);
                            firstobje.gameObject.SetActive(false);
                        }
                        selectE = hit.collider.gameObject;
                        Transform newobje = selectE.transform.Find("OkObj");
                        newobje.gameObject.SetActive(true);


                        if (skillButtons.gameObject!=null)
                        {
                            skillButtons.SetActive(true);
                            skillButtons.transform.parent.GetComponent<YasirAbalityScript>().OnEnable();

                        }
                        else
                        {
                            Debug.Log("null");
                        }
                            
                    }
                }
            }
        }
        if (CS.Health <= 0)
        {
            GM.Chars.Remove(gameObject);
            switch (CS.Type)
            {

                case 1:
                    if (CS.swordSlot.name!=null)
                    {
                        GM.playerInventory.AddItem(CS.swordSlot.name, 1);
                        GM.InventoryUIManager.UpdateUI();
                    }
                    if (CS.shieldSlot.name != null)
                    {
                        GM.playerInventory.AddItem(CS.shieldSlot.name, 1);
                        GM.InventoryUIManager.UpdateUI();
                    }
                    break;

                case 2:
                    if (CS.staffSlot.name != null)
                    {
                        GM.playerInventory.AddItem(CS.staffSlot.name, 1);
                        GM.InventoryUIManager.UpdateUI();
                    }
                 
                    break;


                case 3:
                    if (CS.arrowSlot.name != null)
                    {
                        GM.playerInventory.AddItem(CS.arrowSlot.name, 1);
                        GM.InventoryUIManager.UpdateUI();
                    }
                    if (CS.bowSlot.name != null)
                    {
                        GM.playerInventory.AddItem(CS.bowSlot.name, 1);
                        GM.InventoryUIManager.UpdateUI();
                    }
                    break;

                case 4:
                    if (CS.daggerSlot.name != null)
                    {
                        GM.playerInventory.AddItem(CS.swordSlot.name, 1);
                        GM.InventoryUIManager.UpdateUI();
                    }
                   
                    break;

                default:

                    break;
            }
            Destroy(gameObject);
            if (isactive)
            {
                GM.NextChar();
            }
        }
    }

    public void attack()
    {
        /*
        selectE.GetComponent<Character_Stats>().CS.Health -= CS.Damage;
        selectE.transform.GetChild(0).gameObject.SetActive(false);
        selectE = null;
        GM.skillButtons.SetActive(false);
        GM.NextChar();
        */
        bool isCrit = Random.Range(0, 100) < CS.Critical; 

       
        selectE.GetComponent<Enemy_Controller>().TakeDamage(
            CS.Damage, 
            CS.elementalType, 
            isCrit 
        );

       
        selectE.transform.GetChild(0).gameObject.SetActive(false);
        selectE = null;
        GM.skillButtons.SetActive(false);
        GM.NextChar();
    }

    public void EfectByTurn()
    {
        if (isactive)
        {
            transform.GetChild(3).gameObject.SetActive(true);
        }
        else
        {
            transform.GetChild(3).gameObject.SetActive(false);
        }
        if (GM.Chars[0] == gameObject)
        {
            Debug.Log(gameObject.name);
            
            Turn++;
            if (upgradeTurn > 0)
            {
                upgradeTurn--;
            }
            else if (upgradeTurn < 0)
            {
                CS.Critical /= 1.35f;
                CS.Agility /= 1.35f;
            }

            if (attackTurn.Count > 0)
            {
                if (Turn == attackTurn[0])
                {
                    attackTurn.RemoveAt(0);
                    float oldCrit = CS.Critical;
                    CS.Critical *= 1.5f;
                    //critik �ans
                    attackRandomEnemy(CS.Damage);
                    GM.NextChar();
                    CS.Critical = oldCrit;

                }
            }

            if (wildBuffActive)
            {
                wildBuffCounter--;
                if (wildBuffCounter <= 0)
                {
                    CS.Damage /= 1.35f;
                    CS.Critical /= 1.35f;
                    wildBuffActive = false;
                }
            }

            if (invPotActive)
            {
                invPotCounter--;
                if (invPotCounter <= 0)
                {
                    CS.Agility /= 1.3f;
                    invPotActive = false;
                }
            }

            if (bullPotActive)
            {
                bullPotCounter--;
                if (bullPotCounter <= 0)
                {
                    CS.Damage /= 1.25f;
                    CS.SDamage /= 1.25f;
                    bullPotActive = false;
                }
            }
        }
    }

    public void attackRandomEnemy(float damage)

    {
        int chech = 5;
        selectE = chars2[Random.Range(0, chars2.Count)];
        if (chars2.Count > 0)
        {
            while (selectE != null)
            {
                selectE = chars2[Random.Range(0, chars2.Count)];
                chech--;
                if (chech >= 0)
                {
                    break;

                }
            }
        }
        bool cri = Random.Range(0,10)<CS.Critical ?true :false;
        selectE.GetComponent<Enemy_Controller>().TakeDamage(damage, CS.elementalType,cri);
        selectE.transform.GetChild(0).gameObject.SetActive(false);
        selectE = null;
        GM.skillButtons.SetActive(false);


    }

    public void takedamege(float dam, int elemantType,bool isCritik)
    {
        //1 = ate� 2=buz 3=hava 4=toprak 
        // daha faza hasar = %10 
        // daha az hasar = -%10
        float ran = Random.Range(0, 50) * CS.Agility/5;
        if (ran<45)
        {
            if (isCritik)
            {
                dam *= 2;
                Debug.Log("kritik vurulud:"+dam);
            }
            switch (elemantType)
            {
                case 1:
                    if (CS.elementalType == 2)
                    {
                        dam *= 1.1f;
                    }
                    else if (CS.elementalType == 4)
                    {
                        dam *= 0.9f;
                    }
                    break;
                case 2:
                    if (CS.elementalType == 3)
                    {
                        dam *= 1.1f;
                    }
                    else if (CS.elementalType == 4 || CS.elementalType == 1)
                    {
                        dam *= 0.9f;
                    }
                    break;
                case 3:
                    if (CS.elementalType == 1)
                    {
                        dam *= 1.1f;
                    }
                    else if (CS.elementalType == 4)
                    {
                        dam *= 0.9f;
                    }
                    break;
                case 4:
                    dam *= 0.9f;
                    break;

                default: break;
            }
            if (isShieldActive)
            {
                CS.Shield -= dam;
                if (CS.Shield <= 0)
                {
                    isShieldActive = false;
                    CS.Shield = 0;
                }
            }
            else
            {
                dam -= (CS.Resistance / 100) * dam;
                CS.Health -= dam;
            }
            
            GetComponent<Character_Stats>().PlayDamageSound(false);
        }
        else
        {
            Debug.Log("Iska");
        }



    }

}
