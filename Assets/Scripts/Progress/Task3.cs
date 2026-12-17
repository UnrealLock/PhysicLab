using UnityEngine;
using UnityEngine.UI;

public class Task3 : MonoBehaviour, ITask
{
    public bool isResolved { get; set; }
    public GameObject NextButton { get; set; }
    [SerializeField] GameObject nextButton;

    void Awake()
    {
        NextButton = nextButton;
    }

    public void ResetTask()
    {
        NextButton.GetComponent<Button>().interactable = false;
    }

    public bool TaskCondition(ProgressManager obj)
    {
        var app = GameObject.Find("App(Clone)");
        var contrataptionZoneData = obj.ContrataptionZoneData.GetComponent<ContraptionZoneData>();

        if (app != null)
            return app.GetComponent<GraphCreatorScript>().IsHaveOnePoint && contrataptionZoneData.Voltage == 0.0;

        return false;
    }
}
