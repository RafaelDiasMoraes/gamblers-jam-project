using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Game.Scripts.UI
{
    public class GameplayMessageUI : MonoBaseUI
    {
        private static readonly int GlitchSpeed = Shader.PropertyToID("_GlitchSpeed");
        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private Material glitchedMaterial;

        private Material _originalMaterial, _glitchMaterial;
        private Vector2 _originalPosition;
        private void Awake()
        {
            _originalMaterial = text.fontMaterial;
            _glitchMaterial = new Material(glitchedMaterial);
            _glitchMaterial.SetFloat(GlitchSpeed, 3f);
            _originalPosition = text.rectTransform.anchoredPosition;
        }


        public IEnumerator ShowMessage(string message, float normalSeconds, float glitchedSeconds, Vector2? offset = null, float fontSize = 60, Color? color = null)
        {
            text.text = message;
            text.color = color ?? Color.white;
            text.fontSize = fontSize;
            text.rectTransform.anchoredPosition = offset != null ? _originalPosition + offset.Value : _originalPosition;
            yield return Open();
            if (normalSeconds > 0)
            {
                text.fontMaterial = _originalMaterial;
                yield return new WaitForSeconds(normalSeconds);
            }

            if (glitchedSeconds > 0)
            {
                text.fontMaterial = _glitchMaterial;
                yield return new WaitForSeconds(glitchedSeconds);
            }
            
            yield return Close();
        }
    }
}