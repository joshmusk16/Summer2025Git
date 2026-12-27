using System.Collections.Generic;
using UnityEngine;

public class QueueListUI : MonoBehaviour
{

public GameObject queueUIParent;
public GameObject emptyUIPrefab;

public List<GameObject> queueUIObjects = new();
public List<Vector2> queueUIPositions = new();
public List<LerpUIHandler> queueUILerpHandlers = new();

[Header("Spacing Parameters")]
private const int QUEUEUI_SPACING_THESHOLD = 8; //when the queue exceeds 8 programs, the spacing will decrease
private const float QUEUEUI_SPACING = 2.5f;
private const float QUEUEUI_LENGTH = 20f;

private const float LERP_SPEED = 30f;
private const int SORTING_ORDER = 3;

private void MoveQueueUIObjects()
{
    if(queueUIObjects.Count != queueUIPositions.Count || 
    queueUIObjects.Count != queueUILerpHandlers.Count) return;

    for(int i = 0; i < queueUIObjects.Count; i++)
    {   
        queueUILerpHandlers[i].LocationLerp((Vector2)queueUIParent.transform.position + queueUIPositions[i], LERP_SPEED);
    }
}

private void GenerateQueueUIPositions()
{
    if(queueUIObjects.Count == 0) return;

    queueUIPositions.Clear();

    if(queueUIObjects.Count > QUEUEUI_SPACING_THESHOLD)
    {
        queueUIPositions.Clear();
        int amountOfQueueObjects = queueUIObjects.Count;

        for(int i = 0; i < queueUIObjects.Count; i++)
        {
            Vector2 position = new(i * QUEUEUI_LENGTH / amountOfQueueObjects, 0);
            queueUIPositions.Add(position);
        }
    }
    else
    {
        for(int i = 0; i < queueUIObjects.Count; i++)
        {
            Vector2 position = new(QUEUEUI_SPACING * i, 0);
            queueUIPositions.Add(position);
        }
    }
}

public void AddQueueUIObject(QueueParameter newQueueProgram)
{
    Vector2 spawnPosition = Vector2.zero; //temp
    GameObject newQueueUI = Instantiate(emptyUIPrefab, spawnPosition, Quaternion.identity, queueUIParent.transform);
    SpriteRenderer sr = newQueueUI.GetComponent<SpriteRenderer>();
    sr.sprite = newQueueProgram.queueUISprite;
    sr.sortingOrder = queueUIObjects.Count + SORTING_ORDER;

    queueUIObjects.Add(newQueueUI);
    queueUILerpHandlers.Add(newQueueUI.GetComponent<LerpUIHandler>());

    GenerateQueueUIPositions();

    //move the newly added program to new position first
    newQueueUI.transform.SetParent(queueUIParent.transform);
    newQueueUI.transform.position = (Vector2)queueUIParent.transform.position + queueUIPositions[^1];

    MoveQueueUIObjects();
}

public void RemoveFirstQueueUI()
{
    if(queueUIObjects.Count == 0) return;

    Destroy(queueUIObjects[0]);
    queueUILerpHandlers.RemoveAt(0);
    queueUIObjects.RemoveAt(0);

    GenerateQueueUIPositions();
    MoveQueueUIObjects();
}

//remove all queueUI except first queueUI
public void RemoveQueueUI(int startingIndex)
{
    int amount = queueUIObjects.Count;

    if(startingIndex != 0 && startingIndex != 1) return;

    for (int i = startingIndex; i < amount; i++)
    Destroy(queueUIObjects[i]);

    queueUIObjects.RemoveRange(startingIndex, amount - startingIndex);
    queueUILerpHandlers.RemoveRange(startingIndex, amount - startingIndex);
    queueUIPositions.RemoveRange(startingIndex, amount - startingIndex);
}

//remove all queueUI
private void ClearQueueUIObjects()
{
    if(queueUIObjects.Count == 0) return;

    foreach(GameObject obj in queueUIObjects)
    {
        Destroy(obj);
    }

    queueUILerpHandlers.Clear();
    queueUIObjects.Clear();
    queueUIPositions.Clear();
}

}
