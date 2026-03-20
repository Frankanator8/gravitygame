using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class DottedCircle : MonoBehaviour
{
    public int segments;
    public float radius;
    private LineRenderer line;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = segments;
        line.useWorldSpace = false;
        CreatePoints();
    }

    void CreatePoints()
    {
        float angle = 0;
        for (int i = 0; i < segments; i++)
        {
            float x = Mathf.Sin(Mathf.Deg2Rad * angle) * radius;
            float y = Mathf.Cos(Mathf.Deg2Rad * angle) * radius;

            line.SetPosition(i, new Vector3(x, y, 0));
            angle += 360f / segments;
        }
    }
}