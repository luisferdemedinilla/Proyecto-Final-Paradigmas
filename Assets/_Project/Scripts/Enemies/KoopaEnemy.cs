using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider), typeof(Animator))]
[RequireComponent(typeof(SphereCollider))]
public sealed class KoopaEnemy : EnemyController
{
    const int BaseAnimationLayer = 0;
    const int ClearanceHitCapacity = 16;
    const int FacingLeft = -1;
    const int FacingRight = 1;
    const float StompBounceSpeed = 6.5f;
    const float MinimumWallNormalX = 0.6f;
    const float ClearanceInset = 0.02f;
    const float DefeatPoseHoldDuration = 0.1f;
    const float DefeatHopHeight = 0.4f;

    [Header("Modelos")]
    [SerializeField] GameObject walkingModel;
    [SerializeField] Transform shellModel;
    [SerializeField] Vector3 shellColliderSize = new Vector3(0.7f, 0.6f, 0.7f);
    [SerializeField] Vector3 shellColliderCenter = new Vector3(0f, 0.3f, 0f);
    [Header("Contacto con el suelo")]
    [SerializeField, Min(0.01f)] float footRadius = 0.15f;
    [Header("Caparazón")]
    [SerializeField, Min(0.1f)] float shellSpeed = 8f;
    [SerializeField, Min(0.1f)] float shellReturnDelay = 5f;
    [SerializeField, Min(0f)] float kickProtectionDuration = 0.15f;
    [SerializeField, Min(0f)] float shellSpinSpeed = 720f;
    [SerializeField, Min(0.01f)] float shellTransitionDuration = 0.2f;
    [SerializeField, Min(0.01f)] float recoveryDuration = 0.4f;
    [SerializeField, HideInInspector] float shellTransitionClipLength;
    [SerializeField, HideInInspector] float recoveryClipLength;
    [Header("Derrota")]
    [SerializeField, Min(0.1f)] float defeatAnimationDuration = 0.7f;
    [SerializeField, HideInInspector] float defeatClipLength;
    [SerializeField, HideInInspector] float shellVisualCenterHeight;

    readonly Collider[] clearanceHits = new Collider[ClearanceHitCapacity];
    readonly Dictionary<MarioPlayerController, PlayerContact> playerContacts = new Dictionary<MarioPlayerController, PlayerContact>();
    Vector3 walkingColliderSize;
    Vector3 walkingColliderCenter;
    SphereCollider footCollider;
    Quaternion shellRestRotation;
    Vector3 shellRestPosition;
    MarioPlayerController lastKicker;
    float kickProtectionUntil;
    float shellTransitionRemaining;

    sealed class PlayerContact
    {
        public int colliderCount;
        public bool hasTurned;
    }

    public bool IsInShell => CurrentState is ShellIdleState || CurrentState is ShellMovingState;
    public bool IsShellMoving => CurrentState is ShellMovingState;
    internal float ShellSpeed => shellSpeed;
    internal float ShellReturnDelay => shellReturnDelay;
    internal float RecoveryDuration => recoveryDuration;
    internal float RecoveryAnimationSpeed => recoveryClipLength / recoveryDuration;

    protected override void Awake()
    {
        BoxCollider collider = GetComponent<BoxCollider>();
        walkingColliderSize = collider.size;
        walkingColliderCenter = collider.center;
        footCollider = GetComponent<SphereCollider>();
        shellRestRotation = shellModel.localRotation;
        shellRestPosition = shellModel.localPosition;
        base.Awake();
    }

    protected override void EnterInitialState()
    {
        ChangeState(new KoopaWalkingState());
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        ClearPlayerContacts();
    }

