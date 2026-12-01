using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnFurnaceButtonScript : MonoBehaviour, IClickable
{
    ContraptionZoneData contraptionZoneData;
    // Cooldown flag
    private bool isCooldown = false;
    // Rotation delta for visual effect
    private float rotationDelta = 15f;

    public Material emissionMaterial;
    private Material defaultMaterial;
    // Start is called before the first frame update
    void Start()
    {
        contraptionZoneData = GameObject.FindGameObjectWithTag("ContraptionZone").GetComponent<ContraptionZoneData>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void StartFurnace()
    {
        // Get the MeshRenderer component
        var renderer = GetComponent<MeshRenderer>();
        defaultMaterial = renderer.material;
        // Get the material
        //var mat = renderer.material;
        renderer.material = emissionMaterial;
        // Enable emission and set color to red
        //mat.EnableKeyword("_EMISSION");
        //mat.SetColor("_EmissionColor", Color.red * 1f);
        // Rotate the switch
        var rot = transform.eulerAngles;
        rot.x -= rotationDelta;
        transform.eulerAngles = rot;
        // Set activated flag
        contraptionZoneData.IsFurnaceOn = true;
    }

    public void FinishFurnace()
    {
        // Get the MeshRenderer component
        var renderer = GetComponent<MeshRenderer>();
        renderer.material = defaultMaterial;
        //var mat = renderer.material;
        // Disable emission
        //mat.DisableKeyword("_EMISSION");
        //mat.SetColor("_EmissionColor", Color.black);
        // Rotate the switch
        var rot = transform.eulerAngles;
        rot.x += rotationDelta;
        transform.eulerAngles = rot;
        // Reset activated flag
        contraptionZoneData.IsFurnaceOn = false;
    }

    System.Collections.IEnumerator Cooldown(float cooldownTimer)
    {
        // Set cooldown flag and wait for the specified time
        isCooldown = true;
        yield return new WaitForSeconds(cooldownTimer);
        isCooldown = false;
    }

    public void OnLeftClick()
    {
        if (!contraptionZoneData.IsFurnaceOn)
        {
            StartFurnace();
            StartCoroutine(Cooldown(0.5f));
        }
        else
        {
            FinishFurnace();
            StartCoroutine(Cooldown(0.5f));
        }
    }

    public void OnRightClick()
    {
    }
}
