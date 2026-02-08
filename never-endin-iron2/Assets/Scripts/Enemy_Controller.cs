using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Controller : MonoBehaviour
{
    public CharClass CS;
    public GameManagerS GM;
    public GameObject chosenTarget;
    public bool isBurning, isStunned, isPoisoned;
    public int burningCount, stunCount = 1, poisonCount = 3;
    private Animator anim;
    void Start()
    {
        CS = gameObject.GetComponent<Character_Stats>().CS;
        GM = GameManagerS.instance;
        anim = GetComponent<Animator>();
    }
    IEnumerator Attack1()
    {
         chosenTarget = null;
        float highestMaxHealth = Mathf.NegativeInfinity, lowestHealth = Mathf.Infinity, lowesthealthRatio = Mathf.Infinity, highestDamage = Mathf.NegativeInfinity;
        bool killableTargetFound = false;

        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        anim.SetTrigger("Attack");
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        var targetList = new List<GameObject>(GM.Chars);
        
        // saldırılacak düşman seçilir ve saldırılır
        if (!isStunned)//karakter sersemlemiş değil ise bu satır çalışır
        {
            for (int i = 0; i < targetList.Count; i++)
            {
                if (!targetList[i].CompareTag(gameObject.tag) && targetList[i]!=null)
                {
                
                    CharClass targetStats = targetList[i].GetComponent<Character_Stats>().CS;
                
                    switch (CS.Level)
                    {
                        case 1://level 1 yapay zeka
                            if (targetStats.maxHealth > highestMaxHealth)
                            {
                                highestMaxHealth = targetStats.maxHealth;
                                chosenTarget = targetList[i];
                            }
                            break;
                        case 2:// level 2 yapay zeka
                            if (targetStats.Health < lowestHealth)
                            {
                                lowestHealth = targetStats.Health;
                                chosenTarget = targetList[i];
                            }
                            else if (targetStats.Health == lowestHealth)
                            {
                                if (targetStats.maxHealth < chosenTarget.GetComponent<Character_Stats>().CS.maxHealth)
                                {
                                    chosenTarget = targetList[i];
                                }
                            }
                            break;
                        case 3://level 3 yapay zeka
                            float healthRatio = targetStats.Health / targetStats.maxHealth;

                            if (targetStats.Health < CS.Damage)
                            {
                                if (healthRatio < lowesthealthRatio)
                                {
                                    lowesthealthRatio = healthRatio;
                                    chosenTarget = targetList[i];
                                    killableTargetFound = true;
                                }
                            }
                            else if (!killableTargetFound)
                            {
                                if (healthRatio < lowesthealthRatio)
                                {
                                    lowesthealthRatio = healthRatio;
                                    highestDamage = targetStats.Damage;
                                    chosenTarget = targetList[i];
                                }
                                else if (healthRatio == lowesthealthRatio)
                                {
                                    if (targetStats.Damage > highestDamage)
                                    {
                                        highestDamage = targetStats.Damage;
                                        chosenTarget = targetList[i];
                                    }
                                }
                            }
                            break;
                    }
                }
            }
            chosenTarget.GetComponent<Animator>().SetTrigger("DamageTaken");
            chosenTarget.GetComponent<Char_Controlller>().takedamege(CS.Damage, CS.elementalType, false);
            GM.NextChar();

        }
        else //karakter sersemlemiş ise bu satır çalışır
        {
            GM.NextChar();
        }
        
    }
    public void attack()
    {
       StartCoroutine(Attack1());

    }
    void Update()
    {
        if (CS.Health<=0) 
        {

            GM.enemyCount-= 1;
          
            if (GM.Chars[0] == gameObject)
            {
                GM.NextChar();

            }
            GM.Chars.Remove(gameObject);
            GM.playerInventory.AddMoney(5 * CS.Level);
           
            if (CS.Level==1)
            {
                GM.addxp(10);
            }
            if (CS.Level == 2)
            {
                GM.addxp(25);
            }
            if (Random.Range(0, 20) == 1)
            {
                string randomitem = GM.Database.allItems[Random.Range(0, GM.Database.allItems.Count)].itemID;
                GM.playerInventory.AddItem(randomitem, 1);
                GM.InventoryUIManager.UpdateUI();
            }



            Destroy(gameObject);
           


        }
    }

    public void EfectByTurn()
    {
        gameObject.transform.GetChild(0).gameObject.SetActive(false);
        if (GM.Chars[0]==gameObject)
        {
            gameObject.transform.GetChild(0).gameObject.SetActive(true);
            if (isBurning)
            {
                burningCount--;
                CS.Health -= CS.Health * 5 / 100;
                if (burningCount >= 0)
                {
                    isBurning = false;
                }
            }

            if (isStunned)
            {
                stunCount--;
                if (stunCount >= 0)
                {
                    isStunned = false;
                }
            }

            if (isPoisoned)
            {
                poisonCount--;
                CS.Health -= (CS.maxHealth / 100) * 2;
                if (poisonCount >= 0)
                {
                    isPoisoned = false;
                }
            }
        }
        
    }
   
    public void TakeDamage(float dam, int elemantType,bool isCritik)
    {
        Debug.Log("1");
        //1 = ateş 2=buz 3=hava 4=toprak 
        // daha faza hasar = %10 
        // daha az hasar = -%10
 
        float ran = Random.Range(0, 50) * CS.Agility/5;
        if (ran < 45)
        {
            if (isCritik)
            {
                dam *= 2;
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
            dam -= (CS.Resistance / 100) * dam;
            CS.Health -= dam;
            
            
            GetComponent<Character_Stats>().PlayDamageSound(true);
        }
        else
        {
            Debug.Log("ıska");
        }
        
    }
}
