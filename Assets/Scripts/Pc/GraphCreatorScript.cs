using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GraphCreatorScript : MonoBehaviour
{
    ContraptionZoneData contraptionZoneData;
    // Test graph data
    List<double> testXList = new List<double>() { -0.3, -0.2, -0.1, 0, 0.1, 0.2, 0.3 };
    List<double> testYList = new List<double>() { 0, 40, 80, 120, 160, 200, 240 };
    // Lists to store graph points
    List<double> amperageXList = new List<double>();
    List<double> amperageYList = new List<double>();
    List<double> revAmperageXList = new List<double>();
    List<double> revAmperageYList = new List<double>();
    // Graph parameters
    // Coordinates of graph zero point
    Vector2 zero;
    // Scale of how much graph height is reduced
    double scale;
    // Size of one pixel in graph units
    double pixelSize = 1.455;
    // Pixels per graph unit
    double xPixels = 10;
    double yPixels = 4;
    // First graph values for scaling
    double xFirstValue = 0.1;
    double yFirstValue = 20;
    double yRevFirstValue = -2;
    // References to game objects
    GameObject graphField;
    GameObject dotObj;
    GameObject lineObj;

    // Property to check if any graphic exists
    public bool IsHaveOnePoint = false;
    // Property to check if record data exists
    //public bool IsRecordData() => xList.Count >= 20;

    void Start()
    {
        contraptionZoneData = GameObject.FindGameObjectWithTag("ContraptionZone").GetComponent<ContraptionZoneData>();
        // Get reference to graph field
        graphField = transform.GetChild(1).GetChild(4).gameObject;
        // Get zero point position
        zero = graphField.transform.GetChild(0).transform.localPosition;
        // Calculate scale based on graph field aspect ratio
        scale = graphField.GetComponent<RectTransform>().rect.size.x / graphField.GetComponent<RectTransform>().rect.size.y - 0.65;
        // Load dot and line prefabs
        dotObj = Resources.Load<GameObject>("Objects/Pc/App/Dot");
        lineObj = Resources.Load<GameObject>("Objects/Pc/App/Line");
        SetGraph();
        //AddLineToGraphTest();
    }

    // Масштабирование графика и установка подписей осей
    void SetGraph()
    {
        // Get reference to graph page and y-axis labels
        var graphPage = transform.GetChild(1);
        var yLabels = graphPage.transform.GetChild(5);
        // Calculate maximum amperage based on contraption zone data and physical constants
        var mn = Math.Exp((-1 * contraptionZoneData.PermZone * ContraptionZoneData.elCharge)
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273)));
        var exponent = Math.Exp(ContraptionZoneData.elCharge * 0.3
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273)));
        var amperageNew = mn * 10e2 * (exponent - 1);
        var upBound = Mathf.Floor((float)amperageNew / 10f) * 10 + 10;
        // Calculate minimum step size for y-axis labels based on upper bound and number of labels
        var minStep = upBound / (yLabels.childCount - 2);
        // Round step size to nearest multiple of 5 for better readability
        var step = Mathf.Ceil((float)minStep / 5) * 5;
        // Set first y-axis label value and update labels with calculated values
        yFirstValue = step;
        float currentValue = 0;
        for (int i = yLabels.childCount - 2; i >= 0; --i)
        {
            yLabels.GetChild(i).GetComponent<TextMeshProUGUI>().text = AppScript.NormaliseValue(currentValue, 0);
            currentValue += step;
        }
        // Calculate minimum reverse amperage based on contraption zone data and physical constants
        exponent = Math.Exp(ContraptionZoneData.elCharge * -0.3
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273)));
        var revAmperageNew = mn * 10e5 * (exponent - 1);
        var downBound = Mathf.Floor((float)revAmperageNew);
        // Set first reverse y-axis label value and update last label with calculated value
        yRevFirstValue = downBound;
        yLabels.GetChild(yLabels.childCount - 1).GetComponent<TextMeshProUGUI>().text = AppScript.NormaliseValue(downBound, 0);
    }

    // Update is called once per frame
    void Update()
    {

    }

    void AddLineToGraph(float voltage, float amperage, List<double> xList, List<double> yList, float yFirstValue)
    {
        // Calculate graph coordinates
        var x = voltage;
        var y = amperage;
        x += 0.3f;
        // Store coordinates in lists
        xList.Add(x);
        yList.Add(y);
        // Set flag indicating at least one point exists
        IsHaveOnePoint = true;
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

    public void AddAmperageLine(float voltage, float amperage)
    {
        if (voltage > 0)
            AddLineToGraph(voltage, amperage, amperageXList, amperageYList, (float)yFirstValue);
        else if (voltage < 0)
            AddLineToGraph(voltage, amperage, revAmperageXList, revAmperageYList, -1 * (float)yRevFirstValue);
        else
        {
            AddLineToGraph(voltage, amperage, amperageXList, amperageYList, (float)yFirstValue);
            AddLineToGraph(voltage, amperage, revAmperageXList, revAmperageYList, -1 * (float)yRevFirstValue);
        }
    }

    public void AddLineToGraphTest()
    {
        // Add test data points to the graph to see its work
        for (int i = 0; i < testXList.Count; ++i)
            AddLineToGraph((float)testXList[i], (float)testYList[i], amperageXList, amperageYList, (float)yFirstValue);
    }
}
