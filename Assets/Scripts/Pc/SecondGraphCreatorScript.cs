using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Hierarchy;
using UnityEngine;

public class SecondGraphCreatorScript : MonoBehaviour
{
    ContraptionZoneData contraptionZoneData;
    // Test graph data
    List<double> testXList = new List<double>() { 3.1, 3.15, 3.2, 3.25, 3.3, 3.35, 3.4 };
    List<double> testYList = new List<double>() { -0.8, -0.4, -0.2, 0, 0.2, 0.4, 0.8 };
    // Lists to store graph points
    List<double> xList = new List<double>();
    List<double> yList = new List<double>();
    // Graph parameters
    // Coordinates of graph zero point
    Vector2 zero;
    // Scale of how much graph height is reduced
    double scale;
    // Size of one pixel in graph units
    double pixelSize = 1.0625;
    // Pixels per graph unit
    double xPixels = 10;
    double yPixels = 20;
    // First graph values for scaling
    double xFirstValue = 0.05;
    double xTrueFirstValue = 0;
    double leftBound = 0;
    double yFirstValue = 0.1;
    double yTrueFirstValue = 0;
    double upBound = 0;
    // References to game objects
    GameObject graphField;
    GameObject dotObj;
    GameObject lineObj;

    // Property to check if any graphic exists
    public bool IsGraphicExist => xList.Count > 0;
    void Start()
    {
        contraptionZoneData = GameObject.FindGameObjectWithTag("ContraptionZone").GetComponent<ContraptionZoneData>();
        // Initialize references
        graphField = transform.GetChild(2).GetChild(3).GetChild(1).gameObject;
        zero = transform.GetChild(2).GetChild(3).GetChild(0).localPosition;
        // Set scale of graph rectangle by hands
        scale = graphField.GetComponent<RectTransform>().rect.size.x / graphField.GetComponent<RectTransform>().rect.size.y - 0.752;
        // Load dot and line prefabs
        dotObj = Resources.Load<GameObject>("Objects/Pc/App/Dot");
        lineObj = Resources.Load<GameObject>("Objects/Pc/App/Line");
        SetGraph();
        //AddTestLines();
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Масштабирование графика и установка подписей осей
    void SetGraph()
    {
        // Get references to result page and axis labels
        var resultPage = transform.GetChild(2);
        var yLabels = resultPage.transform.GetChild(3).GetChild(2);
        // Calculate upper bound for y-axis based on contraption zone data
        var mn = Math.Exp((-1 * contraptionZoneData.PermZone * ContraptionZoneData.elCharge)
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273 + 20)));
        var exponent = Math.Exp(1 * ContraptionZoneData.elCharge * -0.3
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273 + 20)));
        var revAmperageNew = mn * 10e5 * (exponent - 1);
        upBound = Math.Round(Math.Log(Math.Abs(revAmperageNew)), 1) + 0.1;
        // Calculate true first value for y-axis based on upper bound and number of labels
        yTrueFirstValue = upBound - (transform.GetChild(2).transform.GetChild(3).GetChild(2).childCount - 1) * 0.1;
        // Set y-axis labels based on calculated bounds
        for (int i = 0; i < yLabels.childCount; ++i)
        {
            yLabels.GetChild(i).GetComponent<TextMeshProUGUI>().text = AppScript.NormaliseValue((float)upBound, 1);
            upBound -= 0.1;
        }
        // Get reference to x-axis labels and calculate left bound based on contraption zone data
        var xLabels = resultPage.transform.GetChild(3).GetChild(3);
        var unedLeftBound = 1000 / (contraptionZoneData.RoomTemperature + 273 + 20);
        leftBound = (float)(Math.Floor(unedLeftBound / 0.05) * 0.05);
        // Calculate true first value for x-axis
        xTrueFirstValue = leftBound;
        // Set x-axis labels based on calculated bounds
        for (int i = 0; i < xLabels.childCount; ++i)
        {
            xLabels.GetChild(i).GetComponent<TextMeshProUGUI>().text = AppScript.NormaliseValue((float)leftBound, 2);
            leftBound += 0.05;
        }
    }

    public void AddLineToGraph(float voltage, float amperage)
    {
        // Calculate graph coordinates
        var x = voltage;
        var y = amperage;
        // Adjust x coordinate to align with graph scale
        x -= (float)xTrueFirstValue;
        y -= (float)yTrueFirstValue;
        // Store coordinates in lists
        xList.Add(x);
        yList.Add(y);
        // Instantiate dot at calculated position and parent to graph field
        var dot = Instantiate(dotObj);
        dot.transform.SetParent(graphField.transform, false);
        // Set dot position based on graph coordinates, scaling, and pixel size
        dot.transform.localPosition = new Vector3((float)(zero.x + x * pixelSize * xPixels / xFirstValue),
            (float)(zero.y + y * scale * pixelSize * yPixels / yFirstValue), -105f);
        //if (xList.Count > 1)
        //{
        //    // If there is more than one point, draw a line connecting the last two points
        //    var previousDotPosition = new Vector3((float)(zero.x + xList[xList.Count - 2] * pixelSize * xPixels / xFirstValue),
        //        (float)(zero.y + yList[yList.Count - 2] * scale * pixelSize * yPixels / yFirstValue), -10f);
        //    var line = Instantiate(lineObj);
        //    line.transform.SetParent(graphField.transform, false);
        //    // Set line position to midpoint between current and previous dot
        //    line.transform.localPosition = (dot.transform.localPosition + previousDotPosition) / 2;
        //    // Calculate angle for line rotation based on slope between points
        //    var angleRad = Math.Atan((dot.transform.localPosition.y - previousDotPosition.y) /
        //        (dot.transform.localPosition.x - previousDotPosition.x));
        //    var angleDeg = angleRad * Mathf.Rad2Deg;
        //    line.transform.localRotation = Quaternion.Euler(0, 0, 90 + (float)angleDeg);
        //    // Calculate length of line based on distance between points
        //    var dx = dot.transform.localPosition.x - previousDotPosition.x;
        //    var dy = dot.transform.localPosition.y - previousDotPosition.y;
        //    var lineLength = (float)Math.Sqrt(dx * dx + dy * dy);
        //    // Scale line to match calculated length
        //    line.transform.localScale = new Vector3(0.5f, lineLength / 2f, 0.5f);
        //}
    }

    public void AddTestLines()
    {
        //Drawing graphs with test data to check its work
        for (int i = 0; i < testXList.Count; ++i)
            AddLineToGraph((float)testXList[i], (float)testYList[i]);
    }
}
