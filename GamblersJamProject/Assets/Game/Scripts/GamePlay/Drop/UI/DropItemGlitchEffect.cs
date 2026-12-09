using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.GamePlay.Drop.UI
{
    public class DropItemGlitchEffect:MonoBehaviour
    {
        private static readonly int GlitchDriftAmount = Shader.PropertyToID("_GlitchDriftAmount");
        [SerializeField] private Image[] imageElements;
        [SerializeField] private TextMeshProUGUI[] textElements;
        [SerializeField] private Material glitchMaterial, textMeshProMaterial;
        [SerializeField] private float glitchDriftImageAmount,  glitchDriftTextAmount;
        private Material _glitchImageMaterial;
        private Material _glitchTextMaterial;
        private void Awake()
        {
            _glitchImageMaterial = new (glitchMaterial);
            _glitchTextMaterial = new (textMeshProMaterial);
            foreach (var image in imageElements)
            {
                image.material = _glitchImageMaterial;
            }

            foreach (var dropItem in textElements)
            {
                dropItem.fontSharedMaterial = _glitchTextMaterial;
            }

            UpdateGlitchAmount();
        }

        [ContextMenu("UpdateGlitchAmount")]
        public void UpdateGlitchAmount()
        {
            _glitchImageMaterial.SetFloat(GlitchDriftAmount,  glitchDriftImageAmount);
            _glitchTextMaterial.SetFloat(GlitchDriftAmount,   glitchDriftTextAmount);
        }
    }
}