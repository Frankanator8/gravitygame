using UnityEngine;

public class AccelerationLook : MonoBehaviour
{
    public GameObject cloudPrefab;
    private AccelerationZone accelerationZone;
    public Material pulseMaterial;
    public Sprite green;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        accelerationZone = gameObject.GetComponent<AccelerationZone>();
        AccelerationType accelerationType = accelerationZone.accelerationType;
        DirectionalType directionalType = accelerationZone.directionalType;
        SpriteRenderer sr = gameObject.GetComponent<SpriteRenderer>();
        if (accelerationType == AccelerationType.Viscous)
        {
            GameObject cloud = Instantiate(cloudPrefab, transform.position, transform.rotation, transform);
            cloud.GetComponent<CloudScroll>().accelerationType = AccelerationType.Viscous;
            cloud.GetComponent<CloudScroll>().tiling = transform.localScale;
            sr.color = new Color(1f, 0f, 0f, 0.7f);
        }
        else if (accelerationType == AccelerationType.Directional)
        {
            GameObject cloud = Instantiate(cloudPrefab, transform.position, transform.rotation, transform);
            cloud.GetComponent<CloudScroll>().accelerationType = AccelerationType.Directional;
            cloud.GetComponent<CloudScroll>().directionalType = directionalType;
            cloud.GetComponent<CloudScroll>().tiling = transform.localScale;

            sr.color = new Color(0f, 0f, 1f, 0.4f);
        }
        else if (accelerationType == AccelerationType.Acceleration)
        {
            sr.color = new Color(1f, 1f, 1f, 0.4f);
            sr.material = pulseMaterial;
            sr.sprite = green;

        }
        else if (accelerationType == AccelerationType.ConstantVelocity)
        {
            sr.color = new Color(1f, 0f, 0f, 0.4f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
