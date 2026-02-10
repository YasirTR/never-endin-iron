using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance;

    private Dictionary<string, string> localizedText;
    public delegate void ChangeLangText();
    public event ChangeLangText OnLanguageChanged;

    private bool isReady = false;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); }
        LoadLanguage("tr");
    }

    public void LoadLanguage(string langCode)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, langCode + ".json");

        if (File.Exists(filePath))
        {
            string jsonContent = File.ReadAllText(filePath);

            Wrapper wrapper = JsonUtility.FromJson<Wrapper>(jsonContent);
            localizedText = new Dictionary<string, string>();
            foreach (var item in wrapper.items)
            {
                if (!localizedText.ContainsKey(item.key))
                    localizedText.Add(item.key, item.value);
            }

            isReady = true;
            Debug.Log(langCode + " dili baþarýyla yüklendi.");

            if (OnLanguageChanged != null) OnLanguageChanged();
        }
        else
        {
            Debug.LogError("Dil dosyasý bulunamadý! Yol: " + filePath);
        }
    }

    public string GetLocalizedValue(string key)
    {
        if (!isReady) return "Loading...";
        if (localizedText.ContainsKey(key)) return localizedText[key];
        return key; // Bulamazsa anahtarý göster
    }

    // JsonUtility için Wrapper sýnýfý (Aynýsý burada da lazým)
    [System.Serializable]
    private class Wrapper
    {
        public List<LocalizationEntry> items;
    }
}