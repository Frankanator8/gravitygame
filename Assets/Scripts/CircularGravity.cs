using System;
using System.Collections.Generic;
using UnityEngine;

public class CircularGravity : MonoBehaviour
{
    List<GameObject> affectedObjects = new List<GameObject>();
    public float gravityStrength = 9.81f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CircleCollider2D collider = gameObject.GetComponent<CircleCollider2D>();
        DottedCircle dottedCircle = gameObject.GetComponent<DottedCircle>();
        dottedCircle.radius = collider.radius;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<Rigidbody2D>() != null)
        {
            affectedObjects.Add(collision.gameObject);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (affectedObjects.Contains(collision.gameObject))
        {
            affectedObjects.Remove(collision.gameObject);
        }
    }

    void Update()
    {
        for (int i = 0; i < affectedObjects.Count; i++)
        {
            if (affectedObjects[i] == null)
            {
                affectedObjects.RemoveAt(i);
                i--;
                continue;
            }
            Rigidbody2D rb = affectedObjects[i].GetComponent<Rigidbody2D>();
            Vector2 direction = (Vector2)transform.position - rb.position;
            float distance = direction.magnitude;
            direction.Normalize();
            Vector2 gravityForce = direction * (gravityStrength / (distance * distance));
            Debug.DrawRay(rb.position, gravityForce * 0.5f, Color.green);
            rb.AddForce(gravityForce);
        }
    }
}
