public sealed class PatrolMovementStrategy : IMovementStrategy
{
    const int FacingLeft = -1;
    const int FacingRight = 1;
    const float PatrolTurnMargin = 0.1f;

    public void Move(EnemyController enemy)
    {
        if (enemy.Body.position.x < enemy.PatrolLeft + PatrolTurnMargin)
            enemy.Direction = FacingRight;
        else if (enemy.Body.position.x > enemy.PatrolRight - PatrolTurnMargin)
            enemy.Direction = FacingLeft;

        enemy.IsBlocked = !enemy.CanMove(enemy.Direction);
        if (enemy.IsBlocked)
        {
            enemy.Direction = -enemy.Direction;
            enemy.IsBlocked = !enemy.CanMove(enemy.Direction);
        }

        enemy.ApplyMovement();
    }
}
