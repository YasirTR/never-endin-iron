using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class EnvanterSC: MonoBehaviour
{
    public GameObject EnvanterPanel;
    public bool panelActive = false;
    void Start()
    {
        EnvanterPanel.SetActive(false);
        
    }
    
    public void EnvanterButon()
    {
        panelActive = !panelActive;
        EnvanterPanel.SetActive(panelActive);
    }
    
}
