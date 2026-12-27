using System;
using UnityEngine;

public class PlayerLogic : MonoBehaviour
{
    private CustomAnimator playerAnimator;
    private PlayerTimerLogic playerTimerLogic;
    public MouseTracker mouseTracker;

    private HurtBox playerHurtBox;

    [Header("Player Idle Info")]
    public Sprite[] idleSprites;
    public float[] idleFrames;

    [Header("Player Death Info")]
    public Sprite[] deathSprites;
    public float[] deathFrames;

    [Header("Player Tile Info")]
    private TileGrid tileGrid;
    private GameObject currentTile = null;
    private GameObject previousTile = null;

    public event Action<int> MouseLeftOrRightChanged;
    public event Action PlayerChangedPosition;
    private int currentMouseLeftOrRight = 1;

    private QueueListData queueListData;

    //start method for debugging, ideally the idle animation is started and stopped manually upon other animations ending

    void FindDependencies()
    {
        if(
        playerHurtBox != null
        && playerAnimator != null
        && playerTimerLogic != null
        && tileGrid != null
        && queueListData != null) return;

        playerHurtBox = gameObject.GetComponent<HurtBox>();
        playerAnimator = gameObject.GetComponent<CustomAnimator>();
        playerTimerLogic = FindObjectOfType<PlayerTimerLogic>();
        tileGrid = FindObjectOfType<TileGrid>();
        queueListData = FindObjectOfType<QueueListData>();
        
        if (playerHurtBox != null)
        {
            playerHurtBox.OnHit += playerTimerLogic.RemovePlayerTimeOnHit;
            playerHurtBox.OnHit += ClearQueueOnHit;
        }
    }

    #region Player HurtBox Methods

    public void EnablePlayerHurtbox()
    {
        if (playerHurtBox == null || playerHurtBox.isActive == true) FindDependencies();
        playerHurtBox.isActive = true;
    }

    public void DisablePlayerHurtbox()
    {
        if (playerHurtBox == null || playerHurtBox.isActive == false) FindDependencies();
        playerHurtBox.isActive = false;
    }

    #endregion

    public void StartIdleAnimation(ProgramType animType)
    {
        if(playerAnimator == null) FindDependencies();

        playerAnimator.PlayAnimation(idleSprites, idleFrames, animType, true);
    }

    public void StartDeathAnimation()
    {
        if(playerAnimator == null) FindDependencies();

        playerAnimator.PlayAnimation(deathSprites, deathFrames, ProgramType.Other, false);
    }

    public void ClearQueueOnHit(HitInfo hitInfo)
    {
        queueListData.ClearQueue(null, 1);
    }

    //returns -1 for mouse left of the player and 1 for mouse right of the player
    private void MouseLeftOrRightOfPlayer()
    {
        if (mouseTracker.GetWorldMousePosition().x <= gameObject.transform.position.x &&
        currentMouseLeftOrRight == 1)
        {
            transform.localScale *= new Vector2(-1, 1f);
            MouseLeftOrRightChanged?.Invoke(-1);
            currentMouseLeftOrRight = -1;
        }
        else if (mouseTracker.GetWorldMousePosition().x > gameObject.transform.position.x &&
        currentMouseLeftOrRight == -1)
        {
            transform.localScale *= new Vector2(-1, 1f);
            MouseLeftOrRightChanged?.Invoke(1);
            currentMouseLeftOrRight = 1;
        }
    }

    public void RecordPlayerTilePosition()
    {
        if(tileGrid == null) FindDependencies();

        GameObject nearestTile = tileGrid.GetNearestTileToGameObject(gameObject);

        if(previousTile == null)
        {
            previousTile = nearestTile;
            currentTile = previousTile;
            return;
        }
        
        if(nearestTile != currentTile)
        {
            previousTile = currentTile;
            currentTile = nearestTile;
            PlayerChangedPosition?.Invoke();
        }
    }

    public void ChangeTransform(int direction)
    {
        if(direction == 1)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), 1f, 1f);
        }
        else if (direction == -1)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), 1f, 1f);
        }
    }

    private void OnDestroy()
    {
        playerHurtBox.OnHit -= playerTimerLogic.RemovePlayerTimeOnHit;
        playerHurtBox.OnHit -= ClearQueueOnHit;
    }
}
