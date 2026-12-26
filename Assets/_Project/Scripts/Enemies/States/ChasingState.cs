public sealed class ChasingState : IEnemyState
{
    public void Enter(EnemyController enemy)
    {
        enemy.SetMovementStrategy(new ChaseMovementStrategy());
        enemy.Animator.SetBool("Chasing", true);
    }

    public void Update(EnemyController enemy)
    {
        if (!enemy.DetectsPlayer())
            enemy.ChangeState(new PatrollingState());
    }

    public void Exit(EnemyController enemy) { }
}
