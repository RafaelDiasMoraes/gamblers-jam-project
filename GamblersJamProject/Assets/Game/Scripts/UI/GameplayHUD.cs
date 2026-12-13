using System;
using System.Collections.Generic;
using System.Globalization;
using Game.Scripts.GamePlay.TaskManager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Game.Scripts.UI
{
  public class GameplayHUD : MonoBaseUI
  {
    [SerializeField]
    private Slider HealthSlider;
    [SerializeField]
    private TextMeshProUGUI healthText;

    [SerializeField] private GameObject bossHealthRoot;
    [SerializeField] private Slider bossHealthSlider;
    [SerializeField] private TextMeshProUGUI bossHealthText;
    [SerializeField] private Slider bossHealthSliderGlitched;
    [SerializeField] private TextMeshProUGUI bossHealthTextGlitched;
  
    [SerializeField] private TextMeshProUGUI fakeFpsText;
    [SerializeField] private TextMeshProUGUI gameTimerText;
    [SerializeField] private TextMeshProUGUI glitchedGameTimerText;
    [SerializeField] private TextMeshProUGUI gameScoreText;
    [SerializeField] private Material glitchedTextMaterialSource;
    
    private int _currentFakeFps = 60;
    private Material _originalTextMaterial, _glitchedTextMaterial;
    private bool _isGlitched;

    private static readonly Dictionary<int, int> FakeFpsValues = new()
    {
      { 0, 5 },
      { 1, 13 },
      { 2, 19 },
      { 3, 24 },
      { 4, 36 },
      { 5, 60 },
      { 6, 88 },
      { 7, 124 },
      { 8, 169 },
      { 9, 322 },
      { 10, 654 },
      { 11, 1111 },
    };

    private void Awake()
    {
      _originalTextMaterial = gameScoreText.fontMaterial;
      _glitchedTextMaterial = new Material(glitchedTextMaterialSource);
    }

    private void Update()
    {
      int cpuValue = GameTaskManager.Instance.CurrentCPUClockValue;
      int targetFps = GetFakeFps(cpuValue);
      int difference = Mathf.Abs(targetFps - _currentFakeFps);
      if (difference > 0)
      {
        if (_currentFakeFps < targetFps)
        {
          _currentFakeFps += 1 + difference / 10;
        }
        else
        {
          _currentFakeFps -= 1 + difference / 10;
        }
        fakeFpsText.text = _currentFakeFps.ToString();
      }

      float timeUntilBoss = GameplayManager.Instance.TimeUntilBossStage;
      bool showGlitchTimer = timeUntilBoss <= 0 && GameplayManager.Instance.GlitchedBossStage;
      if (timeUntilBoss > 0)
      {
        var time = TimeSpan.FromSeconds(timeUntilBoss);
        gameTimerText.text = time.ToString(@"mm\:ss");
      }
      else if(showGlitchTimer)
      {
        glitchedGameTimerText.text = $"-00:{(GameplayManager.Instance.GlitchedTime < 10 ? "0" : "")}{GameplayManager.Instance.GlitchedTime.ToString(CultureInfo.InvariantCulture)}";
      }
      gameTimerText.gameObject.SetActive(timeUntilBoss > 0 && !showGlitchTimer);
      glitchedGameTimerText.gameObject.SetActive(showGlitchTimer);

      float score = GameplayManager.Instance.Score;
      float glitchScore = GameplayManager.Instance.GlitchScore;
      if (_isGlitched && glitchScore < GameplayManager.Instance.GlitchedBossScoreThreshold)
      {
        gameScoreText.fontMaterial = _originalTextMaterial;
        _isGlitched = false;
      }else if (!_isGlitched && glitchScore > GameplayManager.Instance.GlitchedBossScoreThreshold)
      {
        gameScoreText.fontMaterial = _glitchedTextMaterial;
        _isGlitched = true;
      }
      gameScoreText.text = $"Score: {score:0}";
    }

    private int GetFakeFps(int cpuValue)
    {
      int fakeFpsBaseValue = FakeFpsValues[cpuValue];
      int variance = Random.Range(-fakeFpsBaseValue, cpuValue);
      return fakeFpsBaseValue - Mathf.Max(0, variance);
    }

    public void UpdateHealthSlider(float current, float maxHealth)
    {
      HealthSlider.maxValue = maxHealth;
      HealthSlider.value = current;
      healthText.text = $"{current:0}/{maxHealth:0}";
    }

    public void ToggleBossHud(bool bossHudEnabled)
    {
      bossHealthRoot.SetActive(bossHudEnabled);
    }
    
    public void UpdateBossHealthSlider(float current, float maxHealth, bool useGlitch)
    {
      if (enabled)
      {
        current = Mathf.Max(0, current);
        if (useGlitch)
        {
          bossHealthSliderGlitched.maxValue = maxHealth;
          bossHealthSliderGlitched.value = current;
          bossHealthTextGlitched.text = $"{current:0000000}.{int.MaxValue / Random.Range(1, 10)}";
        }
        else
        {
          bossHealthSlider.maxValue = maxHealth;
          bossHealthSlider.value = current;
          bossHealthText.text = current.ToString("0");
        }
        bossHealthSlider.gameObject.SetActive(!useGlitch);
        bossHealthSliderGlitched.gameObject.SetActive(useGlitch);
      }
    }
  }
}