    protected override void OnPlayerContact(MarioPlayerController player, EnemyContactType contactType)
    {
        if (contactType == EnemyContactType.Stomp)
        {
            if (CurrentState is ShellIdleState)
                KickAwayFrom(player);
            else
                EnterShell();

            player.BounceOffEnemy(StompBounceSpeed);
            return;
        }

        if (CurrentState is ShellIdleState)
        {
            KickAwayFrom(player);
        }
        else if (player != lastKicker || Time.time >= kickProtectionUntil)
        {
            player.TakeHit();
        }
    }

    public void EnterShell()
    {
        if (!IsDefeated && !IsStopped)
            ChangeState(new ShellIdleState());
    }

    public void Kick(int direction)
    {
        if (IsDefeated || IsStopped)
            return;

        Direction = direction < 0 ? FacingLeft : FacingRight;
        ChangeState(new ShellMovingState());
    }

    public override void Defeat()
    {
        if (IsDefeated)
            return;

        footCollider.enabled = false;
        ClearPlayerContacts();
        Animator.SetFloat("DefeatSpeed", defeatClipLength / defeatAnimationDuration);
        ChangeState(new DefeatedState(defeatAnimationDuration + DefeatPoseHoldDuration));
    }

    internal override void UpdateDefeatVisual(float elapsed)
    {
        if (!shellModel.gameObject.activeSelf)
            return;

        float progress = Mathf.Clamp01(elapsed / defeatAnimationDuration);
        Quaternion flip = Quaternion.AngleAxis(Mathf.SmoothStep(0f, 180f, progress), Vector3.right);
        Vector3 center = Vector3.up * shellVisualCenterHeight;
        Vector3 hop = Vector3.up * (DefeatHopHeight * Mathf.Sin(Mathf.PI * progress));
        shellModel.localRotation = flip * shellRestRotation;
        shellModel.localPosition = shellRestPosition + center - flip * center + hop;
    }

    void KickAwayFrom(MarioPlayerController player)
    {
        int direction = player.transform.position.x < Body.position.x ? FacingRight : FacingLeft;
        Kick(direction);
        lastKicker = player;
        kickProtectionUntil = Time.time + kickProtectionDuration;
    }

    internal void ShowWalkingForm()
    {
        ClearPlayerContacts();
        SetCollisionShape(walkingColliderSize, walkingColliderCenter);
        walkingModel.SetActive(true);
        shellModel.gameObject.SetActive(false);
        shellModel.localRotation = shellRestRotation;
        shellModel.localPosition = shellRestPosition;
        shellTransitionRemaining = 0f;
        lastKicker = null;
        kickProtectionUntil = 0f;
    }

    internal void BeginIdleShell()
    {
        bool wasWalking = walkingModel.activeSelf;
        SetCollisionShape(shellColliderSize, shellColliderCenter);
        if (wasWalking)
        {
            shellTransitionRemaining = shellTransitionDuration;
            Animator.SetFloat("ShellTransitionSpeed", shellTransitionClipLength / shellTransitionDuration);
            Animator.Play("EnterShell", BaseAnimationLayer, 0f);
        }
        else
        {
            ShowShellForm();
        }
    }

    internal void AdvanceShellAppearance()
    {
        if (shellTransitionRemaining <= 0f)
            return;

        shellTransitionRemaining -= Time.deltaTime;
        if (shellTransitionRemaining <= 0f)
            ShowShellForm();
    }

    internal void ShowShellForm()
    {
        SetCollisionShape(shellColliderSize, shellColliderCenter);
        walkingModel.SetActive(false);
        shellModel.gameObject.SetActive(true);
        shellTransitionRemaining = 0f;
    }

    internal void SpinShell()
    {
        shellModel.Rotate(Vector3.up, shellSpinSpeed * Direction * Time.deltaTime, Space.Self);
    }

    void SetCollisionShape(Vector3 size, Vector3 center)
    {
        // The rounded foot crosses floor seams; the box keeps the body's sides and top.
        float radius = Mathf.Min(footRadius, size.y * 0.5f);
        Hitbox.size = size - Vector3.up * radius;
        Hitbox.center = center + Vector3.up * radius * 0.5f;
        footCollider.radius = radius;
        footCollider.center = center + Vector3.up * (radius - size.y * 0.5f);
        footCollider.enabled = true;
    }

