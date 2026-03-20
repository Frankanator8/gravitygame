using UnityEngine;



public class GravityBehavior : MonoBehaviour
{
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; // Disable default gravity

    }

    void Update()
    {
        GravityDirection direction = GravityManager.globalDirection; // Use global direction

        ConstantForce2D constantForce = GetComponent<ConstantForce2D>();
        switch (direction)
        {
            case GravityDirection.Down:
                constantForce.force = new Vector2(0, -9.81f);
                break;
            case GravityDirection.Up:
                constantForce.force = new Vector2(0, 9.81f);
                break;
            case GravityDirection.Left:
                constantForce.force = new Vector2(-9.81f, 0);
                break;
            case GravityDirection.Right:
                constantForce.force = new Vector2(9.81f, 0);
                break;
        }
    }
}
