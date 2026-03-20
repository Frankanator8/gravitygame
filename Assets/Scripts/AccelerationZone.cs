using System.Collections.Generic;
using UnityEngine;

public enum AccelerationType
{
    Acceleration,
    ConstantVelocity,
    Viscous,
    Directional
}

public enum DirectionalType
{
    Up,
    Down,
    Left,
    Right
}

public class AccelerationZone : MonoBehaviour
{
    public AccelerationType accelerationType;
    public DirectionalType directionalType;
    public float strength = 5f;
    public List<GameObject> affectedObjects = new List<GameObject>();
    public List<Vector2> lastVelocities = new List<Vector2>();



    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Rigidbody2D>() != null)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                affectedObjects.Add(collision.gameObject);
                lastVelocities.Add(Vector2.zero);
                if (Settings.sfxOn)
                {
                    if (accelerationType == AccelerationType.Acceleration)
                {
                    AudioSource audioSource = GetComponent<AudioSource>();
                    if (audioSource != null)
                    {
                        audioSource.Play();
                    } 
                }
                }

            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Rigidbody2D>() != null)
        {
            lastVelocities.RemoveAt(affectedObjects.IndexOf(collision.gameObject));
            affectedObjects.Remove(collision.gameObject);
            collision.gameObject.GetComponent<Rigidbody2D>().linearDamping = 0f;
            collision.gameObject.GetComponent<GravityBehavior>().enabled = true;

        }
    }

    void FixedUpdate()
    {
        for (int i = 0; i < affectedObjects.Count; i++)
        {
            if (affectedObjects[i] == null)
            {
                affectedObjects.RemoveAt(i);
                lastVelocities.RemoveAt(i);
                i--;
                continue;
            }
            Rigidbody2D rb = affectedObjects[i].GetComponent<Rigidbody2D>();
            Vector2 force = Vector2.zero;
            Vector2 acceleration = (rb.linearVelocity - lastVelocities[i]) / Time.fixedDeltaTime;
            if (accelerationType == AccelerationType.Acceleration)
            {
                force = rb.mass * acceleration.normalized * strength;
            }
            else if (accelerationType == AccelerationType.ConstantVelocity)
            {
                force = -rb.mass * acceleration;
            }
            else if (accelerationType == AccelerationType.Viscous)
            {
                rb.linearDamping = strength;
                affectedObjects[i].GetComponent<GravityBehavior>().enabled = false;
                affectedObjects[i].GetComponent<ConstantForce2D>().force = Vector2.zero;
            }
            else if (accelerationType == AccelerationType.Directional)
            {
                switch (directionalType)
                {
                    case DirectionalType.Up:
                        force = Vector2.up * strength;
                        break;
                    case DirectionalType.Down:
                        force = Vector2.down * strength;
                        break;
                    case DirectionalType.Left:
                        force = Vector2.left * strength;
                        break;
                    case DirectionalType.Right:
                        force = Vector2.right * strength;
                        break;
                }
            }
            lastVelocities[i] = rb.linearVelocity;
            rb.AddForce(force);
        }
    }
}