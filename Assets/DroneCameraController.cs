
using UnityEngine;
using UnityEngine.UI;

public class DroneCameraController : MonoBehaviour
{
    [Header("Camera References")]
    public Camera thirdPersonCamera;
    public Camera droneCamera;
    public Transform cameraMount;
    public RenderTexture droneRenderTexture;

    [Header("UI References")]
    public RawImage liveCameraFeed;
    public GameObject cameraBorder;
    public GameObject cameraTitle;

    [Header("Camera Settings")]
    public float mouseSensitivity = 3f;
    public float zoomSpeed = 25f;
    public float minFOV = 15f;
    public float maxFOV = 75f;

    [Header("Camera Angle Limits")]
    public float minPitch = -15f;
    public float maxPitch = 85f;
    public float maxYaw = 90f;

    [Header("Live Camera Status")]
    public bool firstPersonMode = false;
    public float currentZoom = 1f;
    public float currentPitch = 45f;
    public float currentYaw = 0f;

    private float defaultFOV = 60f;
    private Quaternion defaultRotation;

    void Start()
    {
        defaultFOV = droneCamera.fieldOfView;
        defaultRotation = cameraMount.localRotation;

        currentPitch = Mathf.DeltaAngle(
            0f, cameraMount.localEulerAngles.x
        );

        currentYaw = Mathf.DeltaAngle(
            0f, cameraMount.localEulerAngles.y
        );

        SetCameraMode(false);
    }

    void Update()
    {
        // Switch camera
        if (Input.GetKeyDown(KeyCode.C))
        {
            SetCameraMode(!firstPersonMode);
        }

        // Rotate onboard camera
        if (Input.GetMouseButton(1))
        {
            AdjustCameraAngle();
        }

        // Zoom using mouse wheel
        AdjustZoom();

        // Reset camera
        if (Input.GetKeyDown(KeyCode.V))
        {
            ResetCamera();
        }
    }

    void SetCameraMode(bool firstPerson)
    {
        firstPersonMode = firstPerson;

        thirdPersonCamera.enabled = !firstPerson;
        droneCamera.enabled = true;

        droneCamera.targetTexture = firstPerson
            ? null
            : droneRenderTexture;

        if (liveCameraFeed != null)
        {
            liveCameraFeed.gameObject.SetActive(
                !firstPerson
            );
        }

        if (cameraBorder != null)
        {
            cameraBorder.SetActive(!firstPerson);
        }

        if (cameraTitle != null)
        {
            cameraTitle.SetActive(!firstPerson);
        }
    }

    void AdjustCameraAngle()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        currentYaw += mouseX * mouseSensitivity;
        currentPitch -= mouseY * mouseSensitivity;

        currentYaw = Mathf.Clamp(
            currentYaw, -maxYaw, maxYaw
        );

        currentPitch = Mathf.Clamp(
            currentPitch, minPitch, maxPitch
        );

        cameraMount.localRotation =
            Quaternion.Euler(
                currentPitch,
                currentYaw,
                0f
            );
    }

    void AdjustZoom()
    {
        float scroll =
            Input.GetAxis("Mouse ScrollWheel");

        droneCamera.fieldOfView = Mathf.Clamp(
            droneCamera.fieldOfView -
            scroll * zoomSpeed,
            minFOV,
            maxFOV
        );

        currentZoom =
            Mathf.Tan(defaultFOV *
                Mathf.Deg2Rad * 0.5f) /
            Mathf.Tan(droneCamera.fieldOfView *
                Mathf.Deg2Rad * 0.5f);
    }

    void ResetCamera()
    {
        cameraMount.localRotation = defaultRotation;

        currentPitch = Mathf.DeltaAngle(
            0f, cameraMount.localEulerAngles.x
        );

        currentYaw = Mathf.DeltaAngle(
            0f, cameraMount.localEulerAngles.y
        );

        droneCamera.fieldOfView = defaultFOV;

        currentZoom = 1f;
    }
}
