using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TermometrControllerScript : MonoBehaviour
{
    // Start is called before the first frame update
    ContraptionZoneData contraptionZoneData;
    TextMeshProUGUI text;
    double currentTemperature;
    void Start()
    {
        contraptionZoneData = GameObject.FindGameObjectWithTag("ContraptionZone").GetComponent<ContraptionZoneData>();
        text = transform.GetChild(0).GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if (System.Math.Abs(currentTemperature - contraptionZoneData.RoomTemperature) > 0.0001)
        {
            currentTemperature = contraptionZoneData.RoomTemperature;
            text.text = NormaliseValue((float)currentTemperature, 2);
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
