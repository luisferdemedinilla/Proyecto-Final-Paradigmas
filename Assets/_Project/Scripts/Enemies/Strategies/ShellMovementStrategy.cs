public sealed class ShellMovementStrategy : IMovementStrategy
{
    public void Move(EnemyController enemy)
    {
        KoopaEnemy koopa = (KoopaEnemy)enemy;
        enemy.IsBlocked = false;
        enemy.ApplyMovement(koopa.ShellSpeed);
    }
}
