using UnityEngine;
using UnityEngine.UI;
using TMPro;


//Karakterin o an ne kuşandığını gösteren bir slotu yönetir
public class EquippedItemSlot_UI : MonoBehaviour
{
    [Header("Slotun Amacı")]
    public EquipmentSlotType slotTypeToDisplay;

    [Header("UI Bağlantıları")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemNameText;
    
    [SerializeField] private GameObject emptySlotVisuals; 
    [SerializeField] private GameObject filledSlotVisuals; 

   
    public void UpdateSlot(ItemData item)
    {
        // 1. Eşya verisi yok mu (null mu)?
        if (item == null)
        {
            // Eşya yoksa (veya slot bu sınıfa ait değilse)
            if (emptySlotVisuals != null) emptySlotVisuals.SetActive(true);
            if (filledSlotVisuals != null) filledSlotVisuals.SetActive(false);
            
            if (itemIcon != null) itemIcon.enabled = false;
            if (itemNameText != null) itemNameText.text = "Boş";
        }
        else
        {
            if (emptySlotVisuals != null) emptySlotVisuals.SetActive(false);
            if (filledSlotVisuals != null) filledSlotVisuals.SetActive(true);
            
            if (itemIcon != null)
            {
                if (item.icon != null)
                {
                    itemIcon.sprite = item.icon;
                    itemIcon.enabled = true;
                }
                else
                {
                    itemIcon.enabled = false;
                }
            }
            
            if (itemNameText != null)
            {
                itemNameText.text = item.itemName;
            }
        }
    }

    
    public void SetVisibility(bool isVisible)
    {
        gameObject.SetActive(isVisible);
    }
}
