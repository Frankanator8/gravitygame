using UnityEngine;

public class CloudScroll : MonoBehaviour
{
    public AccelerationType accelerationType;
    public DirectionalType directionalType;
    public Vector2 tiling;
    void Update()
    {
        Material material = gameObject.GetComponent<Renderer>().material;
        Vector2 size = gameObject.GetComponent<SpriteRenderer>().size;
        material.SetVector("_Tiling", tiling);
        if (accelerationType == AccelerationType.Directional)
        {
            material.SetColor("_Tint", new Color(0.6f, 0.82f, 1f, 1f));
            if (directionalType == DirectionalType.Left)
            {
                material.SetVector("_ScrollSpeed", new Vector2(2f, 0f));
            }
            else if (directionalType == DirectionalType.Right)
            {
                material.SetVector("_ScrollSpeed", new Vector2(-2f, 0f));
            }
            else if (directionalType == DirectionalType.Up)
            {
                material.SetVector("_ScrollSpeed", new Vector2(0f, -2f));
            }
            else if (directionalType == DirectionalType.Down)
            {
                material.SetVector("_ScrollSpeed", new Vector2(0f, 2f));
            }

        }
        else if (accelerationType == AccelerationType.Viscous)
        {
            material.SetColor("_Tint", new Color(1f, 0.836f, 0.559f, 1f));
            material.SetVector("_ScrollSpeed", new Vector2(0.2f, 0.2f));
        }
    }


}
