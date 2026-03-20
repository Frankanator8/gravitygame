using System;
using UnityEngine;

public class SaveData : MonoBehaviour
{
    public GravityDirection gravityDirection;
    public Vector2 location;
    public ConstantForce2D constantForceMoment;
    public float linearDamping;
    Boolean gravityBehaviorEnabled = false;
    public Vector2 acceleration;
}
