public sealed class ShellMovingState : IEnemyState
{
    public void Enter(EnemyController enemy)
    {
        KoopaEnemy koopa = (KoopaEnemy)enemy;
        koopa.ShowShellForm();
        enemy.IsBlocked = false;
        enemy.SetMovementStrategy(new ShellMovementStrategy());
    }

    public void Update(EnemyController enemy)
    {
        ((KoopaEnemy)enemy).SpinShell();
    }

    public void Exit(EnemyController enemy) { }
}
