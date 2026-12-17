using UnityEngine;
using UnityEngine.UI;

public class Task2 : MonoBehaviour, ITask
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
        ContraptionZoneData contraptionZoneData = obj.ContrataptionZoneData.GetComponent<ContraptionZoneData>();

        return contraptionZoneData.IsSystemOn;
    }
}
