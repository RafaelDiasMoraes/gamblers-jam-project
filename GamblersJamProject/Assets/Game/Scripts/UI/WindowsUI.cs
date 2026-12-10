using System;
using System.Collections;
using Game.Scripts.Core;
using Game.Scripts.GamePlay.CharacterControllers;
using Game.Scripts.GamePlay.TaskManager;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = System.Random;

public class WindowsUI : MonoBaseUI
{
    [FormerlySerializedAs("gameplayUI")] [SerializeField] GameWindowUI gameWindowUI;
    [SerializeField] GameTaskManagerUI gameTaskManagerUI;
    
    [SerializeField] private RectTransform soundContainer;
    [SerializeField] private Button soundButton;
    [SerializeField] private Slider soundSlider;
    [SerializeField] private Toggle soundToggle;

    public override IEnumerator Open()
    {
        yield return base.Open();
        
        yield return gameWindowUI.Open();
        yield return gameTaskManagerUI.Open();

        soundSlider.value = SoundManager.Instance.Volume;
        soundToggle.isOn = SoundManager.Instance.Mute;
        
        soundButton.onClick.AddListener(OnSoundButton);
        soundSlider.onValueChanged.AddListener(OnSliderChanged);
        soundToggle.onValueChanged.AddListener(OnSoundToggle);
    }

    public override IEnumerator Close()
    {
        soundButton.onClick.RemoveListener(OnSoundButton);
        soundSlider.onValueChanged.RemoveListener(OnSliderChanged);
        soundToggle.onValueChanged.RemoveListener(OnSoundToggle);
        return base.Close();
    }

    private void OnSoundButton()
    {
        soundContainer.gameObject.SetActive(!soundContainer.gameObject.activeInHierarchy);
    }

    private void OnSliderChanged(float value)
    {
        SoundManager.Instance.Volume = value;
    }

    private void OnSoundToggle(bool mute)
    {
        SoundManager.Instance.Mute = mute;
    }

    private void Update()
    {
        if (CustomPlayerInputManager.Instance.PlayerInputActions.Player.Attack.WasPressedThisFrame())
        {
            var position = Camera.main?.ScreenToViewportPoint(Mouse.current.position.ReadValue());
            if (position.HasValue 
                && !RectTransformUtility.RectangleContainsScreenPoint(soundContainer, Mouse.current.position.ReadValue(), Camera.main)
                && !RectTransformUtility.RectangleContainsScreenPoint((RectTransform)soundButton.transform, Mouse.current.position.ReadValue(), Camera.main))
            {
                soundContainer.gameObject.SetActive(false);
            }
        }
    }
}
