using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.UI;

public class CameraToUI : MonoBehaviour
{
    [SerializeField] private Camera cam;

    private RenderTexture rt;

    private void Start()
    {
        if(!BasicUIManager.Instance)
            return;
        
        var gameplayUI = BasicUIManager.Instance.GetUI<GameWindowUI>();
        
        if(!gameplayUI)
            return;
        
        var rawImage = gameplayUI.RawImage;
        
        Rect r = rawImage.rectTransform.rect;
        rt = new RenderTexture((int)r.width, (int)r.height, 24);
        cam.targetTexture = rt;
        rawImage.texture = rt;
    }

    private void OnDestroy()
    {
        if (cam != null) cam.targetTexture = null;
        if (rt != null) rt.Release();
    }
}
