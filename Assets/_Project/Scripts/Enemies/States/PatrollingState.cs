public sealed class PatrollingState : IEnemyState
{
    public void Enter(EnemyController enemy)
    {
        enemy.SetMovementStrategy(new PatrolMovementStrategy());
        enemy.Animator.SetBool("Chasing", false);
    }

    public void Update(EnemyController enemy)
    {
        if (enemy.DetectsPlayer())
            enemy.ChangeState(new ChasingState());
    }

    public void Exit(EnemyController enemy) { }
}
