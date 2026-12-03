public interface IPlayerFormState
{
    bool IsSmall { get; }
    bool CanShoot { get; }

    void Enter();
    void Exit();
    void TakeHit();
    void CollectMushroom();
    void CollectFireFlower();
}
