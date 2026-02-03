using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class InventorySlot_UI : MonoBehaviour
{
    private GameManagerS gManager;
    
    [Header("UI Elemanları")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI amountText;
    [SerializeField] private Button slotButton;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemDescriptionText; 
    
    private InventorySlot currentSlotData;
    private PlayerInventory playerInventory;

    
    private void Start()
    {
        gManager = GameManagerS.instance;
    }

    public void Setup(InventorySlot slotData, PlayerInventory inv)
    {
        currentSlotData = slotData;
        playerInventory = inv;
        
        if (currentSlotData.item.isStackable && currentSlotData.amount > 1)
        {
            amountText.text = currentSlotData.amount.ToString();
            amountText.enabled = true;
        }
        else
        {
            amountText.enabled = false;
        }
        if (currentSlotData.item.icon != null)
        {
            itemIcon.sprite = currentSlotData.item.icon;
            itemIcon.enabled = true;
        }
        else
        {
            itemIcon.sprite = null;
            itemIcon.enabled = false;
        }
        
        if (itemNameText != null) itemNameText.text = currentSlotData.item.itemName;
        if (itemDescriptionText != null) itemDescriptionText.text = currentSlotData.item.description;
        
        slotButton.onClick.RemoveAllListeners();
        slotButton.onClick.AddListener(OnSlotClicked);
        
        RefreshButtonState();
    }
    
    public void RefreshButtonState()
    {
        if (currentSlotData == null)
        {
            slotButton.interactable = false;
            return;
        }

        ItemData item = currentSlotData.item;
        
        if (item.itemType == ItemType.Potion)
        {
            slotButton.interactable = true;
            return;
        }
        
        if (item.itemType == ItemType.Equipment)
        {
            Character_Stats activeChar = PartyManager.Instance.GetCurrentCharacter();
            if (activeChar == null)
            {
                slotButton.interactable = false;
                return;
            }
            bool canEquip = (item.requiredClassType == 0 || item.requiredClassType == activeChar.CS.Type);
            slotButton.interactable = canEquip;
            return;
        }
        
        slotButton.interactable = false;
    }
    
    private void OnSlotClicked()
    {
        if (currentSlotData == null) return;
        ItemData item = currentSlotData.item;
        CharClass charStats = gManager.Chars[0].GetComponent<Character_Stats>().CS;
        Char_Controlller charController = gManager.Chars[0].GetComponent<Char_Controlller>();

        if (item.itemType == ItemType.Potion)
        {
            Debug.Log(item.itemName + " kullanıldı!");
            if (item.itemID == "potion_health")
            {
                charStats.Health += item.healthRegen;
                charStats.Health = Mathf.Clamp(charStats.Health, 0, charStats.maxHealth);
                playerInventory.RemoveItem(item, 1);
            }
            else if (item.itemID == "potion_mana")
            {
                switch (charStats.Type)
                {
                    case 1://savaşçıysa
                        charStats.Stamina += 50f;
                        charStats.Stamina = Mathf.Clamp(charStats.Stamina, 0, charStats.maxStamina);
                        playerInventory.RemoveItem(item, 1);
                        break;
                    case 2://büyücüyse
                        charStats.Mana += 50f;
                        charStats.Mana = Mathf.Clamp(charStats.Mana, 0, charStats.maxMana);
                        playerInventory.RemoveItem(item, 1);
                        break;
                    default:
                        Debug.Log("Bu iksir bu karakter sınıfında kullanılamaz.");
                        break;
                }
                
            }
            else if (item.itemID == "potion_bull")
            {
                if (!charController.bullPotActive)
                {
                    charStats.Damage *= 1.25f;
                    charStats.SDamage *= 1.25f;
                    charController.bullPotActive = true;
                }
                else
                {
                    charController.bullPotCounter = 5;
                }
                playerInventory.RemoveItem(item, 1);
            }
            
            else if (item.itemID == "potion_invisibility")
            {
                if (!charController.invPotActive)
                {
                    charStats.Agility *= 1.3f;
                    charController.invPotActive = true;
                }
                else
                {
                    charController.invPotCounter = 5;
                }
                playerInventory.RemoveItem(item, 1);
            }
            
        }
        else if (item.itemType == ItemType.Equipment)
        {
            PartyManager.Instance.EquipItem(item);
        }
    }
}