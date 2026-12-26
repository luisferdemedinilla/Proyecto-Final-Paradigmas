public interface IPlayerFormState
{
    bool IsSmall { get; }
    bool CanShoot { get; }

    void Enter();
    void Exit();
    void Update();
    void LateUpdate();
    void TakeHit();
    void CollectMushroom();
    void CollectFireFlower();
}
