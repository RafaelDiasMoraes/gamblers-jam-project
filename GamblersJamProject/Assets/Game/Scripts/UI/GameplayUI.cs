using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI
{
    public class GameplayUI : MonoBaseUI
    {
        [SerializeField] private RawImage rawImage;
    
        public RawImage RawImage { get { return rawImage; } }
    }
}