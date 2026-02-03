using System;
using UnityEngine;

public class BossSound : MonoBehaviour
{
    public AudioSource audioSource;
    
    private void Awake()
    {
        audioSource.volume = 4.0f;
        audioSource.Play();
        if (audioSource.isPlaying)
        {
            Debug.Log("Boss sound is already playing");
        }
    }
    
}
