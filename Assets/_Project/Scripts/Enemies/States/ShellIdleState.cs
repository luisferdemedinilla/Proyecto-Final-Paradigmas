using UnityEngine;

public sealed class ShellIdleState : IEnemyState
{
    float remainingTime;

    public void Enter(EnemyController enemy)
    {
        KoopaEnemy koopa = (KoopaEnemy)enemy;
        enemy.SetMovementStrategy(null);
        enemy.IsBlocked = false;
        enemy.Body.linearVelocity = new Vector3(0f, enemy.Body.linearVelocity.y, 0f);
        enemy.Animator.speed = 1f;
        koopa.BeginIdleShell();
        remainingTime = koopa.ShellReturnDelay;
    }

    public void Update(EnemyController enemy)
    {
        KoopaEnemy koopa = (KoopaEnemy)enemy;
        koopa.AdvanceShellAppearance();
        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f && koopa.CanLeaveShell())
            enemy.ChangeState(new KoopaWalkingState(true));
    }

    public void Exit(EnemyController enemy) { }
}
