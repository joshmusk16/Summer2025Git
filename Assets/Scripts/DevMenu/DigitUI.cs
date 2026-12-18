using UnityEngine;

public class DigitUI : MonoBehaviour
{
    public SpriteRenderer ones;
    public Sprite[] numberSprites = new Sprite[10];

    public void UpdateNumber(int updateAmount)
    {
        //Debug.Log("Update amount is " + updateAmount + " for " + gameObject.name);

        if (updateAmount < 10 && updateAmount >= 0)
        {
            ones.sprite = numberSprites[Mathf.FloorToInt(updateAmount)];   
        }
    }
}
