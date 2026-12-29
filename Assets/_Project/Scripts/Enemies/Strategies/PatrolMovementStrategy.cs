public sealed class PatrolMovementStrategy : IMovementStrategy
{
    const int FacingLeft = -1;
    const int FacingRight = 1;
    const float PatrolTurnMargin = 0.1f;

    public bool CanTurn { get; set; } = true;

    public void Move(EnemyController enemy)
    {
        if (CanTurn)
        {
            if (enemy.Body.position.x < enemy.PatrolLeft + PatrolTurnMargin)
                enemy.Direction = FacingRight;
            else if (enemy.Body.position.x > enemy.PatrolRight - PatrolTurnMargin)
                enemy.Direction = FacingLeft;
        }

        enemy.IsBlocked = !enemy.CanMove(enemy.Direction);
        if (enemy.IsBlocked && CanTurn)
        {
            enemy.Direction = -enemy.Direction;
            enemy.IsBlocked = !enemy.CanMove(enemy.Direction);
        }

        enemy.ApplyMovement();
    }
}
