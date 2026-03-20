using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    public GameObject player;
    private RectTransform rectTransform;
    public float parallaxEffect;
    void Start()
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        rectTransform = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        rectTransform.anchoredPosition = new Vector2(player.transform.position.x * (1 - parallaxEffect), 
        player.transform.position.y * (1-parallaxEffect));
    }
}
