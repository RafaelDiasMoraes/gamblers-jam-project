using System;
using UnityEngine;
using UnityEngine.UI;

public class WindowsUI : MonoBaseUI
{
    [SerializeField] private RawImage rawImage;
    
    public RawImage RawImage { get { return rawImage; } }
}
