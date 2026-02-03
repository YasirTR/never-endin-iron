using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private bool saveFound = false;
    public void ExitButton()
    {
        Application.Quit();
    }

    public void clearSaves(int saveslot)
    {
        PlayerPrefs.SetInt("isSlotActive" + saveslot, 0);
    }

    public void LoadButton(int saveslot)
    {
        PlayerPrefs.SetInt("saveslot", saveslot);
        Debug.Log("isslot active"+PlayerPrefs.GetInt("isSlotActive" + saveslot));
        Debug.Log("last level:" + PlayerPrefs.GetInt("lastlevel" + saveslot));
        if (PlayerPrefs.GetInt("isSlotActive"+saveslot)==0)
        {
            SceneManager.LoadScene("CharacterCreation");
        }
        else
        {
            SceneManager.LoadScene(PlayerPrefs.GetInt("lastlevel"+saveslot));
        }
    }
}
