using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.UI;
using TMPro;

public class YasirAbalityScript : MonoBehaviour
{
    public GameManagerS gm;
    public CharClass cs;
    public Animator anim;
    public GameObject panel;
    int type;
    public Sprite AbilitySprite;
    public Image[] skillIcons; 
    public Sprite[] Button1;
    public Sprite[] Button2;
    public Sprite[] Button3;
    public Sprite[] Button4;
    public Sprite[] Button5;
    public Transform waitbutton;
    public TextMeshProUGUI infoText;
    LocalizationManager LM;
    void Start()
    {
        LM = LocalizationManager.Instance;
     
        
    }

    public void StartStandartAttack()
    {
        StartCoroutine(StandartAttack());
        panel.SetActive(false);
    }

    public void StartAbility1()
    {
        StartCoroutine(Abality1());
        panel.SetActive(false);
    }
    public void StartAbility2()
    {
        StartCoroutine(Abality2());
        panel.SetActive(false);
    }
    public void StartAbility3()
    {
        StartCoroutine(Abality3());
        panel.SetActive(false);
    }
    public void StartAbility4()
    {
        StartCoroutine(Abality4());
        panel.SetActive(false);
    }
    public void GiveInfo(int index)
    {
        infoText.transform.parent.gameObject.SetActive(true);
        if (index!=0)
        {
            infoText.gameObject.transform.parent.position = skillIcons[index-1].
                transform.position + new Vector3(0, 150, 0);
        }
        else
        {
            infoText.gameObject.transform.parent.position = skillIcons[index]
                .transform.position + new Vector3(-100, 100, 0);
        }
            switch (index)
            {
                case 0:
                    infoText.gameObject.transform.parent.position = waitbutton.position + new Vector3(-100, 100, 0);
                    infoText.text = LM.GetLocalizedValue("wait1");
                    switch (cs.Type)
                    {
                        case 1:
                            infoText.text += "Stamina+" + ((cs.Resistance * 1.2f) + 5 + cs.Level * 2);
                            break;
                        case 2:
                            infoText.text += "Mana+" + ((cs.Resistance * 1.2f) + 10 + cs.Level * 2);
                            break;
                        case 3:
                            int o2 = 0;
                            if (cs.Level > 5)
                            {
                                int oo = cs.Level % 5;
                                o2 = cs.Level;
                                o2 -= oo;
                                o2 /= 5;

                            }
                            else
                            {
                                o2 = 1;
                            }

                            infoText.text += LM.GetLocalizedValue("wait2") + o2;
                            break;
                        case 4:
                            infoText.text += LM.GetLocalizedValue("wait3");
                            break;

                        default: break;
                    }

                    break;
                case 1:
                    infoText.text = LM.GetLocalizedValue("Attack") + cs.Damage;
                    break;
                case 2:
                    switch (cs.Type)
                    {
                        case 1:
                            int damageMultiplier;
                            if (cs.Stamina < 25f)
                                damageMultiplier = 2;
                            else
                            {
                                damageMultiplier = (int)(cs.Stamina / 25f) + 1;
                            }

                            infoText.text = LM.GetLocalizedValue("Powered Attack") + ((cs.Damage + cs.SDamage + cs.weaponDamage) * damageMultiplier);
                            break;
                        case 2:
                            infoText.text = LM.GetLocalizedValue("FireBall") + (0.5f * (cs.SDamage + cs.weaponDamage));
                            break;
                        case 3:
                            infoText.text = LM.GetLocalizedValue("MultiArrows") + ((cs.Arrows * cs.SDamage + cs.weaponDamage) / 2);
                            break;
                        case 4:
                            infoText.text = LM.GetLocalizedValue("SneakAttack") + cs.Damage + " x2";
                            break;
                    }
                    break;
                case 3:

                    switch (cs.Type)
                    {
                        case 1:
                            infoText.text = LM.GetLocalizedValue("Shield") + cs.SDamage;
                            break;
                        case 2:
                            infoText.text = LM.GetLocalizedValue("lightening") + (cs.SDamage * 2);
                            break;
                        case 3:
                            infoText.text = LM.GetLocalizedValue("DoubleAttack") + (cs.weaponDamage);
                            break;
                        case 4:
                            infoText.text = LM.GetLocalizedValue("Hide");
                            break;
                    }
                    break;
                case 4:

                    switch (cs.Type)
                    {
                        case 1:
                            infoText.text = LM.GetLocalizedValue("Shield2") + (cs.Damage + cs.weaponDamage);
                            break;
                        case 2:
                            infoText.text = LM.GetLocalizedValue("FireArea") + (cs.SDamage / 2);
                            break;
                        case 3:

                            infoText.text = LM.GetLocalizedValue("PoisonArrow") + (cs.weaponDamage);
                            break;
                        case 4:
                            infoText.text = LM.GetLocalizedValue("Hide");
                            break;
                    }
                    break;
                case 5:

                    switch (cs.Type)
                    {
                        case 1:
                            infoText.text = LM.GetLocalizedValue("Wild");
                            break;
                        case 2:
                            infoText.text = LM.GetLocalizedValue("Heal") + cs.SDamage;
                            break;
                        case 3:
                            infoText.text = LM.GetLocalizedValue("ArrowRain") + (((cs.Damage + cs.weaponDamage
                                + cs.SDamage) * cs.Arrows) / gm.enemyCount);
                            break;
                        case 4:
                            infoText.text = LM.GetLocalizedValue("DeadAttack") + cs.Damage * 2;
                            break;
                    }
                    break;
                default: break;
            }
    }
    public void ExitInfo()
    {
        infoText.transform.parent.gameObject.SetActive(false);
    }
    public IEnumerator StandartAttack()
    {
        anim.SetTrigger("Attack");
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Animator>().SetTrigger("DamageTaken");
        gm.Chars[0].GetComponent<Char_Controlller>().attack();

    }
    //public int Type; // 1=Sava���, 2=B�y�c�, 3=Ok�u, 4=Suikast�
    public void WaitAbality()
    {
        
        switch (type)
        {
            case 1:
                cs.Stamina += (cs.Resistance * 1.2f) + 5 + cs.Level * 2;
                if (cs.Stamina>cs.maxStamina)
                {
                    cs.Stamina = cs.maxStamina;
                }
                break;
            case 2:
                cs.Mana+= (cs.Resistance * 1.2f) + 10+cs.Level * 2;
                break;
            case 3:
                int oo = cs.Level % 5; ;
                int o2 = cs.Level;
                o2 -= oo;
                o2 /= 5;
                cs.Arrows += 1+o2;
                Debug.Log(1 + o2);
                break;
            default:
                Debug.Log("waitAbality");
                break;
        }
        gm.NextChar();
    }
    public IEnumerator Abality1()
    {
        anim.SetTrigger("Attack");
        Debug.Log("waittime:" + anim.GetCurrentAnimatorStateInfo(0).length);
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Animator>().SetTrigger("DamageTaken");
        switch (type)
        {
            case 1://savascı
                if (cs.Stamina > 0f)
                {
                    int damageMultiplier;
                    if (cs.Stamina < 25f)
                        damageMultiplier = 2;
                    else
                    {
                        damageMultiplier = (int)(cs.Stamina / 25f) + 1;
                    }
                    bool cri = Random.Range(0, 10) < cs.Critical ? true : false;
                    gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().TakeDamage(
                         (cs.Damage + cs.SDamage+cs.weaponDamage) * damageMultiplier, cs.elementalType,cri);
                    cs.Stamina = 0f;
                    gm.NextChar();
                }
                break;
           //B�y�c�
            case 2:
                // fire ball
                if (cs.Mana>25)
                {
                    bool cri = Random.Range(0, 10) < cs.Critical ? true : false;
                    gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().TakeDamage
                        (0.5f * cs.SDamage + cs.weaponDamage, cs.elementalType, cri);
                    gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().isBurning = true;
                    gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().burningCount = 2;
                    cs.Mana -= 25;
                    
                    gm.NextChar();
                }
                break;
            case 3://Ok�u �oklu ok
                if (cs.Arrows > 0)
                {
                    float damage = (cs.Arrows * cs.SDamage + cs.weaponDamage) / 2;
                    bool cri = Random.Range(0, 10) < cs.Critical ? true : false;
                    gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().TakeDamage
                        (damage, cs.elementalType, cri);                   
                    gm.NextChar();
                    cs.Arrows = 0;
                }
                break;
            case 4:
                // rasgele 2 sald�r�
                List<int> attackturn = new List<int>();
                attackturn.Add(Random.Range(1, 5));
                attackturn.Add(Random.Range(1, 5));
                gm.Chars[0].GetComponent<Char_Controlller>().attackTurn = new List<int>(attackturn);
                gm.NextChar();
                break;

            default:

                break;
        }
        
    }
    public void OnEnable()
    {
        if (gm==null)
        {
            gm = GameManagerS.instance;
        }
        
        cs = gm.Chars[0].GetComponent<Char_Controlller>().CS;
        anim = gm.Chars[0].GetComponent<Animator>();
        type = cs.Type;
        UpdateSkillIcons();
    }

