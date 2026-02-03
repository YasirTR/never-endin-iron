using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CharClass
{
    public string Name;
    public float Agility, Health, Damage, Resistance, Arrows, Stamina, Mana, SDamage, Exp, ReqExp, Critical,Shield, weaponDamage;
    public float maxHealth, maxArrows, maxStamina, maxMana;
    public int Type, Level = 1, StatPoint;
    public int elementalType; //1 = ates 2=buz 3=hava 4=toprak 

    public ItemData swordSlot, shieldSlot, staffSlot, bowSlot, daggerSlot, arrowSlot;
    
    
    [HideInInspector] public float baseCritical;
    [HideInInspector] public float baseDamage;
    [HideInInspector] public float baseAgility;
    
    
    public void InitializeBaseStats()
    {
        
        baseCritical = maxHealth;
        baseDamage = Damage; 
        baseAgility = Agility;
    }
    
    
    public void RecalculateStats()
    {
        Critical = baseCritical;
        Damage = baseDamage;
        Agility = baseAgility;
        
        if (swordSlot != null) 
            AddStatsFromItem(swordSlot);
        if (shieldSlot != null) 
            AddStatsFromItem(shieldSlot);
        if (staffSlot != null) 
            AddStatsFromItem(staffSlot);
        if (bowSlot != null) 
            AddStatsFromItem(bowSlot);
        if (arrowSlot != null) 
            AddStatsFromItem(arrowSlot);
        if (daggerSlot != null) 
            AddStatsFromItem(daggerSlot);
    }
    
    private void AddStatsFromItem(ItemData item)
    {
        Health += item.bonusHealth;
        Damage += item.bonusDamage;
        Agility += item.bonusAgility;
        Resistance += item.bonusResistance;
        Critical += item.bonusCritical;
    }
    
    
    
    public void GainXp(float xp)
    {
        Exp += xp;
        if (Exp >= ReqExp && Level < 11)
        {
            LevelUp();
        }
    }
    void LevelUp()
    {
        Level++;
        maxHealth *= 1.05f;
        Damage *= 1.02f;
        SDamage *= 1.025f;
        Resistance *= 1.05f;
        StatPoint += 2;
        Exp = 0f;
        switch (Level)
        {
            case 1:
                ReqExp = 50f;
                break;
            case 2:
                ReqExp = 100f;
                break;
            case 3:
                ReqExp = 150f;
                break;
            case 4:
                ReqExp = 250f;
                break;
            case 5:
                ReqExp = 400f;
                break;
            case 6:
                ReqExp = 650f;
                break;
            case 7:
                ReqExp = 800f;
                break;
            case 8:
                ReqExp = 1450f;
                break;
            case 9:
                ReqExp = 2250f;
                break;
            case 10:
                ReqExp = 3700f;
                break;
        }
    }

    public void UseSkillPoint(int skillIndex) //index: 1-Health, 2-Damage, 3-SkillDamage, 4-Resistance, 5-Agility, 6-Critical
    {
        if (StatPoint > 0)
        {
            switch (skillIndex)
            {
                case 1:
                    maxHealth *= 1.1f;
                    StatPoint--;
                    break;
                case 2:
                    Damage *= 1.04f;
                    StatPoint--;
                    break;
                case 3:
                    SDamage *= 1.05f;
                    StatPoint--;
                    break;
                case 4:
                    Resistance *= 1.1f;
                    StatPoint--;
                    break;
                case 5:
                    Agility *= 1.03f;
                    StatPoint--;
                    break;
                case 6:
                    Critical *= 1.025f;
                    StatPoint--;
                    break;
            }
        }
    }

    public void ChangeElemant(int newElement)
    {
        // 1 = ate� 2 = buz 3 = hava 4 = toprak
        elementalType = newElement;

    }
    
   
}

[System.Serializable]
public class SaveData
{
    public List<CharClass> characters = new List<CharClass>();
}
