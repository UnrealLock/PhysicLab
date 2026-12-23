using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class AppScript : MonoBehaviour
{
    // References to other scripts and game objects
    ContraptionZoneData contraptionZoneData;
    GameObject graphicPage;
    GameObject resultPage;
    GraphCreatorScript graphCreatorScript;
    SecondGraphCreatorScript secondGraphCreatorScript;
    // Saved voltages for graphing
    List<double> savedVoltages;
    List<double> savedTemperatures;
    // User inputs
    float tempInput;
    // Temperature
    TextMeshProUGUI tempField;
    double heatAmount = 0;
    int timer = 0;
    //Flags
    bool RandomRevAmpCooldown = false;
    //For Tasks
    public bool IsTempCorrect = false;

    private static readonly double[] Task4Required = { 0.0, 0.05, 0.10, 0.15, 0.20, 0.22, 0.24, 0.26, 0.28, 0.30 };
    public bool IsTask4Correct => savedVoltages != null && Task4Required.All(req => savedVoltages.Contains(req));

    private static readonly double[] Task6Required = { 0.0, -0.02, -0.04, -0.06, -0.08, -0.10, -0.15, -0.20, -0.25, -0.30 };
    public bool IsTask6Correct => savedVoltages != null && Task6Required.All(req => savedVoltages.Contains(req));

    public bool IsTask8Correct => savedTemperatures != null && savedTemperatures.Count >= 10;

    // Start is called before the first frame update
    void Start()
    {
        // Get references to other scripts and game objects
        contraptionZoneData = GameObject.FindGameObjectWithTag("ContraptionZone").GetComponent<ContraptionZoneData>();
        graphicPage = gameObject.transform.GetChild(1).gameObject;
        resultPage = gameObject.transform.GetChild(2).gameObject;
        graphCreatorScript = gameObject.transform.GetComponent<GraphCreatorScript>();
        secondGraphCreatorScript = gameObject.transform.GetComponent<SecondGraphCreatorScript>();
        savedVoltages = new List<double>();
        savedTemperatures = new List<double>();
        tempField = resultPage.transform.GetChild(1).GetChild(1).GetComponent<TextMeshProUGUI>();
        //tempField.text = NormaliseValue((float)contraptionZoneData.RoomTemperature + 273, 1);
        SetSecondGraph();
    }

    // Update is called once per frame
    void Update()
    {
        // Monitor data and check user inputs
        MonitoreVoltage();
        CheckDataCorrect();
        MonitoreTemperature();
        AddRandomToRevAmperage();
    }

    void FixedUpdate()
    {
        int changeValueTime = 300;
        int updateRate = 50;
        ++timer;
        //Debug.Log(timer);
        heatAmount = System.Math.Round(heatAmount, 6);
        if (heatAmount < 19.99 && contraptionZoneData.IsFurnaceOn)
        {
            if (timer > changeValueTime / updateRate)
            {
                heatAmount += 2.0 / updateRate;
                contraptionZoneData.RoomTemperature += 2.0 / updateRate;
                tempField.text = NormaliseValue((float)contraptionZoneData.RoomTemperature + 273, 1);
                timer = 0;
                MonitoreAmperage();
                MonitoreRevAmperage();
            }
        }
        else if (heatAmount > 0 && !contraptionZoneData.IsFurnaceOn)
        {
            if (timer > changeValueTime / updateRate)
            {
                heatAmount -= 1.0 / updateRate;
                contraptionZoneData.RoomTemperature -= 1.0 / updateRate;
                tempField.text = NormaliseValue((float)contraptionZoneData.RoomTemperature + 273, 1);
                timer = 0;
                MonitoreAmperage();
                MonitoreRevAmperage();
            }
        }
        else
            timer = 0;
    }

    void MonitoreVoltage()
    {
        // Get voltage text component
        var voltageField = transform.GetChild(1).GetChild(0);
        var voltageText = voltageField.GetChild(1).GetComponent<TextMeshProUGUI>();
        // Parse voltage value
        var voltageValue = contraptionZoneData.IsSystemOn ? double.Parse(voltageText.text) : 0.0;
        // Update value if system is on and there is a significant change
        if (System.Math.Abs(contraptionZoneData.Voltage - voltageValue) > 0.001)
        {
            // Update voltage text
            if (contraptionZoneData.IsSystemOn)
                voltageText.text = NormaliseValue((float)System.Math.Round(contraptionZoneData.Voltage, 2), 2);
            else
                voltageText.text = NormaliseValue(0.0f, 2);
            MonitoreAmperage();
            MonitoreRevAmperage();
        }
    }

    void MonitoreAmperage()
    {
        var amperageField = transform.GetChild(1).GetChild(1);
        // Get amperage text component
        var amperageText = amperageField.GetChild(1).GetComponent<TextMeshProUGUI>();
        //Get current coil amperage
        // Calculate lamp amperage value based on the formula
        var mn = Math.Exp((-1 * contraptionZoneData.PermZone * ContraptionZoneData.elCharge)
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273)));
        var exponent = Math.Exp(ContraptionZoneData.elCharge * contraptionZoneData.Voltage
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273)));
        var amperageNew = mn * 10e2 * (exponent - 1);
        if (!contraptionZoneData.IsSystemOn || contraptionZoneData.currentConnection == CircuitType.Reverse)
            amperageNew = 0.0;
        contraptionZoneData.Amperage = amperageNew;
        var newAmperageText = NormaliseValue((float)System.Math.Round(amperageNew, 2), 2);
        while (newAmperageText.Length < 6)
            newAmperageText = "0" + newAmperageText;
        amperageText.text = newAmperageText;
    }

    void MonitoreRevAmperage()
    {
        var revAmperageField = transform.GetChild(1).GetChild(2);
        // Get reverse amperage text component
        var revAmperageText = revAmperageField.GetChild(1).GetComponent<TextMeshProUGUI>();
        // Calculate lamp amperage value based on the formula
        var mn = Math.Exp((-1 * contraptionZoneData.PermZone * ContraptionZoneData.elCharge)
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273)));
        var exponent = Math.Exp(1 * ContraptionZoneData.elCharge * contraptionZoneData.Voltage
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273)));
        var revAmperageNew = mn * 10e5 * (exponent - 1);
        if (!contraptionZoneData.IsSystemOn || contraptionZoneData.currentConnection == CircuitType.Forward)
            revAmperageNew = 0.0;
        contraptionZoneData.RevAmperage = revAmperageNew;
        revAmperageText.text = NormaliseValue((float)System.Math.Round(revAmperageNew, 2), 2);
        resultPage.transform.GetChild(2).GetChild(1).GetComponent<TextMeshProUGUI>().text =
            NormaliseValue((float)System.Math.Round(revAmperageNew, 2), 2);

    }

    private float lastTimeUsed = -100f;
    private const float CooldownDuration = 1f;

    void AddRandomToRevAmperage()
    {
        if (!contraptionZoneData.IsSystemOn || contraptionZoneData.currentConnection == CircuitType.Forward)
            return;
        if (Time.time - lastTimeUsed < CooldownDuration)
            return;
        lastTimeUsed = Time.time;
        float randomValue = UnityEngine.Random.Range(0f, 0.05f);
        var revAmperageText = transform.GetChild(1).GetChild(2).GetChild(1).GetComponent<TextMeshProUGUI>();
        revAmperageText.text = NormaliseValue((float)contraptionZoneData.RevAmperage + randomValue, 2);
        resultPage.transform.GetChild(2).GetChild(1).GetComponent<TextMeshProUGUI>().text =
            NormaliseValue((float)contraptionZoneData.RevAmperage + randomValue, 2);
    }


    void MonitoreTemperature()
    {
        if (contraptionZoneData.IsFurnaceOn)
            return;
        var temperatureText = tempField.text;
        var newTemperatureText = resultPage.transform.GetChild(0).GetChild(2).GetComponent<TMP_InputField>().text;
        var currentTemperature = float.Parse(temperatureText) - 273 - heatAmount;
        float.TryParse(newTemperatureText, out var newTemperature);
        if (System.Math.Abs(currentTemperature - newTemperature) > 0.001)
            tempField.text = NormaliseValue(newTemperature + 273 + (float)heatAmount, 1);
    }

    public void AddData()
    {
        var voltageField = transform.GetChild(1).GetChild(0);
        var voltageText = voltageField.GetChild(1).GetComponent<TextMeshProUGUI>();
        var voltageValue = float.Parse(voltageText.text);
        var amperageField = transform.GetChild(1).GetChild(1);
        if (contraptionZoneData.currentConnection == CircuitType.Reverse)
            amperageField = transform.GetChild(1).GetChild(2);
        var amperageText = amperageField.GetChild(1).GetComponent<TextMeshProUGUI>();
        var currentLampAmperage = float.Parse(amperageText.text);
        // Add data point to graph and tablet if voltage is new and system is on
        if (savedVoltages.Contains(System.Math.Round(voltageValue, 3)) || !contraptionZoneData.IsSystemOn) return;
        savedVoltages.Add(System.Math.Round(voltageValue, 3));
        graphCreatorScript.AddAmperageLine(voltageValue, currentLampAmperage);
    }

    public void AddSecondData()
    {
        var temperatureField = transform.GetChild(2).GetChild(1);
        var temperatureText = temperatureField.GetChild(1).GetComponent<TextMeshProUGUI>();
        var temperatureValue = float.Parse(temperatureText.text);
        var amperageField = transform.GetChild(2).GetChild(2);
        var amperageText = amperageField.GetChild(1).GetComponent<TextMeshProUGUI>();
        var amperageValue = float.Parse(amperageText.text);
        if (savedTemperatures.Contains(System.Math.Round(temperatureValue, 3)) || !contraptionZoneData.IsSystemOn
            || (contraptionZoneData.Voltage + 0.3) < -0.001 || !IsTempCorrect
            || contraptionZoneData.currentConnection != CircuitType.Reverse) return;
        savedTemperatures.Add(System.Math.Round(temperatureValue, 3));
        secondGraphCreatorScript.AddLineToGraph(1000 / temperatureValue,
            (float)System.Math.Log(System.Math.Abs(amperageValue)));
    }

    void SetSecondGraph()
    {
        var labels = resultPage.transform.GetChild(3).GetChild(2);
        var mn = Math.Exp((-1 * contraptionZoneData.PermZone * ContraptionZoneData.elCharge)
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273 + 20)));
        var exponent = Math.Exp(1 * ContraptionZoneData.elCharge * -0.3
            / (ContraptionZoneData.k * (contraptionZoneData.RoomTemperature + 273 + 20)));
        var revAmperageNew = mn * 10e5 * (exponent - 1);
        var upBound = Math.Round(Math.Log(Math.Abs(revAmperageNew)), 1, MidpointRounding.AwayFromZero) + 0.1;
        for (int i = 0; i < labels.childCount; ++i)
        {
            labels.GetChild(i).GetComponent<TextMeshProUGUI>().text = NormaliseValue((float)upBound,1);
            upBound -= 0.1;
        }
    }

    public void ShowResultPage()
    {
        // Show result page and hide graphic page
        resultPage.SetActive(true);
        graphicPage.SetActive(false);
    }

    public void ShowGraphicPage()
    {
        // Show graphic page and hide result page
        graphicPage.SetActive(true);
        resultPage.SetActive(false);
    }

    void CheckDataCorrect()
    {
        // If result page is not active, do nothing
        if (!resultPage.activeSelf)
            return;
        // Get input fields for charge and power
        var tempInputField = resultPage.transform.GetChild(0).GetChild(2).GetComponent<TMP_InputField>();
        // Check charge input if text field is not empty
        if (tempInputField.text != "")
        {
            // Get new charge input value and check if it can be parsed to float
            if (!float.TryParse(tempInputField.text.Replace('.', ','), out var newTempInput))
                return;
            // Check if input has changed significantly
            if (System.Math.Abs(newTempInput - tempInput) > 0.01)
            {
                tempInput = newTempInput;
                // Check if input is within 5% of expected value and update color accordingly
                if (System.Math.Abs(tempInput - (contraptionZoneData.RoomTemperature - heatAmount)) < 0.2)
                {
                    //tempInputField.textComponent.color = Color.green;
                    IsTempCorrect = true;
                }
                else
                {
                    //tempInputField.textComponent.color = Color.black;
                    IsTempCorrect = false;
                }
            }
        }
    }

    string NormaliseValue(float value, int degree)
    {
        //Convert float to string with necessary number of decimal places
        var stringValue = System.Math.Round(value, degree).ToString();
        var indexOfDot = stringValue.IndexOf(',');
        if (degree == 0)
            return stringValue;
        if (indexOfDot == -1 && degree > 0)
            stringValue = string.Concat(stringValue, ",0");
        while (stringValue.Split(',')[1].Length < degree)
            stringValue = string.Concat(stringValue, "0");
        return stringValue;
    }
}
