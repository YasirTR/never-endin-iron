using UnityEngine;
using UnityEngine.UI;
public class ButtonSoundSC : MonoBehaviour
{

    public AudioSource audioSource;
    public AudioClip clickSound;

    void Start()
    {
        GameObject sm = GameObject.Find("SoundManager");
        if (sm != null)
        {
            audioSource = sm.GetComponent<AudioSource>();
        }
            

        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(ClickSound);
            
        }
            
    }
    
    

    void ClickSound()
    {
        
       
       if (audioSource != null && clickSound != null)
       {
           audioSource.PlayOneShot(clickSound);
           Debug.Log("sesgeldi");
       }
       
       //audioSource.PlayOneShot(clickSound);
       Debug.Log("sesgeldi");
            
    }
}

