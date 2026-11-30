
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class GarudaDatabaseClient : MonoBehaviour
{
    [Header("Database Configuration")]
    public string backendURL = "http://127.0.0.1:8000";

    [Header("Database Status")]
    public bool databaseConnected = false;
    public string databaseEngine = "Unknown";
    public int registeredAvatars = 0;
    public int storedCaptures = 0;

    [Header("Refresh Settings")]
    public float refreshInterval = 5f;

    private bool isChecking = false;

    [Serializable]
    public class DatabaseStatusResponse
    {
        public string status;
        public string database;
        public int registered_avatars;
        public int stored_captures;
    }

    void Start()
    {
        StartCoroutine(AutoRefresh());
    }

    IEnumerator AutoRefresh()
    {
        while (true)
        {
            yield return StartCoroutine(CheckDatabase());

            yield return new WaitForSecondsRealtime(
                Mathf.Max(1f, refreshInterval)
            );
        }
    }

    public IEnumerator CheckDatabase()
    {
        if (isChecking)
            yield break;

        isChecking = true;

        string url = backendURL + "/database/status";

        using (UnityWebRequest request =
               UnityWebRequest.Get(url))
        {
            request.timeout = 5;

            yield return request.SendWebRequest();

            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                try
                {
                    DatabaseStatusResponse response =
                        JsonUtility.FromJson
                        <DatabaseStatusResponse>(
                            request.downloadHandler.text
                        );

                    databaseConnected =
                        response.status == "connected";

                    databaseEngine = response.database;

                    registeredAvatars =
                        response.registered_avatars;

                    storedCaptures =
                        response.stored_captures;

                    Debug.Log(
                        "GARUDA DATABASE CONNECTED | " +
                        "Avatars: " + registeredAvatars +
                        " | Captures: " + storedCaptures
                    );
                }
                catch (Exception error)
                {
                    databaseConnected = false;

                    Debug.LogWarning(
                        "Database response error: " +
                        error.Message
                    );
                }
            }
            else
            {
                databaseConnected = false;

                Debug.LogWarning(
                    "GARUDA Database Offline: " +
                    request.error
                );
            }
        }

        isChecking = false;
    }
}
