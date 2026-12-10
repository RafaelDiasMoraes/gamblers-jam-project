using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.GamePlay.Drop.UI
{
    public class DropItemGlitchEffect:MonoBehaviour
    {
        private static readonly int GlitchDriftAmount = Shader.PropertyToID("_GlitchDriftAmount");
        private static readonly int CustomSeed = Shader.PropertyToID("_CustomSeed");
        [SerializeField] private Image[] imageElements;
        [SerializeField] private TextMeshProUGUI[] textElements;
        [SerializeField] private Material glitchMaterial, textMeshProMaterial;
        [SerializeField] private float glitchDriftImageAmount,  glitchDriftTextAmount;
        private readonly Dictionary<Image, Material> _originalImageMaterials = new ();
        private readonly Dictionary<TextMeshProUGUI, Material> _originalTextMaterials = new ();
        

        public void ApplyGlitchEffect()
        {
            foreach (Image image in imageElements)
            {
                _originalImageMaterials.TryAdd(image, image.material);
                image.material =  new (glitchMaterial);
                image.material.SetFloat(GlitchDriftAmount,  glitchDriftImageAmount);
                image.material.SetFloat(CustomSeed, UnityEngine.Random.Range(0, 1000f));
            }

            foreach (TextMeshProUGUI textElement in textElements)
            {
                _originalTextMaterials.TryAdd(textElement, textElement.fontMaterial);
                Material material =  new (textMeshProMaterial);
                material.SetFloat(CustomSeed, UnityEngine.Random.Range(0, 1000f));
                material.SetFloat(GlitchDriftAmount,  glitchDriftImageAmount);
                textElement.fontSharedMaterial = material;

            }
        }

        private void OnDestroy()
        {
            RemoveGlitchEffect();
        }

        public void RemoveGlitchEffect()
        {
            foreach (KeyValuePair<Image, Material> originalMaterial in _originalImageMaterials)
            {
                Material oldMaterial = originalMaterial.Key.material;
                originalMaterial.Key.material = originalMaterial.Value;
                DestroyImmediate(oldMaterial);
            }

            foreach (KeyValuePair<TextMeshProUGUI, Material> originalText in _originalTextMaterials)
            {
                Material oldMaterial =  originalText.Key.fontSharedMaterial;
                originalText.Key.fontSharedMaterial = originalText.Value;
                DestroyImmediate(oldMaterial);
            }
            _originalImageMaterials.Clear();
            _originalTextMaterials.Clear();
        }

        [ContextMenu("UpdateGlitchAmount")]
        public void UpdateGlitchAmount()
        {
            foreach (Image image in _originalImageMaterials.Keys)
            {
                image.material.SetFloat(GlitchDriftAmount,  glitchDriftImageAmount);
            }
            foreach (TextMeshProUGUI originalText in _originalTextMaterials.Keys)
            {
                originalText.fontSharedMaterial.SetFloat(GlitchDriftAmount,  glitchDriftImageAmount);
            }
        }
    }
}