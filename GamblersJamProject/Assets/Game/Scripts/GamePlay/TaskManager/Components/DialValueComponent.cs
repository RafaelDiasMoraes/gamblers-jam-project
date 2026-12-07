using TMPro;
using UnityEngine;

namespace Game.Scripts.GamePlay.TaskManager.Components
{
    public class DialValueComponent : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI valueText;
        
        public void SetText(string text, float angle)
        {
            valueText.text = text;
            valueText.transform.localEulerAngles = new Vector3(0, 0, angle);
        }
    }
}