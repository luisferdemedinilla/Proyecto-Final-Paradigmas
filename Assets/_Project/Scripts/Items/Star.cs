using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SphereCollider))]
public sealed class Star : MonoBehaviour, ILevelResettable, ICollectibleItem
{
    [SerializeField] Transform visual;
    [SerializeField, Min(0.01f)] float invincibilityDuration = 10f;
    [SerializeField] float rotationSpeed = 90f;

    SphereCollider hitbox;
    Quaternion initialRotation;
    public bool Collected { get; private set; }
    public event Action<MarioPlayerController> CollectedBy;

    void Awake()
    {
        hitbox = GetComponent<SphereCollider>();
        hitbox.isTrigger = true;
        if (visual == null)
            visual = transform.Find("Visual");
        if (visual != null)
            initialRotation = visual.localRotation;
    }

    void Update()
    {
        if (!Collected && visual != null)
            visual.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
    }

    void OnTriggerEnter(Collider other)
    {
        Collect(other.GetComponentInParent<MarioPlayerController>());
    }

    public void Collect(MarioPlayerController player)
    {
        if (Collected || player == null || !player.isActiveAndEnabled)
            return;

        player.ActivateStar(invincibilityDuration);
        Collected = true;
        hitbox.enabled = false;
        if (visual != null)
            visual.gameObject.SetActive(false);
        CollectedBy?.Invoke(player);
    }

    public void ResetForLevel()
    {
        Collected = false;
        hitbox.enabled = true;
        if (visual != null)
        {
            visual.localRotation = initialRotation;
            visual.gameObject.SetActive(true);
        }
    }
}
