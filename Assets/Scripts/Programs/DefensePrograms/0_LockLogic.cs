public class LockLogic : Program
{
    private const int hitBoxDeactivationFrame = 5;
    private const int hitBoxActivationFrame = 10;

    void Awake()
    {
        FindDependencies();

        if (playerAnimator != null && programUI != null)
        {
            playerAnimator.OnFrameChanged += DisableHitbox;
            playerAnimator.OnFrameChanged += EnableHitbox;
        }
    }

    public override void FireProgram(QueueParameter queueParameter)
    {
        Lock(queueParameter);
    }

    void Lock(QueueParameter queueParameter)
    {
        playerAnimator.PlayAnimation(animSprites, animFrames, ProgramType.Defense);
    }

    void DisableHitbox(int frame, ProgramType type)
    {
        if (frame == hitBoxDeactivationFrame && type == programType) player.DisablePlayerHurtbox();
    }

    void EnableHitbox(int frame, ProgramType type)
    {
        if (frame == hitBoxActivationFrame && type == programType) player.EnablePlayerHurtbox();
    }

    void OnDestroy()
    {
        if (playerAnimator != null && programUI != null)
        {
            playerAnimator.OnFrameChanged -= DisableHitbox;
            playerAnimator.OnFrameChanged -= EnableHitbox;
        }
    }
}
