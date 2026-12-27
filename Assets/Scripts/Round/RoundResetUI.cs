using UnityEngine;

public class RoundResetUI : MonoBehaviour
{

private RoundManager roundManager;

public GameObject roundResetUIPrefab;
private GameObject roundResetUI;
private ButtonUIElement resetButton;

public Vector2 resetButtonPosition; //debugging position, to be added to later

private void Awake()
{
    GenerateGameOverUI();  
}

    private void FindDependencies()
{
    if(roundManager == null) roundManager = FindObjectOfType<RoundManager>();    
}

public void GenerateGameOverUI()
{
    GenerateResetButton(resetButtonPosition);
}

private void GenerateResetButton(Vector2 parentPosition)
{
    FindDependencies();

    if(roundResetUI != null) return;

    roundResetUI = Instantiate(roundResetUIPrefab, parentPosition, Quaternion.identity, gameObject.transform);
    resetButton = roundResetUI.GetComponent<ButtonUIElement>();

    resetButton.GenerateButton();

    //might need to change this slightly or add new function separate from SetupNewRound
    resetButton.OnButtonPressed += roundManager.ResetEntireGame;
}

private void OnDestroy()
{
    if(resetButton != null && roundManager != null)
    {
        resetButton.OnButtonPressed -= roundManager.ResetEntireGame;            
    }
}

}
