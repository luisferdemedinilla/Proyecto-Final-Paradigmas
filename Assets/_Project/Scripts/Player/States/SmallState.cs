public sealed class SmallState : IPlayerFormState
{
    readonly MarioPlayerController player;

    public bool IsSmall => true;
    public bool CanShoot => false;

    public SmallState(MarioPlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.ApplySmallForm();
    }

    public void Exit() { }

    public void TakeHit()
    {
        player.NotifyDefeat();
    }

    public void CollectMushroom()
    {
        player.ChangeFormState(player.NormalForm);
    }

    public void CollectFireFlower()
    {
        player.ChangeFormState(player.FireForm);
    }
}
