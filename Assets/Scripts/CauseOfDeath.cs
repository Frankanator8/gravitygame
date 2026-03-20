using UnityEngine;

public class CauseOfDeath : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Death deathComponent = collision.gameObject.GetComponent<Death>();
            if (deathComponent != null)
            {
                deathComponent.Die();
            }
        }
    }
}
