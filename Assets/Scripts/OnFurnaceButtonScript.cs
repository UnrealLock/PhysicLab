using System.Collections;
using UnityEngine;

public class OnFurnaceButtonScript : MonoBehaviour, IClickable
{
    [SerializeField] private GameObject message;
    [SerializeField] private GameObject messageFurnace;
    [SerializeField] private GameObject messageFurnaceSwitch;

    ContraptionZoneData contraptionZoneData;
    SocketsSystemScript socketsSystemScript;

    AppScript appScript;

    // Flag to indicate if the system is activated
    public bool IsActivated = false;

    // Rotation delta for visual effect
    private float rotationDelta = 15f;

    public Material emissionMaterial;
    private Material defaultMaterial;
    // Start is called before the first frame update
    void Start()
    {
        contraptionZoneData = GameObject.FindGameObjectWithTag("ContraptionZone").GetComponent<ContraptionZoneData>();
        socketsSystemScript = GameObject.FindGameObjectWithTag("SocketsSystem").transform.GetComponent<SocketsSystemScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!socketsSystemScript.IsAllMatched && IsActivated)
        {
            FinishFurnace();
        }

        if (appScript == null)
        {
            appScript = GameObject.FindGameObjectWithTag("App").GetComponent<AppScript>();
        }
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
        rot.x += rotationDelta;
        transform.eulerAngles = rot;
        // Set activated flag
        contraptionZoneData.IsFurnaceOn = true;
        IsActivated = true;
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
        rot.x -= rotationDelta;
        transform.eulerAngles = rot;
        // Reset activated flag
        contraptionZoneData.IsFurnaceOn = false;
        IsActivated = false;
    }

    System.Collections.IEnumerator Cooldown(float cooldownTimer)
    {
        // Set cooldown flag and wait for the specified time
        yield return new WaitForSeconds(cooldownTimer);
    }

    IEnumerator ShowMessage(GameObject message) // message if the sockets are matched wrong
    {
        message.SetActive(true);
        yield return new WaitForSeconds(1.2f);
        message.SetActive(false);
    }

    public void OnLeftClick()
    {
        if (!contraptionZoneData.IsFurnaceOn && socketsSystemScript.IsAllMatched && !IsActivated && appScript.IsTempCorrect)
        {
            StartFurnace();
            StartCoroutine(Cooldown(0.5f));
        }
        else if (socketsSystemScript.IsAllMatched && IsActivated)
        {
            FinishFurnace();
            StartCoroutine(Cooldown(0.5f));
        }
        else if (!socketsSystemScript.IsAllMatched)
        {
            StartCoroutine(ShowMessage(message));
        }
        else if (socketsSystemScript.IsAllMatched
            && socketsSystemScript.AssembledCircuit == CircuitType.Forward)
        {
            StartCoroutine(ShowMessage(messageFurnaceSwitch));
        }
        else if (socketsSystemScript.IsAllMatched
            && !appScript.IsTempCorrect
            && socketsSystemScript.AssembledCircuit == CircuitType.Reverse)
        {
            StartCoroutine(ShowMessage(messageFurnace));
        }
    }

    public void OnRightClick()
    {
    }
}
