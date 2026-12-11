
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.GamePlay
{
    public class AchievementElement : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image iconImage;


        public void SetData(string achievementName, Sprite sprite)
        {
            nameText.text = achievementName;
            iconImage.sprite = sprite;
            
        }
    }
}