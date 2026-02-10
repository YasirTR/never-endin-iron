using System.Collections.Generic;
using UnityEngine;
using System.IO; // Dosya iþlemleri için þart

[System.Serializable]
public class LocalizationEntry
{
    public string key;
    public string value;
}

[CreateAssetMenu(fileName = "NewLanguage", menuName = "Localization/Language Data")]
public class LanguageData : ScriptableObject
{
    public string languageCode; // örn: tr, en
    public List<LocalizationEntry> entries;

    // JSON formatý için sarmalayýcý (Wrapper) sýnýf
    [System.Serializable]
    private class Wrapper
    {
        public List<LocalizationEntry> items;
    }

    // Editörde sað týklayýp çalýþtýracaðýmýz fonksiyonlar
    [ContextMenu("Save to JSON")]
    public void SaveToJSON()
    {
        Wrapper wrapper = new Wrapper { items = entries };
        string json = JsonUtility.ToJson(wrapper, true); // true = okunabilir format

        // Dosya yolu: Assets/StreamingAssets/tr.json
        string path = Path.Combine(Application.streamingAssetsPath, languageCode + ".json");

        File.WriteAllText(path, json);
        Debug.Log("JSON Kaydedildi: " + path);
    }

    [ContextMenu("Load from JSON")]
    public void LoadFromJSON()
    {
        string path = Path.Combine(Application.streamingAssetsPath, languageCode + ".json");

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            Wrapper wrapper = JsonUtility.FromJson<Wrapper>(json);
            entries = wrapper.items;
            Debug.Log("JSON Yüklendi ve Listeye Aktarýldý.");
        }
        else
        {
            Debug.LogError("Dosya bulunamadý: " + path);
        }
    }
}