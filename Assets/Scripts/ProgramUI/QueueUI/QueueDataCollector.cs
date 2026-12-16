using UnityEngine;

[System.Serializable]
public struct QueueParameter
{
    public GameObject program;         //program prefab object
    public ProgramType programType;    //attack, defense, or dash program
    public Vector2 destination;        //movement destination for movement programs
    public Sprite previewSprite;       //rendered sprite on the board after queue
    public Sprite queueUISprite;       //rendered sprite in the QueueUI after queue
    public int facedDirection;         //0 for left, 1 for right
    public bool isMovementProgram;     //true for yes, false for no
}

public class QueueDataCollector : MonoBehaviour
{
    private MouseTracker mouseTracker;
    private QueueListData queueListData;
    private PlayerTargeting playerTargeting;
    
    void Start()
    {
        mouseTracker = FindObjectOfType<MouseTracker>();
        queueListData = FindObjectOfType<QueueListData>();
        playerTargeting = FindObjectOfType<PlayerTargeting>();
    }

    public QueueParameter CollectQueueData(GameObject program, ProgramType programType)
    {
        Program programData = program.GetComponent<Program>();

        Vector2 currentMousePos = mouseTracker.GetWorldMousePosition();
        QueueParameter queueParameter;

        queueParameter.program = program;
        queueParameter.programType = programData.programType;
        queueParameter.previewSprite = programData.animSprites[0];
        queueParameter.queueUISprite = programData.queueUISprite;

        if(currentMousePos.x > playerTargeting.ReturnTargetingOrigin().x)
        {
            queueParameter.facedDirection = 1;
        }
        else
        {
            queueParameter.facedDirection = -1;
        }

        queueParameter.isMovementProgram = programData.isMovementProgram;

        if (queueParameter.isMovementProgram)
        {
            queueParameter.destination = playerTargeting.ProgressTargetingOrigin(programType);
        }
        else
        {
            queueParameter.destination = queueListData.EndOfQueueDestination(); 
        }

        return queueParameter;
    }
}
