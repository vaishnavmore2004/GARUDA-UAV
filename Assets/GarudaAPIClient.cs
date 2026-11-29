
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class GarudaAPIClient : MonoBehaviour
{
    [Header("API Settings")]
    public string serverURL =
        "http://127.0.0.1:8000";

    [Header("Test References")]
    public Texture2D testImage;
    public TMP_Text aiStatusText;

    [Header("Live API Status")]
    public bool backendConnected;
    public bool processing;
    public int detectedFaces;
    public float processingTimeMs;

    [TextArea(3, 10)]
    public string lastResponse;

    [Serializable]
    public class Detection
    {
        public string label;
        public int x;
        public int y;
        public int width;
        public int height;
    }

    [Serializable]
    public class DetectionResponse
    {
        public string status;
        public int face_count;
        public int image_width;
        public int image_height;
        public float processing_time_ms;
        public Detection[] detections;
    }

    void Start()
    {
        StartCoroutine(CheckBackend());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T)
            && !processing)
        {
            StartCoroutine(SendTestImage());
        }

        if (Input.GetKeyDown(KeyCode.B)
            && !processing)
        {
            StartCoroutine(CheckBackend());
        }
    }

    IEnumerator CheckBackend()
    {
        processing = true;

        SetStatus("CONNECTING TO PYTHON...");

        using (UnityWebRequest request =
            UnityWebRequest.Get(
                serverURL + "/health"))
        {
            request.timeout = 10;

            yield return request.SendWebRequest();

            backendConnected =
                request.result ==
                UnityWebRequest.Result.Success;

            if (backendConnected)
            {
                SetStatus(
                    "BACKEND: CONNECTED\n" +
                    "VISION ENGINE: READY\n" +
                    "PRESS T TO TEST IMAGE"
                );

                Debug.Log(
                    "GARUDA backend connected"
                );
            }
            else
            {
                SetStatus(
                    "BACKEND: OFFLINE\n" +
                    "START PYTHON SERVER\n" +
                    "PRESS B TO RETRY"
                );

                Debug.LogError(request.error);
            }
        }

        processing = false;
    }

    IEnumerator SendTestImage()
    {
        if (testImage == null)
        {
            SetStatus("TEST IMAGE NOT ASSIGNED");
            yield break;
        }

        if (!testImage.isReadable)
        {
            SetStatus(
                "ENABLE READ/WRITE ON TEST IMAGE"
            );
            yield break;
        }

        processing = true;

        SetStatus("PROCESSING TEST IMAGE...");

        byte[] imageBytes =
            testImage.EncodeToPNG();

        WWWForm form = new WWWForm();

        form.AddBinaryData(
            "file",
            imageBytes,
            "synthetic_test.png",
            "image/png"
        );

        using (UnityWebRequest request =
            UnityWebRequest.Post(
                serverURL + "/detect", form))
        {
            request.timeout = 15;

            yield return request.SendWebRequest();

            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                backendConnected = true;

                lastResponse =
                    request.downloadHandler.text;

                DetectionResponse result =
                    JsonUtility.FromJson
                    <DetectionResponse>(
                        lastResponse
                    );

                if (result != null)
                {
                    detectedFaces =
                        result.face_count;

                    processingTimeMs =
                        result.processing_time_ms;

                    SetStatus(
                        "BACKEND: CONNECTED\n" +
                        "VISION TEST: COMPLETE\n" +
                        "FACES: " +
                        detectedFaces + "\n" +
                        "LATENCY: " +
                        processingTimeMs.ToString("F2")
                        + " ms"
                    );

                    Debug.Log(lastResponse);
                }
            }
            else
            {
                backendConnected =
                    request.result !=
                    UnityWebRequest.Result.ConnectionError;

                SetStatus(
                    "API REQUEST FAILED\n" +
                    request.error
                );

                Debug.LogError(request.error);
            }
        }

        processing = false;
    }

    void SetStatus(string message)
    {
        if (aiStatusText != null)
        {
            aiStatusText.text =
                "GARUDA AI\n" + message;
        }
    }
}
