using UnityEngine;
using UnityEngine.UI;


[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]
[System.Serializable]
public class ItemData : ScriptableObject
{
    public string itemID;
    public string itemName;
    [TextArea(3, 5)] public string description;

    public Sprite icon;
    public GameObject itemPrefab;
    
    public ItemType itemType;
    public ItemElement itemElement;

    public float damage, resistance, healthRegen;
    public int price;
    public bool isStackable;
    
    [Header("Ekipman Bilgileri")]
    
    public EquipmentSlotType equipmentSlotType; 

    
    //0=Herkes, 1=Savaşçı, 2=Büyücü, 3=Okçu, 4=Suikastçi
    public int requiredClassType;

   
    public float bonusHealth;
    public float bonusDamage;
    public float bonusAgility;
    public float bonusResistance;
    public float bonusCritical;
   
}

public enum EquipmentSlotType
{
    None,
    Sword,
    Shield,
    Staff,
    Bow,
    Arrow,
    Dagger
}

public enum ItemType
{
    Equipment,
    Potion
}



public enum ItemElement
{
    None,
    Fire,
    Ice,
    Air,
    Earth
}
