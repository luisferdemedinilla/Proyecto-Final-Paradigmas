public sealed class FireState : IPlayerFormState
{
    readonly MarioPlayerController player;

    public bool IsSmall => false;
    public bool CanShoot => true;

    public FireState(MarioPlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.ApplyLargeForm();
        player.SetFireAppearance(true);
    }

    public void Exit()
    {
        player.SetFireAppearance(false);
    }

    public void TakeHit()
    {
        player.ChangeFormState(player.NormalForm);
        player.ProtectAfterHit();
    }

    public void CollectMushroom() { }

    public void CollectFireFlower() { }
}
