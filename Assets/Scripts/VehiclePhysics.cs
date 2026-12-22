using System;
using TMPro;
using UnityEngine;

public class VehiclePhysics : MonoBehaviour
{
    [SerializeField]
    private Transform[] wheelPositions;
    [SerializeField]
    private LayerMask groundLayer;
    [SerializeField]
    private float suspensionRestDistance = 0.7f;
    [SerializeField]
    private float springDamping = 0.5f;
    [SerializeField]
    private float springStrenght = 1.0f;

    private Rigidbody rb;
    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        foreach(Transform wheel in wheelPositions)
        {
            bool rayCastDidHit = Physics.Raycast(wheel.position, -wheel.up, out RaycastHit hit, suspensionRestDistance, groundLayer);
            if (rayCastDidHit)
            {
                Vector3 springDirection = wheel.up;
                float offset = suspensionRestDistance - hit.distance;
                Vector3 tireWorldVel = rb.GetPointVelocity(wheel.position);
                float vel = Vector3.Dot(springDirection, tireWorldVel);
                float force = (offset * springStrenght) - (vel * springDamping);
                rb.AddForceAtPosition(springDirection*force, wheel.position);
            }
        }
    }
}
