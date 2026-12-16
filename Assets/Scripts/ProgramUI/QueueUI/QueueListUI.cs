using System.Collections.Generic;
using UnityEngine;

public class QueueListUI : MonoBehaviour
{

public GameObject queueUIParent;
public GameObject emptyUIPrefab;

public List<GameObject> queueUIObjects = new();
public List<Vector2> queueUIPositions = new();

[Header("Spacing Parameters")]
private const int QUEUEUI_SPACING_THESHOLD = 8; //when the queue exceeds 8 programs, the spacing will decrease
private const float QUEUEUI_SPACING = 2.5f;
private const float QUEUEUI_LENGTH = 20f;

private void MoveQueueUIObjects()
{
    if(queueUIObjects.Count != queueUIPositions.Count) return;

    for(int i = 0; i < queueUIObjects.Count; i++)
    {   
        queueUIObjects[i].transform.SetParent(queueUIParent.transform);
        queueUIObjects[i].transform.position = (Vector2)queueUIParent.transform.position + queueUIPositions[i];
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
    newQueueUI.GetComponent<SpriteRenderer>().sprite = newQueueProgram.queueUISprite;

    queueUIObjects.Add(newQueueUI);

    GenerateQueueUIPositions();
    MoveQueueUIObjects();
}

public void RemoveFirstQueueUI()
{
    if(queueUIObjects.Count == 0) return;

    Destroy(queueUIObjects[0]);
    queueUIObjects.RemoveAt(0);

    GenerateQueueUIPositions();
    MoveQueueUIObjects();
}

private void ClearQueueUIObjects()
{
    if(queueUIObjects.Count == 0) return;

    foreach(GameObject obj in queueUIObjects)
    {
        Destroy(obj);
    }

    queueUIObjects.Clear();
    queueUIPositions.Clear();
}

}
