using UnityEngine;

public sealed class DefeatedState : IEnemyState
{
    const int BaseAnimationLayer = 0;
    const float DefeatVisibleDuration = 0.5f;
    float hideAt;

    public void Enter(EnemyController enemy)
    {
        enemy.SetMovementStrategy(null);
        enemy.Hitbox.enabled = false;
        if (!enemy.Body.isKinematic)
            enemy.Body.linearVelocity = Vector3.zero;
        enemy.Body.isKinematic = true;
        enemy.Animator.speed = 1f;
        enemy.Animator.Play("Defeated", BaseAnimationLayer, 0f);
        hideAt = Time.time + DefeatVisibleDuration;
    }

    public void Update(EnemyController enemy)
    {
        if (Time.time >= hideAt)
            enemy.Visual.gameObject.SetActive(false);
    }

    public void Exit(EnemyController enemy) { }
}
