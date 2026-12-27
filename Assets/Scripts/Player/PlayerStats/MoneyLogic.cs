using UnityEngine;

public class MoneyLogic : MonoBehaviour
{
private int currentMoney = 0;
private int maxMoney = 9999;
private int minMoney = 0;
public SymbolTextElement uiElement;
public StatsAnimation moneyStatAnimation;

void Awake()
{
    UpdateMoneyUI(currentMoney);
}

public void UpdateMoneyUI(int amount)
{
    uiElement.UpdateUIElement(amount.ToString());
}

public void IncreaseMoney(int amount)
{
    if (amount <= 0) return;

    int added = Mathf.Min(amount, maxMoney - currentMoney);
    if (added <= 0) return;

    currentMoney += added;
    moneyStatAnimation.StartStatAnimation("+" + added);
    UpdateMoneyUI(currentMoney);
}

public void DecreaseMoney(int amount)
{
    if (amount <= 0) return;

    int deducted = Mathf.Min(amount, currentMoney - minMoney);
    if (deducted <= 0) return;

    currentMoney -= deducted;
    moneyStatAnimation.StartStatAnimation("-" + deducted);
    UpdateMoneyUI(currentMoney);
}

public void ResetMoney()
{
    currentMoney = 0;
    UpdateMoneyUI(currentMoney); 
}

}
