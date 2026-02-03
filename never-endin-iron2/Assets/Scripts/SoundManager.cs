using UnityEngine;

public class SoundManager : MonoBehaviour
{
    private static SoundManager manager;
    //SoundManageri her kodda bulsun
    void Awake()
    {
        if (manager == null)
        {
            DontDestroyOnLoad(gameObject);
            
        }

        
        
    }
}