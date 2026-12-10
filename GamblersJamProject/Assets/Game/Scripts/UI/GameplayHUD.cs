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
  
    [SerializeField] private TextMeshProUGUI fakeFpsText;
    [SerializeField] private TextMeshProUGUI gameTimerText;
    [SerializeField] private TextMeshProUGUI glitchedGameTimerText;
    
    private int _currentFakeFps = 60;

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
      if (timeUntilBoss > 0)
      {
        var time = TimeSpan.FromSeconds(timeUntilBoss);
        gameTimerText.text = time.ToString(@"mm\:ss");
      }
      else
      {
        glitchedGameTimerText.text = $"-00:{(GameplayManager.Instance.GlitchedTime < 10 ? "0" : "")}{GameplayManager.Instance.GlitchedTime.ToString(CultureInfo.InvariantCulture)}";
      }

      bool showGlitchTimer = timeUntilBoss <= 0 && GameplayManager.Instance.GlitchedBossStage;
      gameTimerText.gameObject.SetActive(timeUntilBoss > 0 && !showGlitchTimer);
      glitchedGameTimerText.gameObject.SetActive(showGlitchTimer);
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
    }
  }
}
