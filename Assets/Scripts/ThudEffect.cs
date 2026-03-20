using UnityEngine;

public class ThudEffect : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (Settings.sfxOn)
        {
                    if (collision.relativeVelocity.magnitude > 5f)
        {
            // Play thud sound effect
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.Play();
            }

            // Optionally, you can add visual effects here
            // e.g., instantiate a particle effect at the collision point
        }
        }

    }
}
