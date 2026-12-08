using UnityEngine;
using UnityEngine.UI;

public class GameplayHUD : MonoBaseUI
{
  [SerializeField]
  private Slider HealthSlider;

  public void UpdateHealthSlider(float current, float maxHealth)
  {
    HealthSlider.maxValue = maxHealth;
    HealthSlider.value = current;
  }
}
