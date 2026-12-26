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
        if (player.StandingHeight != player.LargeHeight || player.Capsule.radius != player.LargeRadius)
            player.SetStandingSize(player.LargeHeight, player.LargeRadius);
    }

    public void Exit() { }

    public void Update() { }

    public void LateUpdate() { }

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
