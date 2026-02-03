using System.Collections.Generic;
using UnityEngine;


//karakterin kuşanmış olduğu 6 slotu yöneten ana panel scripti

public class EquipmentPanel_UI : MonoBehaviour
{
    public List<EquippedItemSlot_UI> equipmentSlots;

    void Start()
    {
        if (PartyManager.Instance == null)
        {
            Debug.LogError("Sahneye bir PartyManager eklenmemiş!");
            return;
        }

        
        PartyManager.Instance.OnCharacterSelected += HandleCharacterSelected;
        
        PartyManager.Instance.OnEquipmentChanged += HandleEquipmentChanged;
        
        HandleCharacterSelected(PartyManager.Instance.GetCurrentCharacter());
    }

    private void OnDestroy()
    {
        if (PartyManager.Instance != null)
        {
            PartyManager.Instance.OnCharacterSelected -= HandleCharacterSelected;
            PartyManager.Instance.OnEquipmentChanged -= HandleEquipmentChanged;
        }
    }
    
    
    private void HandleCharacterSelected(Character_Stats selectedChar)
    {
        RefreshPanel(selectedChar);
    }

    
    private void HandleEquipmentChanged()
    {
        RefreshPanel(PartyManager.Instance.GetCurrentCharacter());
    }

    
    public void RefreshPanel(Character_Stats activeCharacter)
    {
        if (activeCharacter == null)
        {
            
            foreach (var slot in equipmentSlots)
            {
                slot.SetVisibility(false);
                slot.UpdateSlot(null);
            }
            return;
        }
        
        CharClass stats = activeCharacter.CS;
        int characterType = stats.Type; // (1=Savaşçı, 2=Büyücü, 3=Okçu, 4=Suikastçi)

        
        foreach (EquippedItemSlot_UI slot in equipmentSlots)
        {
            ItemData itemToShow = null;
            bool isSlotRelevant = false;

            
            switch (slot.slotTypeToDisplay)
            {
                case EquipmentSlotType.Sword:
                    isSlotRelevant = (characterType == 1);
                    itemToShow = stats.swordSlot;
                    break;
                case EquipmentSlotType.Shield:
                    isSlotRelevant = (characterType == 1);
                    itemToShow = stats.shieldSlot;
                    break;
                case EquipmentSlotType.Staff:
                    isSlotRelevant = (characterType == 2);
                    itemToShow = stats.staffSlot;
                    break;
                case EquipmentSlotType.Bow:
                    isSlotRelevant = (characterType == 3);
                    itemToShow = stats.bowSlot;
                    break;
                case EquipmentSlotType.Arrow:
                    isSlotRelevant = (characterType == 3);
                    itemToShow = stats.arrowSlot;
                    break;
                case EquipmentSlotType.Dagger:
                    isSlotRelevant = (characterType == 4);
                    itemToShow = stats.daggerSlot;
                    break;
            }

            
            slot.SetVisibility(isSlotRelevant);

            
            if (isSlotRelevant)
            {
                slot.UpdateSlot(itemToShow);
            }
        }
    }
}
