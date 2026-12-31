using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class StarPower : MonoBehaviour, ILevelResettable
{
    const float RainbowSaturation = 0.75f;
    const float RainbowBrightness = 1f;
    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int ColorProperty = Shader.PropertyToID("_Color");

    [SerializeField, Min(0.01f)] float rainbowCyclesPerSecond = 1.5f;

    sealed class RainbowRenderer
    {
        public Renderer renderer;
        public Material[] originalMaterials;
        public Material[] rainbowMaterials;
    }

    readonly List<RainbowRenderer> rainbowRenderers = new List<RainbowRenderer>();
    float activeUntil;

    public bool IsActive => isActiveAndEnabled && Time.time < activeUntil;

    public void Activate(float duration)
    {
        if (!isActiveAndEnabled || duration <= 0f)
            return;

        // Include inactive renderers so changing form keeps the rainbow effect.
        if (rainbowRenderers.Count == 0)
        {
            foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true))
            {
                Material[] originals = renderer.sharedMaterials;
                Material[] copies = new Material[originals.Length];
                for (int i = 0; i < originals.Length; i++)
                {
                    if (originals[i] != null)
                        copies[i] = new Material(originals[i]);
                }

                rainbowRenderers.Add(new RainbowRenderer
                {
                    renderer = renderer,
                    originalMaterials = originals,
                    rainbowMaterials = copies
                });
                renderer.sharedMaterials = copies;
            }
        }

        // A second star refreshes the duration rather than changing the form.
        activeUntil = Time.time + duration;
        UpdateRainbow();
    }

    void LateUpdate()
    {
        if (rainbowRenderers.Count == 0)
            return;

        if (!IsActive)
            ResetForLevel();
        else
            UpdateRainbow();
    }

    void UpdateRainbow()
    {
        float hue = Mathf.Repeat(Time.time * rainbowCyclesPerSecond, 1f);
        Color color = Color.HSVToRGB(hue, RainbowSaturation, RainbowBrightness);
        foreach (RainbowRenderer entry in rainbowRenderers)
        {
            foreach (Material material in entry.rainbowMaterials)
            {
                if (material == null)
                    continue;

                if (material.HasProperty(BaseColor))
                    material.SetColor(BaseColor, color);
                if (material.HasProperty(ColorProperty))
                    material.SetColor(ColorProperty, color);
            }
        }
    }

    public void ResetForLevel()
    {
        activeUntil = 0f;
        foreach (RainbowRenderer entry in rainbowRenderers)
        {
            if (entry.renderer != null)
                entry.renderer.sharedMaterials = entry.originalMaterials;

            foreach (Material material in entry.rainbowMaterials)
            {
                if (material != null)
                    Destroy(material);
            }
        }

        rainbowRenderers.Clear();
    }

    void OnDisable()
    {
        ResetForLevel();
    }
}
