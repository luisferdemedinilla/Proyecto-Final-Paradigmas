public sealed class KoopaWalkingState : IEnemyState
{
    const int BaseAnimationLayer = 0;
    readonly bool recovering;
    float recoveryRemaining;

    public KoopaWalkingState(bool recovering = false)
    {
        this.recovering = recovering;
    }

    public void Enter(EnemyController enemy)
    {
        KoopaEnemy koopa = (KoopaEnemy)enemy;
        koopa.ShowWalkingForm();
        enemy.Animator.speed = 1f;
        enemy.IsBlocked = false;
        if (recovering)
        {
            recoveryRemaining = koopa.RecoveryDuration;
            enemy.SetMovementStrategy(null);
            enemy.Animator.SetFloat("RecoverySpeed", koopa.RecoveryAnimationSpeed);
            enemy.Animator.Play("Recover", BaseAnimationLayer, 0f);
        }
        else
        {
            enemy.SetMovementStrategy(new PatrolMovementStrategy());
            enemy.Animator.Play("Walk", BaseAnimationLayer, 0f);
        }
    }

    public void Update(EnemyController enemy)
    {
        if (recoveryRemaining <= 0f)
            return;

        recoveryRemaining -= UnityEngine.Time.deltaTime;
        if (recoveryRemaining <= 0f)
            enemy.SetMovementStrategy(new PatrolMovementStrategy());
    }

    public void Exit(EnemyController enemy) { }
}
