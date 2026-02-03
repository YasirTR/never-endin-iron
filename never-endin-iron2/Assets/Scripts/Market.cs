using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

//Market sahnesindeki paneller arası geçişi yönetir
public class Market : MonoBehaviour
{
    [Header("Panel Grupları")]
    [SerializeField]
    [Tooltip("Ekipman Paneli, Kuşanma Listesi vb. tüm UI'ları içeren ana 'GameObject'")]
    private GameObject equipmentPanelGroup; 
    
    [SerializeField]
    [Tooltip("İstatistiklerin ve 'Puan Ver' butonlarının olduğu ana 'GameObject'")]
    private GameObject skillPointPanelGroup;

    [SerializeField]
    [Tooltip("Karakter Satın Alma Panelini içeren ana 'GameObject'")]
    private GameObject characterShopPanelGroup;

    public GameObject buyPanelGroup;
    public GameObject sellPanelGroup;

    [Header("İstatistik UI Referansları")]
    [SerializeField] private TextMeshProUGUI characterNameText;
    [SerializeField] private TextMeshProUGUI skillPointsAvailableText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI damageText;
    [SerializeField] private TextMeshProUGUI skillDamageText;
    [SerializeField] private TextMeshProUGUI resistanceText;
    [SerializeField] private TextMeshProUGUI agilityText; 
    [SerializeField] private TextMeshProUGUI criticalText; 

    [Header("İstatistik Artırma Butonları")]
    [SerializeField] private Button healthSkillButton;
    [SerializeField] private Button damageSkillButton;
    [SerializeField] private Button skillDamageSkillButton;
    [SerializeField] private Button resistanceSkillButton;
    [SerializeField] private Button agilitySkillButton; 
    [SerializeField] private Button criticalSkillButton; 
    
    private Character_Stats currentlySelectedCharacter;


    private void Awake()
    {
        GameManagerS.instance.sl.LoadCharacters();
    }

    void Start()
    {
        if (PartyManager.Instance != null)
        {
            PartyManager.Instance.OnCharacterSelected += HandleCharacterSelected;
            HandleCharacterSelected(PartyManager.Instance.GetCurrentCharacter());
        }
        else
        {
            Debug.LogError("Market sahnesinde PartyManager bulunamadı!");
        }
        
        ShowEquipmentPanel();
        
    }

    private void OnDestroy()
    {
        if (PartyManager.Instance != null)
        {
            PartyManager.Instance.OnCharacterSelected -= HandleCharacterSelected;
        }
    }
    
    private void HandleCharacterSelected(Character_Stats selectedChar)
    {
        currentlySelectedCharacter = selectedChar;
        RefreshSkillPointUI();
    }
    
    private void RefreshSkillPointUI()
    {
        if (currentlySelectedCharacter == null)
        {
            characterNameText.text = "Karakter Seçilmedi";
            skillPointsAvailableText.text = "Puan: -";
            healthText.text = "-";
            damageText.text = "-";
            skillDamageText.text = "-";
            resistanceText.text = "-";
            agilityText.text = "-";
            criticalText.text = "-";
            
            healthSkillButton.interactable = false;
            damageSkillButton.interactable = false;
            skillDamageSkillButton.interactable = false;
            resistanceSkillButton.interactable = false;
            agilitySkillButton.interactable = false;
            criticalSkillButton.interactable = false;
            return;
        }

        CharClass stats = currentlySelectedCharacter.CS;
        
        characterNameText.text = stats.Name;
        skillPointsAvailableText.text = "Kalan Puan: " + stats.StatPoint.ToString();
        healthText.text = "Can: " + stats.maxHealth.ToString("F0");
        damageText.text = "Hasar: " + stats.Damage.ToString("F0");
        skillDamageText.text = "Yetenek Hasarı: " + stats.SDamage.ToString("F0");
        resistanceText.text = "Direnç: " + stats.Resistance.ToString("F0");
        agilityText.text = "Çeviklik: " + stats.Agility.ToString("F0");
        criticalText.text = "Kritik: " + stats.Critical.ToString("F0");

        
        bool canUpgrade = (stats.StatPoint > 0);
        
        healthSkillButton.interactable = canUpgrade;
        damageSkillButton.interactable = canUpgrade;
        skillDamageSkillButton.interactable = canUpgrade;
        resistanceSkillButton.interactable = canUpgrade;
        agilitySkillButton.interactable = canUpgrade;
        criticalSkillButton.interactable = canUpgrade;
    }

    
    public void SpendSkillPoint(int skillIndex)
    {
        if (currentlySelectedCharacter == null) return;
        
        currentlySelectedCharacter.CS.UseSkillPoint(skillIndex);
        RefreshSkillPointUI();
    }


    
    public void ShowEquipmentPanel()
    {
        equipmentPanelGroup.SetActive(true);
        skillPointPanelGroup.SetActive(false);
    }

    
    public void ShowSkillPointPanel()
    {
        equipmentPanelGroup.SetActive(false);
        skillPointPanelGroup.SetActive(true);
    }

    
    public void ShowCharacterShopPanel()
    {
        buyPanelGroup.SetActive(false);
        sellPanelGroup.SetActive(false);
        characterShopPanelGroup.SetActive(true);
    }

    public void ShowBuyPanel()
    {
        buyPanelGroup.SetActive(true);
        sellPanelGroup.SetActive(false);
        characterShopPanelGroup.SetActive(false);
    }

    public void ShowSellPanel()
    {
        buyPanelGroup.SetActive(false);
        sellPanelGroup.SetActive(true);
        characterShopPanelGroup.SetActive(false);
    }
}