    void UpdateSkillIcons()
    {
      
        if (cs == null)
        {
            Debug.LogWarning("Karakter referansı atanmadı!");
            return;
        }

        Sprite[] aktifSpriteSet = null;

        switch (cs.Type)
        {
            case 1:
                aktifSpriteSet = Button1;
                break;
            case 2:
                aktifSpriteSet = Button2;
                break;
            case 3:
                aktifSpriteSet = Button3;
                break;
            case 4:
                aktifSpriteSet = Button4;
                break;
            default:
                Debug.LogWarning("Bilinmeyen karakter tipi!");
                return;
        }

        for (int i = 0; i < skillIcons.Length; i++)
        {
            if (i < aktifSpriteSet.Length)
                skillIcons[i].sprite = aktifSpriteSet[i];
        }
    }

  
    public IEnumerator Abality2()
    {
        anim.SetTrigger("Attack");
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Animator>().SetTrigger("DamageTaken");
        switch (type)
        {
            case 1://Sava��� kalkan a�ma
                if (cs.Stamina > 5f)
                {
                    //dost karakter se�me eklenecek
                    cs.Shield += cs.SDamage;
                    gm.Chars[0].GetComponent<Char_Controlller>().isShieldActive = true;
                    cs.Stamina -= 5f;
                    gm.NextChar();
                }
                break;
            //B�y�c�
            case 2:
                // yıldırım
                if (cs.Mana > 25)
                {
                    bool cri = Random.Range(0, 10) < cs.Critical ? true : false;
                    gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().TakeDamage
                        (2 * cs.SDamage + cs.weaponDamage, cs.elementalType, cri);
                   GameObject[] closest = FindClosestTwoObjects(gm.Chars[0].GetComponent<Char_Controlller>().selectE.transform);
                    for (int i = 0; i < closest.Length; i++)
                    {
                      
                        closest[i].GetComponent<Enemy_Controller>().TakeDamage(cs.SDamage + cs.weaponDamage,
                            cs.elementalType, cri);
                    }
                    cs.Mana -= 25;
                    gm.NextChar();
                }
                break;
            
            case 3://Ok�u �ifte ok
                if (cs.Arrows >= 2)
                {
                    bool cri = Random.Range(0, 10) < cs.Critical ? true : false;
                    gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().TakeDamage
                        (cs.Damage + cs.weaponDamage + cs.SDamage,cs.elementalType, cri);
                    gm.Chars[0].GetComponent<Char_Controlller>().attackRandomEnemy(cs.SDamage + cs.Damage + cs.weaponDamage);
                    cs.Arrows -= 2;
                    gm.NextChar();
                }
                break;
            case 4:
                // critik hasar ve �eviklik art���
                cs.Agility *= 1.35f;
                cs.Critical *= 1.35f;
                gm.Chars[0].GetComponent<Char_Controlller>().upgradeTurn = 6;
                gm.NextChar();
                break;
            default:

                break;
        }
    }

