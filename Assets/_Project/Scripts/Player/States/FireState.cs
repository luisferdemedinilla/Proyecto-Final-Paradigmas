using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class FireState : IPlayerFormState
{
    const float ThrowAnimationFadeStart = 0.72f;
    const float ThrowAnimationFadeEnd = 1f;
    const float FullThrowLayerWeight = 1f;
    static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
    static readonly int FireThrow = Animator.StringToHash("Fire Throw.FireThrow");
    readonly MarioPlayerController player;
    readonly MaterialPropertyBlock fireAppearance;
    readonly int throwLayer;

    public bool IsSmall => false;
    public bool CanShoot => true;

    public FireState(MarioPlayerController player)
    {
        this.player = player;
        throwLayer = player.Animator.GetLayerIndex("Fire Throw");
        fireAppearance = new MaterialPropertyBlock();
        if (player.fireTexture != null)
            fireAppearance.SetTexture(BaseMap, player.fireTexture);
    }

    public void Enter()
    {
        player.NormalForm.Enter();
        SetFireAppearance(true);
    }

    public void Exit()
    {
        SetFireAppearance(false);
    }

    void SetFireAppearance(bool fire)
    {
        if (!fire && throwLayer >= 0 && player.Animator.runtimeAnimatorController != null)
            player.Animator.SetLayerWeight(throwLayer, 0f);

        foreach (Renderer renderer in player.fireRenderers)
            renderer.SetPropertyBlock(fire ? fireAppearance : null);
    }

    public void Update()
    {
        if (throwLayer >= 0 && player.Animator.GetLayerWeight(throwLayer) > 0f)
        {
            float progress = player.Animator.GetCurrentAnimatorStateInfo(throwLayer).normalizedTime;
            float fadeProgress = Mathf.InverseLerp(ThrowAnimationFadeStart, ThrowAnimationFadeEnd, progress);
            player.Animator.SetLayerWeight(throwLayer, FullThrowLayerWeight - fadeProgress);
        }

        Keyboard keyboard = Keyboard.current;
        if (Time.time < player.nextShotTime || keyboard == null || player.fireKey == Key.None ||
            !keyboard[player.fireKey].wasPressedThisFrame)
            return;

        LaunchFireball();
    }

    void LaunchFireball()
    {
        Fireball ball = Object.Instantiate(player.fireballPrefab, player.Capsule.bounds.center, Quaternion.identity);
        SceneManager.MoveGameObjectToScene(ball.gameObject, player.gameObject.scene);
        ball.Launch(player.Facing, player.Capsule);
        player.fireballs.RemoveAll(fireball => fireball == null);
        player.fireballs.Add(ball);
        player.nextShotTime = Time.time + player.fireCooldown;

        if (throwLayer >= 0)
        {
            player.Animator.SetLayerWeight(throwLayer, FullThrowLayerWeight);
            player.Animator.Play(FireThrow, throwLayer, 0f);
        }
    }

    public void LateUpdate() { }

    public void TakeHit()
    {
        player.ChangeFormState(player.NormalForm);
        player.ProtectAfterHit();
    }

    public void CollectMushroom() { }

    public void CollectFireFlower() { }
}
