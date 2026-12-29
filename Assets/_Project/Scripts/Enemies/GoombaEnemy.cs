using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider), typeof(Animator))]
public sealed class GoombaEnemy : EnemyController
{
    const float StompBounceSpeed = 6.5f;

    protected override void EnterInitialState()
    {
        ChangeState(new PatrollingState());
    }

    protected override void OnPlayerContact(MarioPlayerController player, EnemyContactType contactType)
    {
        if (contactType == EnemyContactType.Stomp)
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
