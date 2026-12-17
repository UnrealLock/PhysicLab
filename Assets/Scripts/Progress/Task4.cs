using UnityEngine;
using UnityEngine.UI;

public class Task4 : MonoBehaviour, ITask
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

        if (app != null)
            return app.GetComponent<AppScript>().IsTask4Correct;

        return false;
    }
}
