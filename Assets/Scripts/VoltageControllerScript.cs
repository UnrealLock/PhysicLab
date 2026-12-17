using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Controls voltage adjustments via clickable dial and syncs its Z-axis rotation.
/// </summary>
public class VoltageControllerScript : MonoBehaviour, IClickable
{
    public double VoltageChangeValue = 0.01;
    private ContraptionZoneData contraptionZoneData;

    public float MinRotationZ = -180f;
    public float MaxRotationZ = 75f;

    private bool isOnCooldown = false;

    void Start()
    {
        contraptionZoneData = GameObject.FindGameObjectWithTag("ContraptionZone").GetComponent<ContraptionZoneData>();
        SyncRotationToVoltage();
    }

    /// <summary>
    /// Increases voltage magnitude clockwise.
    /// </summary>
    public void OnLeftClick()
    {
        ChangeVoltage(1);
    }

    /// <summary>
    /// Decreases voltage magnitude counter-clockwise.
    /// </summary>
    public void OnRightClick()
    {
        ChangeVoltage(-1);
    }

    /// <summary>
    /// Updates voltage within [0.0, 0.3] magnitude based on circuit polarity and wraps around on overflow.
    /// </summary>
    private void ChangeVoltage(int direction)
    {
        if (!contraptionZoneData.IsSystemOn || isOnCooldown)
            return;

        // Apply polarity sign based on current circuit connection
        int sign = contraptionZoneData.currentConnection == CircuitType.Reverse ? -1 : 1;

        double currentMagnitude = Math.Abs(contraptionZoneData.Voltage);
        double nextMagnitude = Math.Round(currentMagnitude + (VoltageChangeValue * direction), 2);

        // Wrap around within [0.0, 0.3] range
        if (nextMagnitude > 0.3)
            nextMagnitude = 0.0;
        else if (nextMagnitude < 0.0)
            nextMagnitude = 0.3;

        // Prevent negative zero (-0.0)
        contraptionZoneData.Voltage = nextMagnitude == 0.0 ? 0.0 : nextMagnitude * sign;

        SyncRotationToVoltage();
        StartCoroutine(Cooldown(0.2f));
    }

    /// <summary>
    /// Prevents rapid input clicks for the specified duration.
    /// </summary>
    private IEnumerator Cooldown(float cooldownTimer)
    {
        isOnCooldown = true;
        yield return new WaitForSeconds(cooldownTimer);
        isOnCooldown = false;
    }

    /// <summary>
    /// Applies calculated Z-axis angle to the dial transform.
    /// </summary>
    private void SyncRotationToVoltage()
    {
        var rot = transform.eulerAngles;
        rot.z = GetRotationFromVoltage(contraptionZoneData.Voltage);
        transform.eulerAngles = rot;
    }

    /// <summary>
    /// Maps voltage magnitude [0.0, 0.3] to Z-axis rotation [MinRotationZ, MaxRotationZ].
    /// </summary>
    private float GetRotationFromVoltage(double voltage)
    {
        float t = Mathf.InverseLerp(0.0f, 0.3f, (float)Math.Abs(voltage));
        return Mathf.Lerp(MinRotationZ, MaxRotationZ, t);
    }

    /// <summary>
    /// Resets voltage to 0.0 and returns the dial rotation to MinRotationZ (-180).
    /// </summary>
    public void ResetVoltage()
    {
        if (contraptionZoneData != null)
        {
            contraptionZoneData.Voltage = 0.0;
        }

        SyncRotationToVoltage();
    }
}
