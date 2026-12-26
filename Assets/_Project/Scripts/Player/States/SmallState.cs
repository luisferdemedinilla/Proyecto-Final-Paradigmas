using UnityEngine;

public sealed class SmallState : IPlayerFormState
{
    const int BaseAnimationLayer = 0;
    readonly MarioPlayerController player;

    public bool IsSmall => true;
    public bool CanShoot => false;

    public SmallState(MarioPlayerController player)
    {
        this.player = player;
    }

    public void Enter()
    {
        player.CancelPound();
        player.ResetAirSpin();
        SetSmallAppearance(true);
        player.Animator.Play("ShrinkHit", BaseAnimationLayer, 0f);
        player.SetStandingSize(player.smallHeight, player.smallRadius);
    }

    public void Exit()
    {
        SetSmallAppearance(false);
    }

    void SetSmallAppearance(bool small)
    {
        if (player.scaledModel != null)
        {
            float scale = small ? player.smallScaleFactor : 1f;
            player.scaledModel.localScale = player.largeModelScale * scale;
            return;
        }

        // The large rig keeps evaluating the animation used by the small model.
        foreach (Renderer renderer in player.largeRenderers)
            renderer.forceRenderingOff = small;

        player.smallModel.gameObject.SetActive(small);
    }

    public void Update() { }

    public void LateUpdate()
    {
        if (player.scaledModel != null)
            return;

        float pelvisHeightChange = (player.largePelvis.localPosition.y - player.largePelvisRestY)
            * player.smallPelvisUnitsPerLargeUnit;
        player.smallPelvis.localPosition = player.smallPelvisRestPosition + Vector3.up * pelvisHeightChange;

        foreach (MarioPlayerController.BoneBinding bone in player.bones)
            bone.destination.rotation = bone.source.rotation * bone.rotationOffset;
    }

    public void TakeHit()
    {
        player.NotifyDefeat();
    }

    public void CollectMushroom()
    {
        player.ChangeFormState(player.NormalForm);
    }

    public void CollectFireFlower()
    {
        player.ChangeFormState(player.FireForm);
    }
}
