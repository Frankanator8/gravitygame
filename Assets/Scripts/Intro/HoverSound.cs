using UnityEngine;
using UnityEngine.EventSystems;

public class HoverSound : MonoBehaviour, IPointerEnterHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void OnPointerEnter(PointerEventData eventData)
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