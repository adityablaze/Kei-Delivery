using System;
using TMPro;
using UnityEngine;

public class VehiclePhysics : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private float wheelRadius = 0.3f;


    [System.Serializable]
    public class WheelData
    {
        public Transform rayOrigin;   // Your FL, FR, RL, RR empty
        public Transform wheelMesh;   // The 3D tire mesh
        public bool isFrontWheel;     // Check this ONLY for FL and FR
    }
    [SerializeField] private WheelData[] wheels;
    [SerializeField]
    private LayerMask groundLayer;
    [SerializeField]
    private float suspensionRestDistance = 0.7f;
    [SerializeField]
    private float springDamping = 360.0f;
    [SerializeField]
    private float springStrenght = 3000.0f;

    private Rigidbody rb;
    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        foreach(WheelData wheel in wheels)
        {
            bool rayCastDidHit = Physics.Raycast(wheel.rayOrigin.position, -wheel.rayOrigin.up, out RaycastHit hit, suspensionRestDistance, groundLayer);
            if (rayCastDidHit)
            {
                Vector3 springDirection = wheel.rayOrigin.up;
                float offset = suspensionRestDistance - hit.distance;
                Vector3 tireWorldVel = rb.GetPointVelocity(wheel.rayOrigin.position);
                float vel = Vector3.Dot(springDirection, tireWorldVel);
                float force = (offset * springStrenght) - (vel * springDamping);
                rb.AddForceAtPosition(springDirection*force, wheel.rayOrigin.position);

                if (wheel.wheelMesh != null)
                {
                    wheel.wheelMesh.localPosition = new Vector3(0f, -(hit.distance - wheelRadius), 0f);
                }
            }
            else
            {
                if (wheel.wheelMesh != null)
                {
                    wheel.wheelMesh.localPosition = new Vector3(0f, -suspensionRestDistance + wheelRadius, 0f);
                }
            }
        }
    }
}
