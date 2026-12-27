using UnityEngine;
using System;
using System.Collections.Generic;

public class QueueListData : MonoBehaviour
{

private GameObject currentProgram;
private ProgramType currentProgramType;

public List<QueueParameter> queueList = new();

private ProgramListData attackProgramList;
private ProgramListData defenseProgramList;

private ProgramUI attackProgramUI;
private ProgramUI defenseProgramUI;

private QueueDataCollector queueDataCollector;
private QueueListUI queueListUI;

public GameObject player;
private PlayerLogic playerLogic;
private  PlayerTargeting playerTargeting;
private CustomAnimator playerAnimator;

public GameObject dashProgramManager;

public static event Action OnProgramAddedToQueue;
public static event Action OnProgramCompletion;

void Update()
{
    if (Input.GetKeyDown(KeyCode.V))
    {
        ClearQueue(null, 1);  
    }    
}

void Awake()
{
    attackProgramList = GameObject.Find("AttackUIManager").GetComponent<ProgramListData>();
    defenseProgramList = GameObject.Find("DefenseUIManager").GetComponent<ProgramListData>();
    attackProgramUI = GameObject.Find("AttackUIManager").GetComponent<ProgramUI>();
    defenseProgramUI = GameObject.Find("DefenseUIManager").GetComponent<ProgramUI>();
    queueDataCollector = FindObjectOfType<QueueDataCollector>();
    queueListUI = FindObjectOfType<QueueListUI>();

    if(player != null)
    {
        playerLogic = player.GetComponent<PlayerLogic>();
        playerTargeting = player.GetComponent<PlayerTargeting>();
        playerAnimator = player.GetComponent<CustomAnimator>();
    }

    if(playerAnimator != null)
    {
        playerAnimator.OnAnimationComplete += ContinueQueue;
    }
}

public void ClearQueue(HitInfo hitInfo, int startingIndex = 1) //starting index should always be 0 or 1
{
    if((startingIndex != 0 && startingIndex != 1)
    || queueList.Count <= 0) return;
    
    //first, remove QueueParameters from queueList here in QueueListData.cs
    queueList.RemoveRange(startingIndex, queueList.Count - startingIndex);       
    //Second correct QueueUI in QueueListUI.cs
    queueListUI.RemoveQueueUI(startingIndex);
    //Lastly, correct QueueUI in both instances of ProgramUI.cs

    ProgramType type = ProgramType.Other;

    if(startingIndex == 1)
    {
        type = currentProgramType;
    }

    attackProgramList.ResetNextInQueueIndex(type);
    defenseProgramList.ResetNextInQueueIndex(type);
    attackProgramUI.UpdateQueueUIEndofRound(type);
    defenseProgramUI.UpdateQueueUIEndofRound(type);  
}

public Vector2 EndOfQueueDestination()
{
    if(queueList.Count == 0)
    {   
        return player.transform.position; 
    }
    else
    {
        return queueList[^1].destination;   
    }
}

public void AddProgramToQueue(ProgramType programType)
{
    GameObject nextProgramObject;

    if(programType == ProgramType.Attack)
    {
        nextProgramObject = attackProgramList.NextProgramInQueue();   
    }
    else if(programType == ProgramType.Defense)
    {
        nextProgramObject = defenseProgramList.NextProgramInQueue();
    }
    else
    {
        nextProgramObject = dashProgramManager;
    }

    if(nextProgramObject == null) return;

    OnProgramAddedToQueue?.Invoke();

    if(programType == ProgramType.Attack)
    {
        attackProgramUI.UpdateQueueUIOnClick();   
    }
    else if (programType == ProgramType.Defense)
    {
        defenseProgramUI.UpdateQueueUIOnClick();      
    }
    else
    {
        //Anything that might need to happen immediately after a DASH is queued should go here
    }

    QueueParameter nextQueueProgram = queueDataCollector.CollectQueueData(nextProgramObject, programType);
    queueList.Add(nextQueueProgram);

    //here we create a new queueUIObject and add / reorder queueUI on QueueListData
    if(queueListUI != null)
    {
        queueListUI.AddQueueUIObject(nextQueueProgram);
    }

    UpdateTargetingParameters(nextProgramObject, programType);

    if(queueList.Count == 1)
    {
        StartQueue(programType);
    }
}

//This method removes the designated index from the queue and every index after
void RemoveFromQueue(int startingIndex)
{
    if(startingIndex >= queueList.Count) return;

    for(int i = startingIndex; i < queueList.Count; i++)
    {
        queueList.RemoveAt(i);
    }
}

private void UpdateTargetingParameters(GameObject programObject, ProgramType programType)
{
    Program nextProgram = programObject.GetComponent<Program>();
    playerTargeting.ChangeTargetingRange(nextProgram.targetingRange, programType);
}

public void StartQueue(ProgramType programType)
{
    currentProgramType = programType;

    if(programType == ProgramType.Attack ||
    programType == ProgramType.Defense)
        {
            currentProgram = Instantiate(queueList[0].program, player.transform);
        }
    else if (programType == ProgramType.Dash)
        {
            dashProgramManager.GetComponent<Program>().FireProgram(queueList[0]);
            return;
        }

    currentProgram.GetComponent<Program>().FireProgram(queueList[0]);
}

public void ContinueQueue(ProgramType completedType)
{
    if(completedType == ProgramType.Other) return;

    OnProgramCompletion?.Invoke();

    //First, remove and destroy the program that just completed, update QueueListUI
    if(queueList.Count > 0 && queueList[0].programType == completedType)
    {
        Destroy(currentProgram);
        queueList.RemoveAt(0);
        queueListUI.RemoveFirstQueueUI();
    }
    else
    {
        return;
    }

    //Second, update ProgramUI and ProgramListData
    if(completedType == ProgramType.Attack)
    {
        attackProgramUI.ScrollOrSetupNewHand();
    }
    else if(completedType == ProgramType.Defense)
    {
        defenseProgramUI.ScrollOrSetupNewHand();
    }
    else if(completedType == ProgramType.Dash)
    {
        dashProgramManager.GetComponent<DashChargeFiring>().OnDashCompleted(completedType);
        playerLogic.RecordPlayerTilePosition();
    }

    //Third, run the next in queue, if there is something left in the queue
    //If nothing is left in queue, return to player idle animation state
    if(queueList.Count > 0)
    {
        //Debug.Log("Trying to start queue again...");

        StartQueue(queueList[0].programType);  
    }
    else
    {
        playerLogic.StartIdleAnimation(ProgramType.Other);
    }
}

void OnDestroy()
{
    playerAnimator.OnAnimationComplete -= ContinueQueue;
}

bool AreThereMovementProgramsAhead()
{
    foreach(QueueParameter queueProgram in queueList)
    {
        if (queueProgram.isMovementProgram)
        {
            return true;
        }
    }
    return false;
}

}
