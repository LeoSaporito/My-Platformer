using System.Collections.Generic;
using UnityEngine;

public class PhysicsManager : MonoBehaviour
{
    [SerializeField] private List<PhysicsObject> physicsObject = new List<PhysicsObject>();

    private void Update()
    {
        foreach(PhysicsObject body in physicsObject)
        {
            body.SimulateUpdate();
        }
    }
    private void FixedUpdate()
    {
        foreach(PhysicsObject body in physicsObject)
        {
            body.SimulatePhysics();
        }
    }
}
