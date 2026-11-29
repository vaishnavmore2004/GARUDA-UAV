
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BoundingBoxRenderer : MonoBehaviour
{
    [Header("References")]
    public GarudaAPIClient apiClient;
    public RectTransform boundingBoxContainer;

    [Header("Visual Settings")]
    public Color boxColor =
        new Color32(87, 230, 165, 255);

    public float lineThickness = 3f;
    public float labelFontSize = 18f;

    [Header("Detection Status")]
    public int renderedBoxes;

    private string previousResponse = "";

    private List<GameObject> activeBoxes =
        new List<GameObject>();

    void Update()
    {
        if (apiClient == null ||
            boundingBoxContainer == null)
            return;

        string response = apiClient.lastResponse;

        if (string.IsNullOrEmpty(response))
            return;

        if (response != previousResponse)
        {
            previousResponse = response;
            RenderDetections(response);
        }
    }

    public void RenderDetections(string json)
    {
        ClearBoxes();

        GarudaAPIClient.DetectionResponse result =
            JsonUtility.FromJson
            <GarudaAPIClient.DetectionResponse>(json);

        if (result == null ||
            result.detections == null ||
            result.image_width <= 0 ||
            result.image_height <= 0)
            return;

        float displayWidth =
            boundingBoxContainer.rect.width;

        float displayHeight =
            boundingBoxContainer.rect.height;

        float scaleX =
            displayWidth / result.image_width;

        float scaleY =
            displayHeight / result.image_height;

        for (int i = 0;
             i < result.detections.Length;
             i++)
        {
            var detection = result.detections[i];

            float x = detection.x * scaleX;
            float y = detection.y * scaleY;

            float width =
                detection.width * scaleX;

            float height =
                detection.height * scaleY;

            CreateBoundingBox(
                x, y, width, height, i + 1
            );
        }

        renderedBoxes = activeBoxes.Count;

        Debug.Log(
            "GARUDA: Rendered " +
            renderedBoxes +
            " detection boxes"
        );
    }

    void CreateBoundingBox(
        float x,
        float y,
        float width,
        float height,
        int index)
    {
        GameObject box = new GameObject(
            "DetectionBox_" + index,
            typeof(RectTransform)
        );

        box.transform.SetParent(
            boundingBoxContainer, false
        );

        RectTransform rect =
            box.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);

        rect.anchoredPosition =
            new Vector2(x, -y);

        rect.sizeDelta =
            new Vector2(width, height);

        // Top border
        CreateLine(
            box.transform,
            "Top",
            0, 0,
            width, lineThickness
        );

        // Bottom border
        CreateLine(
            box.transform,
            "Bottom",
            0, height - lineThickness,
            width, lineThickness
        );

        // Left border
        CreateLine(
            box.transform,
            "Left",
            0, 0,
            lineThickness, height
        );

        // Right border
        CreateLine(
            box.transform,
            "Right",
            width - lineThickness, 0,
            lineThickness, height
        );

        CreateLabel(
            box.transform,
            index,
            width
        );

        activeBoxes.Add(box);
    }

    void CreateLine(
        Transform parent,
        string lineName,
        float x,
        float y,
        float width,
        float height)
    {
        GameObject line = new GameObject(
            lineName,
            typeof(RectTransform),
            typeof(Image)
        );

        line.transform.SetParent(parent, false);

        RectTransform rect =
            line.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);

        rect.anchoredPosition =
            new Vector2(x, -y);

        rect.sizeDelta =
            new Vector2(width, height);

        Image image = line.GetComponent<Image>();

        image.color = boxColor;
        image.raycastTarget = false;
    }

    void CreateLabel(
        Transform parent,
        int index,
        float width)
    {
        GameObject labelObject = new GameObject(
            "DetectionLabel",
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        labelObject.transform.SetParent(
            parent, false
        );

        RectTransform rect =
            labelObject.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 0);

        rect.anchoredPosition =
            new Vector2(0, 3);

        rect.sizeDelta =
            new Vector2(Mathf.Max(width, 100), 26);

        TextMeshProUGUI label =
            labelObject.GetComponent<TextMeshProUGUI>();

        label.text = "FACE " + index.ToString("00");
        label.fontSize = labelFontSize;
        label.fontStyle = FontStyles.Bold;
        label.color = boxColor;

        label.alignment =
            TextAlignmentOptions.BottomLeft;

        label.raycastTarget = false;
    }

    public void ClearBoxes()
    {
        foreach (GameObject box in activeBoxes)
        {
            if (box != null)
                Destroy(box);
        }

        activeBoxes.Clear();
        renderedBoxes = 0;
    }
}
