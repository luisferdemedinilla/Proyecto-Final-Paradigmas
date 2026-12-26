using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider), typeof(Animator))]
public sealed class GoombaEnemy : EnemyController
{
    const float MinimumStompNormalY = 0.55f;
    const float MinimumStompDownwardSpeed = 0.1f;
    const float StompHeightTolerance = 0.22f;
    const float StompBounceSpeed = 6.5f;

    protected override void EnterInitialState()
    {
        ChangeState(new PatrollingState());
    }

    void OnCollisionEnter(Collision collision)
    {
        if (IsDefeated || IsStopped)
        {
            return;
        }

        MarioPlayerController player = collision.collider.GetComponentInParent<MarioPlayerController>();
        if (player == null || !player.enabled)
        {
            return;
        }

        CapsuleCollider capsule = player.GetComponent<CapsuleCollider>();
        float feet = capsule.bounds.min.y;
        bool top = false;
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (Mathf.Abs(collision.GetContact(i).normal.y) > MinimumStompNormalY)
            {
                top = true;
            }
        }

        if (player.PrePhysicsVerticalSpeed < -MinimumStompDownwardSpeed && top &&
            feet >= Hitbox.bounds.max.y - StompHeightTolerance)
        {
            Defeat();
            player.BounceOffEnemy(StompBounceSpeed);
        }
        else
        {
            player.TakeHit();
        }
    }

}
