using UnityEngine;
using UnityEngine.UI;

public class Task5 : MonoBehaviour, ITask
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
        SocketsSystemScript socketSystem = obj.SocketSystem.GetComponent<SocketsSystemScript>();

        return socketSystem.IsAllMatched && socketSystem.AssembledCircuit == CircuitType.Reverse;
    }
}
