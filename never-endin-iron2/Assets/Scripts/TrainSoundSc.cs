using UnityEngine;
using UnityEngine.SceneManagement;

public class TrainSoundSc : MonoBehaviour
{
    public static TrainSoundSc Instance; 
    public AudioSource audioSource;
    
    void Awake()
    {
     
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
            SceneManager.sceneLoaded += OnSceneLoaded;
            PlayTrainSound(SceneManager.GetActiveScene());
        }
        else 
        {
            Destroy(gameObject);
        }
    }

   
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayTrainSound(scene);
    }
    
    public void PlayTrainSound(Scene currentScene)
    {
        string currentSceneName = currentScene.name;
        
        
        if (currentSceneName == "MainMenu" || 
            currentSceneName == "Level1Vagon" || currentSceneName == "Level1Boss" || 
            currentSceneName == "Level2Vagon" || currentSceneName == "Level2Boss" ||
            currentSceneName == "Level3Vagon" || currentSceneName == "Level3Boss" || 
            currentSceneName == "Level4Boss" || currentSceneName == "Level4Vagon" ||
            currentSceneName == "Level5Vagon" || currentSceneName == "Level5Boss" || 
            currentSceneName == "MarketVagon")
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else 
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
    
    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}
