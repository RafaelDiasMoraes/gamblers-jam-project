
using Game.Scripts.GamePlay.Drop.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.GamePlay
{
    public class AchievementElement : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image iconImage;
        [SerializeField] private Image uncompletedOverlay;
        [SerializeField] private DropItemGlitchEffect glitchEffect;

        public void SetData(bool completed, string achievementName, Sprite sprite, bool isGlitch)
        {
            nameText.text = achievementName;
            iconImage.sprite = sprite;
            uncompletedOverlay.gameObject.SetActive(!completed);
            if (isGlitch)
            {
                glitchEffect.ApplyGlitchEffect();
            }
            else
            {
                glitchEffect.RemoveGlitchEffect();
            }
        }
    }
}