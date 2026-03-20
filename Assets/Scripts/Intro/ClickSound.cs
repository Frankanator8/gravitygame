using UnityEngine;
using UnityEngine.EventSystems;

public class ClickSound : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void ClickedSound()
    {
        if (Settings.sfxOn)
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }
    }
}