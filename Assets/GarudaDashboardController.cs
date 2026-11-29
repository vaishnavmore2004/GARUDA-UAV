
using UnityEngine;
using TMPro;

public class GarudaDashboardController : MonoBehaviour
{
    [Header("System References")]

    public DroneController droneController;
    public GarudaAPIClient apiClient;

    [Header("UI References")]

    public TMP_Text telemetryText;
    public TMP_Text systemStatusText;

    [Header("Dashboard Settings")]

    public float refreshInterval = 0.1f;

    [Header("Status Colours")]

    public Color onlineColor =
        new Color32(87, 230, 165, 255);

    public Color offlineColor =
        new Color32(255, 85, 85, 255);

    public Color processingColor =
        new Color32(255, 190, 75, 255);

    [Header("Current Telemetry")]

    public float altitude;
    public float velocity;
    public float heading;

    private float refreshTimer;

    void Start()
    {
        UpdateDashboard();
    }

    void Update()
    {
        refreshTimer += Time.unscaledDeltaTime;

        if (refreshTimer >=
            Mathf.Max(0.02f, refreshInterval))
        {
            refreshTimer = 0f;
            UpdateDashboard();
        }
    }

    void UpdateDashboard()
    {
        UpdateFlightTelemetry();
        UpdateSystemStatus();
    }

    void UpdateFlightTelemetry()
    {
        if (droneController == null ||
            telemetryText == null)
            return;

        altitude = droneController.currentAltitude;

        velocity = droneController.currentSpeed;

        heading = Mathf.Repeat(
            droneController.heading, 360f
        );

        telemetryText.text =
            "ALTITUDE: " +
            altitude.ToString("F2") + " m\n\n" +

            "VELOCITY: " +
            velocity.ToString("F2") + " m/s\n\n" +

            "HEADING: " +
            heading.ToString("000") + "°\n\n" +

            "FLIGHT MODE: MANUAL";
    }

    void UpdateSystemStatus()
    {
        if (systemStatusText == null)
            return;

        if (apiClient == null)
        {
            systemStatusText.text =
                "BACKEND: NOT CONFIGURED";

            systemStatusText.color = offlineColor;
            return;
        }

        if (apiClient.processing)
        {
            systemStatusText.text =
                "SYSTEM PROCESSING";

            systemStatusText.color =
                processingColor;
        }
        else if (apiClient.backendConnected)
        {
            systemStatusText.text =
                "SYSTEM ONLINE";

            systemStatusText.color = onlineColor;
        }
        else
        {
            systemStatusText.text =
                "BACKEND OFFLINE";

            systemStatusText.color = offlineColor;
        }
    }
}