    public IEnumerator Abality3()
    {
        anim.SetTrigger("Attack");
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Animator>().SetTrigger("DamageTaken");
        switch (type)
        {
            case 1://Sava��� kalkan sald�r�s�
                if (cs.Stamina > 25f)
                {
                    bool cri1 = Random.Range(0, 10) < cs.Critical ? true : false;
                    int ran = Random.Range(0, 10);
                   
                    if (ran>=7)
                    {
                        
                        gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().isStunned = true;                        
                        gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().TakeDamage
                            (cs.Damage + cs.weaponDamage, cs.elementalType, cri1);
                    }
                    else
                    {
                        //Sersemletemezse critik vurucak m� ?                      
                        gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().TakeDamage
                            (cs.Damage + cs.weaponDamage, cs.elementalType, false);
                                             
                    }
                    cs.Stamina -= 25f;
                    gm.NextChar();
                }

                break;
            //B�y�c�
            case 2:
                // ate� alan�

                if (cs.Mana > 25)
                {
                    gm.Chars[0].GetComponent<Char_Controlller>().fireArea.SetActive(true);
                    cs.Mana -= 25;
                    gm.NextChar();
                }
                break;
            case 3://Ok�u zehirli ok
                if (cs.Arrows >= 1)
                {
                    bool cri1 = Random.Range(0, 10) < cs.Critical ? true : false;
                    gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().TakeDamage(
                        (cs.Damage + cs.SDamage + cs.weaponDamage) / 2, cs.elementalType, cri1);
                    gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>()
                        .isPoisoned = true;
                    cs.Arrows--;
                    gm.NextChar();
                }
                
                break;
            case 4:
                //�ifte sald�r�
                float damage = cs.Damage + cs.weaponDamage + cs.SDamage;
                 bool cri = Random.Range(0, 10) < cs.Critical ? true : false;
                gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>().
                    TakeDamage(damage, cs.elementalType, cri);
                gm.Chars[0].GetComponent<Char_Controlller>().attackRandomEnemy(damage / 2);

                gm.NextChar();
                break;
            default:

                break;
        }
    }
    public IEnumerator Abality4()
    {
        anim.SetTrigger("Attack");
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Animator>().SetTrigger("DamageTaken");
        switch (type)
        {
            case 1://Sava��� vah�i
                if (cs.Stamina > 50f)
                {
                    if (!gm.Chars[0].GetComponent<Char_Controlller>().wildBuffActive)
                    {                
                        cs.Damage *= 1.35f;
                        cs.Critical *= 1.35f;
                        gm.Chars[0].GetComponent<Char_Controlller>().wildBuffActive = true;
                    }
                    else
                    {
                        gm.Chars[0].GetComponent<Char_Controlller>().wildBuffCounter = 2;
                    }
                    gm.NextChar();
                }
                
                break;
            //B�y�c�
            case 2:
                // �ifa
                if (cs.Mana > 25)
                {
                    cs.Health += cs.SDamage;
                    cs.Mana -= 25;
                    gm.NextChar();
                }
                break;
            case 3://Ok�u ok ya�muru
                if (cs.Arrows > gm.enemyCount)
                {
                    float damage = ((cs.Damage + cs.weaponDamage + cs.SDamage) * cs.Arrows) / gm.enemyCount;
                    for (int i = 0; i < gm.Chars.Count; i++)
                    {
                        if (gm.Chars[i].CompareTag("Enemy"))
                        {
                            bool cri = Random.Range(0, 10) < cs.Critical ? true : false;
                            gm.Chars[i].GetComponent<Enemy_Controller>().TakeDamage(damage, cs.elementalType, cri);
                        }
                    }
                    cs.Arrows = 0f;
                    gm.NextChar();
                }
                break;

            case 4:
                if (cs.Mana > 25)
                {
                   
                    Enemy_Controller Enemycs = gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Enemy_Controller>();
                    if (Enemycs.CS.maxHealth/Enemycs.CS.Health<=0.25f)
                    {
                        Enemycs.CS.Health = 0;
                    }
                    else
                    {
                        bool cri = Random.Range(0, 10) < cs.Critical ? true : false;
                        Enemycs.TakeDamage(cs.Damage + cs.weaponDamage * 3, cs.elementalType, cri);
                    }
                    gm.NextChar();
                }
                break;
            default:

                break;
        }
    }
    public IEnumerator Abality5()
    {
        anim.SetTrigger("Attack");
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Animator>().SetTrigger("DamageTaken");
        Debug.Log("Yetenek 5:" + type);
        cs = gm.Chars[0].GetComponent<Character_Stats>().CS;
        type = cs.Type;
        switch (type)
        {
            //B�y�c�
            case 2:
                // �ifa
                if (cs.Mana > 25)
                {
                    //dost karakter se�me eklenecek
                    cs.Health += cs.SDamage;
                    cs.Mana -= 25;
                    gm.NextChar();
                }
                break;

            default:

                break;
        }
    }
    public IEnumerator Abality6()
    {
        anim.SetTrigger("Attack");
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(anim.GetCurrentAnimatorStateInfo(0).length);
        gm.Chars[0].GetComponent<Char_Controlller>().selectE.GetComponent<Animator>().SetTrigger("DamageTaken");
        cs = gm.Chars[0].GetComponent<Character_Stats>().CS;
        type = cs.Type;
        switch (type)
        {
            //B�y�c�
            case 2:
                // �ifa
                if (cs.Mana > 25)
                {
                    //dost karakter se�me eklenecek
                   cs.Shield += cs.SDamage;
                    cs.Mana -= 25;
                    gm.NextChar();
                }
                break;

            default:

                break;
        }
    }
    GameObject[] FindClosestTwoObjects(Transform pos)
    {
        // Fiziksel alan i�inde �ak��an t�m collider�lar� bul
        Collider[] colliders = Physics.OverlapSphere(pos.position, 100);

        // Tag'e g�re filtrele
        var taggedObjects = colliders
            .Select(c => c.gameObject)
            .Where(go => go.CompareTag("Enemy"))
            .ToList();

        // E�er yeterince obje yoksa
        if (taggedObjects.Count == 0)
            return new GameObject[0];

        // Mesafeye g�re s�rala
        var ordered = taggedObjects
            .OrderBy(go => Vector3.Distance(transform.position, go.transform.position))
            .Take(2) // En yak�n 2 tanesini al
            .ToArray();

        return ordered;
    }
}
