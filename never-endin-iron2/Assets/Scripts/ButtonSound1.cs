using System;
using UnityEngine;

public class ButtonSound1 : MonoBehaviour
{
    public AudioSource audioSource;
    

    public void OnClick()
    {
        audioSource.Play();
    }
}
