public sealed class NormalState : IPlayerFormState
{
    readonly MarioPlayerController player;

    public bool IsSmall => false;
    public bool CanShoot => false;

    public NormalState(MarioPlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.ApplyLargeForm();
    }

    public void Exit() { }

    public void TakeHit()
    {
        if (!player.CanBecomeSmall)
        {
            player.NotifyDefeat();
            return;
        }

        player.ChangeFormState(player.SmallForm);
        player.ProtectAfterHit();
    }

    public void CollectMushroom() { }

    public void CollectFireFlower()
    {
        player.ChangeFormState(player.FireForm);
    }
}
