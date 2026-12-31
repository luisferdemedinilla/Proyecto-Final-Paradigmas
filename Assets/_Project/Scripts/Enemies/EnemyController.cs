using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider), typeof(Animator))]
public abstract class EnemyController : MonoBehaviour, ILevelResettable
{
    const int ProbeHitCapacity = 16;
    const int FacingLeft = -1;
    const int BaseAnimationLayer = 0;
    const float FloorProbeForwardOffset = 0.1f;
    const float FloorProbeStartHeight = 0.25f;
    const float FloorProbeRadius = 0.06f;
    const float FloorProbeDistance = 0.6f;
    const float MinimumGroundNormalY = 0.6f;
    const float WallProbeExtraDistance = 0.12f;
    const float FacingYawDegrees = 90f;

    // Keep the serialized names so existing Goomba prefabs and scene overrides retain their settings.
    [SerializeField] MarioPlayerController target;
    [SerializeField] Transform visual;
    [SerializeField] float patrolLeft = 10;
    [SerializeField] float patrolRight = 17;
    [SerializeField, Min(0)] float speed = 1.8f;
    [SerializeField, Min(0)] float detectionDistance = 9;

    readonly RaycastHit[] probeHits = new RaycastHit[ProbeHitCapacity];
    Rigidbody body;
    BoxCollider hitbox;
    Animator animator;
    Vector3 initialPosition;
    bool stopped;

    public IEnemyState CurrentState { get; private set; }
    public IMovementStrategy MovementStrategy { get; private set; }
    public bool IsDefeated => CurrentState is DefeatedState;
    public bool IsChasing => CurrentState is ChasingState;
    public bool IsBlocked { get; internal set; }

    internal Rigidbody Body => body;
    internal BoxCollider Hitbox => hitbox;
    internal Animator Animator => animator;
    internal Transform Visual => visual;
    internal MarioPlayerController Target => target;
    internal float PatrolLeft => patrolLeft;
    internal float PatrolRight => patrolRight;
    internal bool IsStopped => stopped;
    internal int Direction { get; set; } = FacingLeft;

    protected virtual void Awake()
    {
        body = GetComponent<Rigidbody>();
        hitbox = GetComponent<BoxCollider>();
        animator = GetComponent<Animator>();
        initialPosition = transform.position;
        if (visual == null)
            visual = transform.Find("Visual");

        animator.applyRootMotion = false;
        EnterInitialState();
    }

    protected abstract void EnterInitialState();

    protected virtual void OnEnable()
    {
        MarioPlayerController.EnemyContact += HandlePlayerContact;
    }

    protected virtual void OnDisable()
    {
        MarioPlayerController.EnemyContact -= HandlePlayerContact;
    }

    void HandlePlayerContact(MarioPlayerController player, EnemyController enemy, EnemyContactType contactType)
    {
        if (enemy != this || !isActiveAndEnabled || IsDefeated || stopped)
            return;

        if (contactType == EnemyContactType.Star)
            Defeat();
        else
            OnPlayerContact(player, contactType);
    }

    protected abstract void OnPlayerContact(MarioPlayerController player, EnemyContactType contactType);

    public void Configure(MarioPlayerController player, float left, float right)
    {
        target = player;
        patrolLeft = left;
        patrolRight = right;
    }

    public void ChangeState(IEnemyState next)
    {
        CurrentState?.Exit(this);
        CurrentState = next;
        CurrentState.Enter(this);
    }

    public void SetMovementStrategy(IMovementStrategy strategy)
    {
        MovementStrategy = strategy;
    }

    public bool DetectsPlayer()
    {
        if (target == null || !target.isActiveAndEnabled)
            return false;

        CapsuleCollider playerCollider = target.GetComponent<CapsuleCollider>();
        if (!playerCollider.enabled)
            return false;

        Vector3 origin = hitbox.bounds.center;
        Vector3 offset = playerCollider.bounds.center - origin;
        float distance = offset.magnitude;
        if (distance > detectionDistance)
            return false;

        return Physics.Raycast(origin, offset.normalized, out RaycastHit hit, distance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
            hit.collider.GetComponentInParent<MarioPlayerController>() == target;
    }

    protected virtual void Update()
    {
        // Defeat still finishes its animation when the level has stopped the enemy.
        if (!stopped || IsDefeated)
            CurrentState.Update(this);
    }

    protected virtual void FixedUpdate()
    {
        if (stopped || IsDefeated)
            return;

        MovementStrategy?.Move(this);
    }

    internal void ApplyMovement()
    {
        ApplyMovement(speed);
    }

    internal void ApplyMovement(float movementSpeed)
    {
        float horizontalSpeed = IsBlocked ? 0f : Direction * movementSpeed;
        body.linearVelocity = new Vector3(horizontalSpeed, body.linearVelocity.y, 0f);
        visual.rotation = Quaternion.Euler(0f, FacingYawDegrees * Direction, 0f);
        animator.speed = IsBlocked ? 0f : 1f;
    }

    internal bool CanMove(int travelDirection)
    {
        Bounds bounds = hitbox.bounds;
        // A finite footprint bridges tiny seams between adjacent floor blocks.
        Vector3 ahead = new Vector3(
            bounds.center.x + travelDirection * (bounds.extents.x + FloorProbeForwardOffset),
            bounds.min.y + FloorProbeStartHeight,
            bounds.center.z);
        int count = Physics.SphereCastNonAlloc(
            ahead, FloorProbeRadius, Vector3.down, probeHits, FloorProbeDistance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        bool supported = false;
        for (int i = 0; i < count; i++)
        {
            if (probeHits[i].collider.attachedRigidbody != body &&
                probeHits[i].collider.GetComponentInParent<MarioPlayerController>() == null &&
                probeHits[i].normal.y > MinimumGroundNormalY)
                supported = true;
        }

        if (!supported)
            return false;

        count = Physics.RaycastNonAlloc(
            bounds.center, Vector3.right * travelDirection, probeHits,
            bounds.extents.x + WallProbeExtraDistance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            if (probeHits[i].collider.attachedRigidbody != body &&
                probeHits[i].collider.GetComponentInParent<MarioPlayerController>() == null)
                return false;
        }

        return true;
    }

    public virtual void Defeat()
    {
        if (!IsDefeated)
            ChangeState(new DefeatedState());
    }

    internal virtual void UpdateDefeatVisual(float elapsed) { }

    public void SetStopped(bool value)
    {
        stopped = value;
        animator.speed = value ? 0f : 1f;
        if (value && !body.isKinematic)
            body.linearVelocity = Vector3.zero;

        body.isKinematic = value || IsDefeated;
    }

    public void ResetForLevel()
    {
        stopped = false;
        IsBlocked = false;
        Direction = FacingLeft;
        visual.gameObject.SetActive(true);
        hitbox.enabled = true;
        body.isKinematic = false;
        body.position = initialPosition;
        body.linearVelocity = Vector3.zero;
        animator.speed = 1f;
        EnterInitialState();
        animator.Play("Walk", BaseAnimationLayer, 0f);
    }
}
