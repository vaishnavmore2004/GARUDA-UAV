
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class DroneController : MonoBehaviour
{
    [Header("Flight Settings")]
    public float moveSpeed = 8f;
    public float verticalSpeed = 4f;
    public float rotationSpeed = 90f;
    public float acceleration = 5f;
    public float sprintMultiplier = 2f;

    [Header("Flight Boundaries")]
    public float minAltitude = 1.5f;
    public float maxAltitude = 40f;
    public float fieldLimit = 70f;

    [Header("Visual Settings")]
    public Transform droneModel;
    public float tiltAngle = 12f;
    public float tiltSpeed = 5f;

    [Header("Live Telemetry")]
    public float currentSpeed;
    public float currentAltitude;
    public float heading;

    private Rigidbody rb;
    private Vector3 currentVelocity;
    private Vector3 movementInput;

    private float verticalInput;
    private float rotationInput;
    private bool sprinting;
    private bool hovering;

    private Quaternion initialModelRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.interpolation =
            RigidbodyInterpolation.Interpolate;

        if (droneModel != null)
        {
            initialModelRotation =
                droneModel.localRotation;
        }
    }

    void Update()
    {
        ReadInput();
        UpdateVisualTilt();
        UpdateTelemetry();
    }

    void FixedUpdate()
    {
        MoveDrone();
        RotateDrone();
    }

    void ReadInput()
    {
        float horizontal = 0f;
        float forward = 0f;

        if (Input.GetKey(KeyCode.W))
            forward += 1f;

        if (Input.GetKey(KeyCode.S))
            forward -= 1f;

        if (Input.GetKey(KeyCode.D))
            horizontal += 1f;

        if (Input.GetKey(KeyCode.A))
            horizontal -= 1f;

        movementInput = new Vector3(
            horizontal, 0f, forward
        ).normalized;

        verticalInput = 0f;

        if (Input.GetKey(KeyCode.R))
            verticalInput += 1f;

        if (Input.GetKey(KeyCode.F))
            verticalInput -= 1f;

        rotationInput = 0f;

        if (Input.GetKey(KeyCode.Q))
            rotationInput -= 1f;

        if (Input.GetKey(KeyCode.E))
            rotationInput += 1f;

        sprinting =
            Input.GetKey(KeyCode.LeftShift);

        hovering =
            Input.GetKey(KeyCode.Space);
    }

    void MoveDrone()
    {
        if (hovering)
        {
            currentVelocity = Vector3.zero;
            return;
        }

        float speed = moveSpeed;

        if (sprinting)
            speed *= sprintMultiplier;

        Vector3 targetVelocity =
            rb.rotation * movementInput * speed;

        targetVelocity.y =
            verticalInput * verticalSpeed;

        currentVelocity = Vector3.Lerp(
            currentVelocity,
            targetVelocity,
            Mathf.Clamp01(
                acceleration * Time.fixedDeltaTime
            )
        );

        Vector3 newPosition =
            rb.position +
            currentVelocity * Time.fixedDeltaTime;

        newPosition.x = Mathf.Clamp(
            newPosition.x,
            -fieldLimit,
            fieldLimit
        );

        newPosition.z = Mathf.Clamp(
            newPosition.z,
            -fieldLimit,
            fieldLimit
        );

        newPosition.y = Mathf.Clamp(
            newPosition.y,
            minAltitude,
            maxAltitude
        );

        Vector3 actualVelocity =
            (newPosition - rb.position) /
            Time.fixedDeltaTime;

        currentSpeed = actualVelocity.magnitude;

        rb.MovePosition(newPosition);
    }

    void RotateDrone()
    {
        if (hovering)
            return;

        float rotationAmount =
            rotationInput *
            rotationSpeed *
            Time.fixedDeltaTime;

        Quaternion newRotation =
            rb.rotation *
            Quaternion.Euler(0f, rotationAmount, 0f);

        rb.MoveRotation(newRotation);
    }

    void UpdateVisualTilt()
    {
        if (droneModel == null)
            return;

        float pitch = hovering
            ? 0f
            : movementInput.z * tiltAngle;

        float roll = hovering
            ? 0f
            : -movementInput.x * tiltAngle;

        Quaternion targetRotation =
            Quaternion.Euler(pitch, 0f, roll) *
            initialModelRotation;

        droneModel.localRotation =
            Quaternion.Slerp(
                droneModel.localRotation,
                targetRotation,
                tiltSpeed * Time.deltaTime
            );
    }

    void UpdateTelemetry()
    {
        if (hovering)
            currentSpeed = 0f;

        currentAltitude = rb.position.y;

        heading = rb.rotation.eulerAngles.y;
    }
}
