using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI
{
    public class GameWindowUI : MonoBaseUI
    {
        [SerializeField] private RawImage rawImage;
    
        public RawImage RawImage { get { return rawImage; } }
    }
}