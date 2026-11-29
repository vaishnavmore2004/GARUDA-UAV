
using System;
using System.IO;
using System.Globalization;
using UnityEngine;
using TMPro;

public class GarudaEventLogger : MonoBehaviour
{
    [Header("System References")]
    public DroneController droneController;
    public GarudaAPIClient apiClient;
    public AvatarInformationDisplay avatarDisplay;

    [Header("UI Reference")]
    public TMP_Text loggingStatusText;

    [Header("Logging Settings")]
    public float loggingInterval = 1f;
    public bool autoStartRecording = true;

    [Header("Recording Status")]
    public bool isRecording;
    public int telemetryRecords;
    public int eventRecords;
    public string sessionID;
    public string outputFolder;

    private string telemetryPath;
    private string eventsPath;

    private float timer;
    private bool previousConnection;
    private bool previousProcessing;
    private string previousResponse = "";
    private string previousAvatarID = "";

    void Start()
    {
        if (autoStartRecording)
            StartRecording();

        UpdateDisplay();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            if (isRecording)
                StopRecording();
            else
                StartRecording();
        }

        if (!isRecording)
            return;

        timer += Time.unscaledDeltaTime;

        if (timer >= Mathf.Max(0.1f, loggingInterval))
        {
            timer = 0f;
            RecordTelemetry();
        }

        MonitorEvents();
        UpdateDisplay();
    }

    public void StartRecording()
    {
        if (isRecording)
            return;

        try
        {
            sessionID = DateTime.Now.ToString(
                "yyyyMMdd_HHmmss_fff"
            );

            outputFolder = Path.Combine(
                Application.persistentDataPath,
                "GARUDA_Logs",
                sessionID
            );

            Directory.CreateDirectory(outputFolder);

            telemetryPath = Path.Combine(
                outputFolder, "Telemetry.csv"
            );

            eventsPath = Path.Combine(
                outputFolder, "Events.csv"
            );

            File.WriteAllText(
                telemetryPath,
                "Timestamp,Altitude_m,Speed_mps,Heading_deg\n"
            );

            File.WriteAllText(
                eventsPath,
                "Timestamp,Event_Type,Details\n"
            );

            telemetryRecords = 0;
            eventRecords = 0;
            timer = 0f;

            previousConnection =
                apiClient != null &&
                apiClient.backendConnected;

            previousProcessing =
                apiClient != null &&
                apiClient.processing;

            previousResponse = apiClient != null
                ? apiClient.lastResponse : "";

            previousAvatarID = avatarDisplay != null
                ? avatarDisplay.currentAvatarID : "";

            isRecording = true;

            RecordEvent(
                "SESSION_START",
                "GARUDA simulation started"
            );

            RecordEvent(
                "BACKEND_STATUS",
                previousConnection
                    ? "Connected" : "Offline"
            );

            Debug.Log(
                "GARUDA Logs: " + outputFolder
            );

            UpdateDisplay();
        }
        catch (Exception e)
        {
            isRecording = false;
            Debug.LogError(
                "GARUDA logging error: " + e.Message
            );
        }
    }

    void RecordTelemetry()
    {
        if (droneController == null)
            return;

        string row = Timestamp() + "," +
            Number(droneController.currentAltitude) + "," +
            Number(droneController.currentSpeed) + "," +
            Number(droneController.heading) + "\n";

        try
        {
            File.AppendAllText(telemetryPath, row);
            telemetryRecords++;
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message);
        }
    }

    void MonitorEvents()
    {
        if (apiClient != null)
        {
            if (apiClient.backendConnected !=
                previousConnection)
            {
                RecordEvent(
                    "BACKEND_STATUS",
                    apiClient.backendConnected
                        ? "Connected" : "Offline"
                );

                previousConnection =
                    apiClient.backendConnected;
            }

            if (apiClient.processing &&
                !previousProcessing)
            {
                RecordEvent(
                    "API_REQUEST",
                    "API processing started"
                );
            }

            if (!string.IsNullOrEmpty(
                    apiClient.lastResponse) &&
                apiClient.lastResponse != previousResponse)
            {
                RecordEvent(
                    "STATIC_VISION_RESULT",
                    "Faces=" + apiClient.detectedFaces +
                    "; Latency_ms=" +
                    Number(apiClient.processingTimeMs)
                );

                previousResponse =
                    apiClient.lastResponse;
            }

            previousProcessing =
                apiClient.processing;
        }

        if (avatarDisplay != null &&
            avatarDisplay.currentAvatarID !=
            previousAvatarID)
        {
            string avatarID =
                avatarDisplay.currentAvatarID;

            if (string.IsNullOrEmpty(avatarID))
            {
                RecordEvent(
                    "PROFILE_CLEARED",
                    "Virtual avatar profile cleared"
                );
            }
            else
            {
                RecordEvent(
                    "PROFILE_SELECTED",
                    "Virtual avatar ID=" + avatarID
                );
            }

            previousAvatarID = avatarID;
        }
    }

    public void RecordEvent(
        string eventType,
        string details)
    {
        if (!isRecording)
            return;

        try
        {
            string row = Timestamp() + "," +
                CsvEscape(eventType) + "," +
                CsvEscape(details) + "\n";

            File.AppendAllText(eventsPath, row);
            eventRecords++;
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message);
        }
    }

    public void StopRecording()
    {
        if (!isRecording)
            return;

        RecordEvent(
            "SESSION_END",
            "Recording stopped"
        );

        isRecording = false;
        UpdateDisplay();

        Debug.Log(
            "GARUDA recording saved: " +
            outputFolder
        );
    }

    void UpdateDisplay()
    {
        if (loggingStatusText == null)
            return;

        loggingStatusText.text =
            "SESSION RECORDER\n" +
            "STATUS: " +
            (isRecording ? "RECORDING" : "STANDBY") +
            "\nRECORDS: " +
            (telemetryRecords + eventRecords) +
            "\nL: START / STOP";
    }

    string Timestamp()
    {
        return DateTimeOffset.Now.ToString("o");
    }

    string Number(float value)
    {
        return value.ToString(
            "F2", CultureInfo.InvariantCulture
        );
    }

    string CsvEscape(string value)
    {
        return "\"" +
            (value ?? "").Replace("\"", "\"\"") +
            "\"";
    }

    void OnDisable()
    {
        StopRecording();
    }

    void OnApplicationQuit()
    {
        StopRecording();
    }
}
