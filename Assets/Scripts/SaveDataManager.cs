using System.Collections.Generic;
using UnityEngine;

public class SaveDataManager : MonoBehaviour
{
    public GameObject player;
    public GameObject gravityManager;
    private Rigidbody2D rb;
    private Vector2 lastVelocity;

    public GameObject saveDataPrefab;

    List<GameObject> savedObjects = new List<GameObject>();

    void Start()
    {
        rb = player.GetComponent<Rigidbody2D>();
        Save();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log(rb.linearVelocity.magnitude);
            if (rb.linearVelocity.magnitude < 0.001f)
            {
                Save();
            }
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            Load();
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            if (savedObjects.Count != 0)
            {
                GameObject delete = savedObjects[savedObjects.Count - 1];
                savedObjects.RemoveAt(savedObjects.Count - 1);
                Destroy(delete);
            }
        }
    }

    void FixedUpdate()
    {
        lastVelocity = rb.linearVelocity;
    }

    public void Load()
    {
        SaveData sd = savedObjects[savedObjects.Count - 1].GetComponent<SaveData>();
        GravityManager.globalDirection = sd.gravityDirection;
        player.transform.position = sd.location;
        rb.linearVelocity = Vector2.zero;
        ConstantForce2D cf = player.GetComponent<ConstantForce2D>();
        cf.force = sd.constantForceMoment.force;
        rb.AddForce(sd.acceleration * rb.mass);
        rb.linearDamping = sd.linearDamping;

    }

    void Save()
    {
        GameObject a = Instantiate(saveDataPrefab);
        SaveData sd = a.GetComponent<SaveData>();
        sd.gravityDirection = GravityManager.globalDirection;
        sd.location = player.transform.position;
        sd.constantForceMoment = player.GetComponent<ConstantForce2D>();
        sd.linearDamping = rb.linearDamping;
        sd.acceleration = (rb.linearVelocity - lastVelocity) / Time.fixedDeltaTime;
        savedObjects.Add(a);
        a.transform.position = player.transform.position;
    }
}
