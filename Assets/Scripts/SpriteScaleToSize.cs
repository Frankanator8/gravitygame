using UnityEngine;

[ExecuteInEditMode]
public class SpriteScaleToSize : MonoBehaviour
{
    [ContextMenu("Convert Scale to Sprite Size")]
    public void Convert()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        
        if (sr != null && sr.drawMode == SpriteDrawMode.Tiled)
        {
            // Record for Undo (Ctrl+Z)
            // Transfer the local scale to the Sprite Renderer Size
            sr.size = new Vector2(transform.localScale.x, transform.localScale.y);

            // Reset the Transform Scale to 1
            transform.localScale = new Vector3(1, 1, 1);
            
            Debug.Log($"{gameObject.name}: Converted Scale to Sprite Size.");
        }
        else
        {
            Debug.LogWarning($"{gameObject.name}: Ensure Draw Mode is set to 'Tiled'.");
        }
    }
}