    internal bool CanLeaveShell()
    {
        Vector3 halfSize = Vector3.Scale(walkingColliderSize, transform.lossyScale) * 0.5f - Vector3.one * ClearanceInset;
        int count = Physics.OverlapBoxNonAlloc(transform.TransformPoint(walkingColliderCenter), halfSize,
            clearanceHits, transform.rotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            if (clearanceHits[i].attachedRigidbody != Body)
                return false;
        }

        return true;
    }

    void OnCollisionEnter(Collision collision)
    {
        MarioPlayerController player = collision.collider.GetComponentInParent<MarioPlayerController>();
        if (player != null && isActiveAndEnabled)
        {
            if (!playerContacts.TryGetValue(player, out PlayerContact contact))
            {
                contact = new PlayerContact();
                playerContacts.Add(player, contact);
            }

            contact.colliderCount++;
            TryTurnAwayFromPlayer(collision, player, contact);
        }

        HandleShellCollision(collision);
    }

    void OnCollisionStay(Collision collision)
    {
        MarioPlayerController player = collision.collider.GetComponentInParent<MarioPlayerController>();
        if (player != null && playerContacts.TryGetValue(player, out PlayerContact contact))
            TryTurnAwayFromPlayer(collision, player, contact);

        HandleShellCollision(collision);
    }

    void OnCollisionExit(Collision collision)
    {
        MarioPlayerController player = collision.collider.GetComponentInParent<MarioPlayerController>();
        if (player == null || !playerContacts.TryGetValue(player, out PlayerContact contact))
            return;

        contact.colliderCount--;
        if (contact.colliderCount <= 0)
            playerContacts.Remove(player);

        if (MovementStrategy is PatrolMovementStrategy patrol)
            patrol.CanTurn = !HasTurnedPlayerContact();
    }

    void TryTurnAwayFromPlayer(Collision collision, MarioPlayerController player, PlayerContact contact)
    {
        if (CurrentState is not KoopaWalkingState || IsStopped || !isActiveAndEnabled || !player.isActiveAndEnabled)
            return;

        if (contact.hasTurned)
        {
            if (MovementStrategy is PatrolMovementStrategy currentPatrol)
                currentPatrol.CanTurn = false;
            return;
        }

        for (int i = 0; i < collision.contactCount; i++)
        {
            float normalX = collision.GetContact(i).normal.x;
            if (Mathf.Abs(normalX) > MinimumWallNormalX)
            {
                Direction = normalX > 0f ? FacingRight : FacingLeft;
                contact.hasTurned = true;
                if (MovementStrategy is PatrolMovementStrategy patrol)
                    patrol.CanTurn = false;
                return;
            }
        }
    }

    bool HasTurnedPlayerContact()
    {
        foreach (PlayerContact contact in playerContacts.Values)
        {
            if (contact.hasTurned)
                return true;
        }

        return false;
    }

    void ClearPlayerContacts()
    {
        playerContacts.Clear();
        if (MovementStrategy is PatrolMovementStrategy patrol)
            patrol.CanTurn = true;
    }

    void HandleShellCollision(Collision collision)
    {
        if (!IsShellMoving || IsStopped)
            return;

        EnemyController other = collision.collider.GetComponentInParent<EnemyController>();
        if (other != null && other != this)
        {
            other.Defeat();
            return;
        }

        if (collision.collider.GetComponentInParent<MarioPlayerController>() != null)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector3 normal = collision.GetContact(i).normal;
            if (Mathf.Abs(normal.x) > MinimumWallNormalX)
            {
                Direction = normal.x > 0f ? FacingRight : FacingLeft;
                return;
            }
        }
    }
}
