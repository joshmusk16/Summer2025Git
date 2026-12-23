using UnityEngine;

public class StatsAnimation : MonoBehaviour
{
    public GameObject emptyTextObject;
    public Vector3 lerpDestination;
    public float lerpSpeed;

    public float X_TEXT_OFFSET;
    public float Y_TEXT_OFFSET;
    public float TEXT_SCALE;
    public int SORTING_ORDER;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            StartStatAnimation(Random.Range(0, 20).ToString());
        }
    }

    public void StartStatAnimation(string textInput)
    {
        GameObject textObject = Instantiate(emptyTextObject, gameObject.transform);
        LerpUIHandler lerpUIHandler = textObject.GetComponent<LerpUIHandler>();
        SymbolTextElement symbolTextElement = textObject.GetComponent<SymbolTextElement>();

        symbolTextElement.X_OFFSET = X_TEXT_OFFSET;
        symbolTextElement.Y_OFFSET = Y_TEXT_OFFSET;
        symbolTextElement.TEXT_SCALE = TEXT_SCALE;
        symbolTextElement.SORTING_ORDER = SORTING_ORDER;
       
        symbolTextElement.UpdateUIElement(textInput);
        lerpUIHandler.OnLocationLerpFinish += TextDestroyer;
        lerpUIHandler.LocationLerp(gameObject.transform.position + lerpDestination, lerpSpeed);
    }

    private void TextDestroyer(GameObject textObject)
    {
        textObject.GetComponent<LerpUIHandler>().OnLocationLerpFinish -= TextDestroyer;
        Destroy(textObject);
    }
}