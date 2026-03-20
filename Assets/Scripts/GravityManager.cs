using UnityEngine;
public enum GravityDirection
{
    Down,
    Up,
    Left,
    Right
}

public class GravityManager : MonoBehaviour
{
    public static GravityDirection globalDirection = GravityDirection.Down;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            globalDirection = GravityDirection.Down;
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            globalDirection = GravityDirection.Up;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            globalDirection = GravityDirection.Left;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            globalDirection = GravityDirection.Right;
        }
        
    }
}
