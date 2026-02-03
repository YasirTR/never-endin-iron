using System;
using UnityEngine;
using UnityEngine.UI;
public class MenuSound: MonoBehaviour
{
    public AudioSource MenuSource;
    public GameObject MainPanel;

    private void Awake()
    {
        MenuSource.Play();
    }

    void Start()
    {
        MenuSource = GetComponent<AudioSource>();
        MenuSource.playOnAwake = true;
        MenuSource.loop = true;
        
    }

    void Update()
    {
        if (!MainPanel.activeSelf)
        {
            MenuSource.Stop();
        }
    }
}
