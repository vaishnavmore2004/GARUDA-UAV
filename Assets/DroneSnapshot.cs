
using System;
using System.IO;
using System.Collections;
using UnityEngine;

public class DroneSnapshot : MonoBehaviour
{
    [Header("Camera Reference")]
    public Camera droneCamera;

    [Header("Capture Settings")]
    public KeyCode captureKey = KeyCode.P;

    [Header("Capture Status")]
    public int totalCaptures;
    public string lastCapturePath;

    private bool capturing;

    void Update()
    {
        if (Input.GetKeyDown(captureKey) && !capturing)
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
                "Switch to third-person preview mode before capturing."
            );
            yield break;
        }

        capturing = true;

        yield return new WaitForEndOfFrame();

        RenderTexture source = droneCamera.targetTexture;

        if (source == null)
        {
            capturing = false;
            yield break;
        }

        RenderTexture previous = RenderTexture.active;
        Texture2D snapshot = null;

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
                new Rect(0, 0, source.width, source.height),
                0, 0
            );

            snapshot.Apply();

            string folder = Path.Combine(
                Application.persistentDataPath,
                "GARUDA_Captures"
            );

            Directory.CreateDirectory(folder);

            string filename =
                "Capture_" +
                DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") +
                ".png";

            lastCapturePath = Path.Combine(
                folder, filename
            );

            File.WriteAllBytes(
                lastCapturePath,
                snapshot.EncodeToPNG()
            );

            totalCaptures++;

            Debug.Log(
                "GARUDA SNAPSHOT SAVED: " +
                lastCapturePath
            );
        }
        catch (Exception e)
        {
            Debug.LogError(
                "Snapshot failed: " + e.Message
            );
        }
        finally
        {
            RenderTexture.active = previous;

            if (snapshot != null)
                Destroy(snapshot);

            capturing = false;
        }
    }
}
