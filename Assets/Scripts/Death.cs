using System;
using UnityEngine;
using UnityEngine.Rendering;

public class Death : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    Color startColor;
    float time = 0;
    Boolean dying = false;
    Boolean playedParticle = false;
    ParticleSystem ps;

    public GameObject saveDataManager;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        startColor = spriteRenderer.color;
        ps = GetComponent<ParticleSystem>();
        time = 0;

    }


    Color blendColors(Color color1, Color color2, float t)
    {
        return new Color(
            Mathf.Lerp(color1.r, color2.r, t),
            Mathf.Lerp(color1.g, color2.g, t),
            Mathf.Lerp(color1.b, color2.b, t),
            Mathf.Lerp(color1.a, color2.a, t)
        );
    }

    public void Die()
    {
        dying = true;

    }

    void Update()
    {

        if (dying)
        {
            Rigidbody2D rb = gameObject.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            ConstantForce2D cf = gameObject.GetComponent<ConstantForce2D>();
            cf.force = Vector2.zero;
            AudioSource audioSource = GetComponent<AudioSource>();
            if (Settings.sfxOn)
            {
                if (audioSource != null && !audioSource.isPlaying && time < 0.1f)
                {
                    audioSource.Play();
                }
            }
            spriteRenderer.color = blendColors(startColor, Color.red, Math.Min(time, 0.74f) / 0.75f);
            time += Time.deltaTime;
            spriteRenderer.size = Vector2.Lerp(Vector2.one, Vector2.zero, Math.Min(time, 0.74f) / 0.75f);
            if (time > 0.55f)
            {
                if (!playedParticle)
                {
                    playedParticle = true;
                    ps.Play();

                }
            }
            if (time > 0.75f)
            {
                spriteRenderer.color = startColor;
                spriteRenderer.size = Vector2.one;
                time = 0;
                dying = false;
                playedParticle = false;
                saveDataManager.GetComponent<SaveDataManager>().Load();

            }
        }

    }
}
