using UnityEngine;
using UnityEngine.UI;

public class GameplayHUD : MonoBaseUI
{
  [SerializeField]
  private Slider HealthSlider;

  public void UpdateHealthSlider(int health)
  {
    HealthSlider.value = health;
  }
}
