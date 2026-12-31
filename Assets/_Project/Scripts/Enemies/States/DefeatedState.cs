using UnityEngine;

public sealed class DefeatedState : IEnemyState
{
    const int BaseAnimationLayer = 0;
    const float DefeatVisibleDuration = 0.5f;
    readonly float visibleDuration;
    float hideAt;
    float beganAt;

    public DefeatedState(float visibleDuration = DefeatVisibleDuration)
    {
        this.visibleDuration = visibleDuration;
    }

    public void Enter(EnemyController enemy)
    {
        enemy.SetMovementStrategy(null);
        enemy.Hitbox.enabled = false;
        if (!enemy.Body.isKinematic)
            enemy.Body.linearVelocity = Vector3.zero;
        enemy.Body.isKinematic = true;
        enemy.Animator.speed = 1f;
        enemy.Animator.Play("Defeated", BaseAnimationLayer, 0f);
        beganAt = Time.time;
        hideAt = beganAt + visibleDuration;
    }

    public void Update(EnemyController enemy)
    {
        enemy.UpdateDefeatVisual(Time.time - beganAt);
        if (Time.time >= hideAt)
            enemy.Visual.gameObject.SetActive(false);
    }

    public void Exit(EnemyController enemy) { }
}
