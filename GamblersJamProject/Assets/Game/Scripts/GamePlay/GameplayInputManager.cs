using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameplayInputManager : MonoBehaviour
{
    public static GameplayInputManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    [SerializeField]
    private Camera gameplayCamera;
    
    private RawImage rawImages;

    public void Start()
    {
        rawImages = FindAnyObjectByType<RawImage>(findObjectsInactive: FindObjectsInactive.Include);
    }

    public bool MouseRaycastPosition(out Vector3 hitPoint, LayerMask layerMask)
    {
        hitPoint = default;
        if (!MouseRaycastHit(out RaycastHit raycastHit, layerMask))
        {
            return false;
        }
        hitPoint = raycastHit.point;
        return true;
    }

    public bool MouseRaycastHit(out RaycastHit hitPoint, LayerMask layerMask)
    {
        hitPoint = default;
        return rawImages ? MouseRenderCameraRaycastHit(out hitPoint, layerMask) : MouseCameraRaycastHit(out hitPoint, layerMask);
    }

    public Vector2 GetMousePosition()
    {
        Vector2 mouseScreen = Mouse.current.position.value;
        if (rawImages != null && TryGetViewportPoint(mouseScreen, out Vector2 viewport))
        {
            return gameplayCamera.ViewportToScreenPoint(viewport);
        }
        return mouseScreen;
    }

    public bool MouseRenderCameraRaycastHit(out RaycastHit hitPoint, LayerMask layerMask)
    {
        Debug.Log("MouseRenderCameraRaycastPosition");
        
        Vector2 mouseScreen = Mouse.current.position.value;
        
        hitPoint = default;
        
        if (!TryGetViewportPoint(mouseScreen, out Vector2 viewport)) return false;
        
        Ray ray = gameplayCamera.ViewportPointToRay(viewport);

        return Physics.Raycast(ray, out hitPoint, 100, layerMask);
    }

    public bool MouseCameraRaycastHit(out RaycastHit hitPoint, LayerMask layerMask)
    {
        var ray = gameplayCamera.ScreenPointToRay(Mouse.current.position.value);
        hitPoint = default;
        
        return Physics.Raycast(ray, out hitPoint, layerMask);
    }
    bool TryGetViewportPoint(Vector2 screenPos, out Vector2 viewport)
    {
        viewport = default;
        RectTransform rt = rawImages.rectTransform;
        
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, screenPos, rawImages.canvas.worldCamera, out Vector2 local))
            return false;
        
        Rect r = rt.rect;
        Vector2 normalized = new Vector2(
            (local.x - r.x) / r.width,
            (local.y - r.y) / r.height);

  
        Rect uv = rawImages.uvRect;
        viewport = new Vector2(
            uv.x + normalized.x * uv.width,
            uv.y + normalized.y * uv.height);

        return true;
    }
}
