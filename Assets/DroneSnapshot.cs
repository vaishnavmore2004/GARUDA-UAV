
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class DroneSnapshot : MonoBehaviour
{
    [Header("Camera Reference")]
    public Camera droneCamera;

    [Header("Simulation Test Avatar")]
    public CharacterIdentity selectedAvatar;

    [Header("Database Configuration")]
    public string backendURL =
        "http://127.0.0.1:8000";

    [Header("Capture Settings")]
    public KeyCode captureKey = KeyCode.P;

    [Header("Capture Status")]
    public int totalCaptures = 0;
    public int databaseCaptures = 0;

    public string lastCapturePath;
    public string databaseStatus = "Ready";

    private bool capturing = false;

    void Update()
    {
        if (Input.GetKeyDown(captureKey)
            && !capturing)
        {
            StartCoroutine(CaptureSnapshot());
        }
    }

    IEnumerator CaptureSnapshot()
    {
        if (droneCamera == null)
        {
            Debug.LogError("Drone camera not assigned.");
            yield break;
        }

        if (droneCamera.targetTexture == null)
        {
            Debug.LogWarning(
                "Switch to third-person preview mode."
            );

            yield break;
        }

        capturing = true;

        yield return new WaitForEndOfFrame();

        RenderTexture source =
            droneCamera.targetTexture;

        if (source == null)
        {
            capturing = false;
            yield break;
        }

        RenderTexture previous =
            RenderTexture.active;

        Texture2D snapshot = null;
        byte[] imageBytes = null;

        try
        {
            RenderTexture.active = source;

            snapshot = new Texture2D(
                source.width,
                source.height,
                TextureFormat.RGB24,
                false
            );

            snapshot.ReadPixels(
                new Rect(
                    0, 0,
                    source.width,
                    source.height
                ),
                0, 0
            );

            snapshot.Apply();

            imageBytes = snapshot.EncodeToPNG();

            string folder = Path.Combine(
                Application.persistentDataPath,
                "GARUDA_Captures"
            );

            Directory.CreateDirectory(folder);

            string filename =
                "Capture_" +
                DateTime.Now.ToString(
                    "yyyyMMdd_HHmmss_fff"
                ) + ".png";

            lastCapturePath =
                Path.Combine(folder, filename);

            File.WriteAllBytes(
                lastCapturePath,
                imageBytes
            );

            totalCaptures++;

            Debug.Log(
                "GARUDA SNAPSHOT SAVED: " +
                lastCapturePath
            );
        }
        catch (Exception error)
        {
            Debug.LogError(
                "Snapshot failed: " + error.Message
            );

            imageBytes = null;
        }
        finally
        {
            RenderTexture.active = previous;

            if (snapshot != null)
                Destroy(snapshot);
        }

        if (imageBytes != null)
        {
            yield return StartCoroutine(
                UploadSimulationCapture(imageBytes)
            );
        }

        capturing = false;
    }

    IEnumerator UploadSimulationCapture(
        byte[] imageBytes
    )
    {
        if (selectedAvatar == null ||
            !selectedAvatar.isRegistered)
        {
            databaseStatus = "No test avatar assigned";

            Debug.LogWarning(databaseStatus);
            yield break;
        }

        // Restrict this integration test to
        // the fictional test profile.
        if (selectedAvatar.avatarID != "AVT-006" ||
            selectedAvatar.characterName !=
                "GARUDA Test Avatar" ||
            selectedAvatar.dateOfBirth !=
                "2000-01-01")
        {
            databaseStatus = "Test profile required";

            Debug.LogWarning(databaseStatus);
            yield break;
        }

        databaseStatus = "Uploading";

        List<IMultipartFormSection> form =
            new List<IMultipartFormSection>();

        form.Add(new MultipartFormDataSection(
            "person_id",
            selectedAvatar.avatarID
        ));

        form.Add(new MultipartFormDataSection(
            "name",
            selectedAvatar.characterName
        ));

        form.Add(new MultipartFormDataSection(
            "date_of_birth",
            selectedAvatar.dateOfBirth
        ));

        form.Add(new MultipartFormFileSection(
            "file",
            imageBytes,
            Path.GetFileName(lastCapturePath),
            "image/png"
        ));

        using (UnityWebRequest request =
            UnityWebRequest.Post(
                backendURL + "/database/captures",
                form
            ))
        {
            request.timeout = 15;

            yield return request.SendWebRequest();

            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                databaseCaptures++;

                databaseStatus = "Saved successfully";

                Debug.Log(
                    "GARUDA DATABASE CAPTURE SAVED"
                );

                Debug.Log(
                    request.downloadHandler.text
                );
            }
            else
            {
                databaseStatus = "Upload failed";

                Debug.LogWarning(
                    "Database upload failed: " +
                    request.error
                );

                Debug.LogWarning(
                    request.downloadHandler.text
                );

                Debug.Log(
                    "Local snapshot remains saved."
                );
            }
        }
    }
}
