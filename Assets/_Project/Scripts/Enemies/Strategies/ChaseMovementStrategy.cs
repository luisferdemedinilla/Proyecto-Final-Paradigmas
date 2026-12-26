public sealed class ChaseMovementStrategy : IMovementStrategy
{
    const int FacingLeft = -1;
    const int FacingRight = 1;

    public void Move(EnemyController enemy)
    {
        // The target may be removed between Update and the next physics step.
        if (enemy.Target == null)
            return;

        enemy.Direction = enemy.Target.transform.position.x < enemy.Body.position.x ? FacingLeft : FacingRight;
        enemy.IsBlocked = !enemy.CanMove(enemy.Direction);
        enemy.ApplyMovement();
    }
}
