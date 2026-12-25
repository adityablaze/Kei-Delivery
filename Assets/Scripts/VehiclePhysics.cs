using System;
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
        [HideInInspector] public float lastCompression;
        [HideInInspector] public float nextImpactTime;
    }
    [SerializeField] private WheelData[] wheels;
    [SerializeField]
    private LayerMask groundLayer;
    [SerializeField]

    [Header("Suspension related stuff")]
    private float suspensionRestDistance = 0.7f;
    [SerializeField]
    private float springDamping = 360.0f;
    [SerializeField]
    private float springStrenght = 3000.0f;
    [SerializeField][Tooltip("Will controll where forces will act between the suspension starting point and ground hit.point ")]
    private float susGroundLerpT = 0.2f;


    [Header("Steering & Grip")]
    [SerializeField] private float maxSteerAngle = 30f;
    [SerializeField, Range(0f, 1f)] private float tireGripFactor = 0.6f; // 0 = ice, 1 = rails
    [SerializeField] private float tireMass = 40f; // Scales how strong the grip force is

    [Header("Acceleration & Coasting")]
    [SerializeField] private float accelerationForce = 1200f;
    [SerializeField] private float topSpeed = 15f;
    [SerializeField] private float coastingDrag = 100f;

    [Header("Jolt")]
    [SerializeField] private float impactThreshold = 1.5f;
    [SerializeField] private float joltStrength = 40f;
    [SerializeField] private float maxJolt = 120f;
    [SerializeField] private float joltCooldown = 0.2f;

    [Header("Input Manager")]
    [SerializeField] InputManager inputManager;

    [Header("Testing randomass stuff")]
    public float bumperPenalty = 100f;
    private Rigidbody rb;
    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        foreach(WheelData wheel in wheels)
        {
            if (wheel.isFrontWheel)
            {
                wheel.rayOrigin.localRotation = Quaternion.Euler(0f, inputManager.horizontalAxis * maxSteerAngle, 0f);
            }


            bool rayCastDidHit = Physics.Raycast(wheel.rayOrigin.position, -wheel.rayOrigin.up, out RaycastHit hit, suspensionRestDistance, groundLayer);
            if (rayCastDidHit)
            {
                Vector3 ForcePoint = Vector3.Lerp(wheel.rayOrigin.position, hit.point, susGroundLerpT);

                // suspension handling__________________________________________________________________
                Vector3 springDirection = wheel.rayOrigin.up;
                float compression = suspensionRestDistance - hit.distance;
                float compressionVel = (compression - wheel.lastCompression) / Time.fixedDeltaTime;
                wheel.lastCompression = compression;
                Vector3 tireWorldVel = rb.GetPointVelocity(wheel.rayOrigin.position);
                float vel = Vector3.Dot(springDirection, tireWorldVel);
                float force = (compression * springStrenght) - (vel * springDamping) + (compressionVel * bumperPenalty);
                force = Mathf.Max(0, force);
                rb.AddForceAtPosition(springDirection*force, wheel.rayOrigin.position);
                
                if (compressionVel > impactThreshold && Time.time >= wheel.nextImpactTime)
                {
                    float jolt = Mathf.Min((compressionVel - impactThreshold) * joltStrength, maxJolt);
                    rb.AddForceAtPosition(springDirection * jolt, wheel.rayOrigin.position, ForceMode.Impulse);
                    wheel.nextImpactTime = Time.time + joltCooldown;
                }

                // acceletation handling__________________________________________________________________________
                float accelInput = inputManager.accelerationAxis;
                Vector3 accelDir = wheel.rayOrigin.forward;
                if (Mathf.Abs(accelInput) > 0.01f)
                {
                    float carSpeed = Vector3.Dot(transform.forward, rb.linearVelocity);

                    // Push the truck if we're under topSpeed, OR if we're pressing opposite to our movement (braking/reversing)
                    if (Mathf.Abs(carSpeed) < topSpeed || Mathf.Sign(carSpeed) != Mathf.Sign(accelInput))
                    {
                        rb.AddForceAtPosition(accelDir * (accelerationForce * accelInput), wheel.rayOrigin.position);
                    }
                }
                else
                {
                    // Coasting: gently resist rolling when no gas is pressed
                    float forwardVel = Vector3.Dot(accelDir, tireWorldVel);
                    rb.AddForceAtPosition(-accelDir * (forwardVel * coastingDrag), ForcePoint);
                }

                // steering handling___________________________________________________________
                Vector3 steeringDir = wheel.rayOrigin.right;
                float steeringVel = Vector3.Dot(steeringDir, tireWorldVel);
                float desiredVelChange = -steeringVel * tireGripFactor;
                float desiredAccel = desiredVelChange / Time.fixedDeltaTime;
                rb.AddForceAtPosition(desiredAccel * tireMass * steeringDir, ForcePoint);


                // Wheel Mesh rendering logic___________________________________________________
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
