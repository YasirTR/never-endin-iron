using UnityEngine;
using TMPro;

//marketteki para sayacını günceller
[RequireComponent(typeof(TextMeshProUGUI))]
public class Money_UI_Updater : MonoBehaviour
{
    private TextMeshProUGUI moneyText;
    private PlayerInventory playerInventory;

    void Start()
    {
        moneyText = GetComponent<TextMeshProUGUI>();
        
        
        playerInventory = FindObjectOfType<PlayerInventory>();
        
        if (playerInventory != null)
        {
            playerInventory.OnMoneyChanged += UpdateMoneyText;
            
            UpdateMoneyText(playerInventory.playerMoney);
        }
        else
        {
            Debug.LogError("Money_UI_Updater: Sahnede PlayerInventory bulunamadı!", this);
            moneyText.text = "HATA";
        }
    }

    private void OnDestroy()
    {
        if (playerInventory != null)
        {
            playerInventory.OnMoneyChanged -= UpdateMoneyText;
        }
    }
    
    void UpdateMoneyText(int newAmount)
    {
        if (moneyText != null)
        {
            moneyText.text = newAmount.ToString();
        }
    }
}