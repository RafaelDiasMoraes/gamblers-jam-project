using System;
using System.Collections.Generic;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.UI;

public class IndicatorData
{
    public Sprite sprite;
    public Transform transform;
    public IndicatorUIComponent indicatorComponent;
}

public enum IndicatorType
{
    Boss,
    Chest
}

public class IndicatorUI : MonoBehaviour, IResetComponent
{
    public static IndicatorUI Instance;
    
    [SerializeField]
    private Dictionary<IndicatorType, Sprite> indicatorIcons = new Dictionary<IndicatorType, Sprite>();

    [SerializeField] 
    private Camera camera;
    
    [SerializeField]
    private IndicatorUIComponent indicatorComponent;
    
    [SerializeField]
    private RectTransform rect;

    [SerializeField] public Vector2 indicatorOffset;
    
    private Dictionary<IndicatorType, List<IndicatorData>> indicatorGroups =
        new Dictionary<IndicatorType, List<IndicatorData>>();
    
    private void Awake()
    {
        Instance = this;
        
 
    }
    
    public void ResetComponent()
    {
        foreach (var indicatorGroup in indicatorGroups)
        {
            foreach (var indicator in indicatorGroup.Value)
            {
                Destroy(indicator.indicatorComponent.gameObject);
            }
        }
        
        indicatorGroups.Clear();
        
        foreach (var indicatorIcon in indicatorIcons)
        {
            indicatorGroups.Add(indicatorIcon.Key, new List<IndicatorData>());
        }
        
    }

    public void AddIndicator(IndicatorType indicatorType, Transform indicatorTransform)
    {
        var newImage = Instantiate(indicatorComponent, rect);
        newImage.gameObject.SetActive(true);
        newImage.indicatorImage.sprite = indicatorIcons[indicatorType];
        
        indicatorGroups[indicatorType].Add(new IndicatorData()
        {
            sprite = indicatorIcons[indicatorType],
            transform = indicatorTransform,
            indicatorComponent = newImage
        });
    }
    
    public void Update()
    {
        foreach (var indicatorGroup in indicatorGroups)
        {
            for (int i = indicatorGroup.Value.Count - 1; i >= 0; i--)
            {
                var indicatorData = indicatorGroup.Value[i];
                if (!indicatorData.transform)
                {
                    Destroy(indicatorData.indicatorComponent.gameObject);
                    indicatorGroup.Value.RemoveAt(i);
                    continue;
                }
                if (InsideCamera(indicatorData.transform.position))
                {
                    indicatorData.indicatorComponent.gameObject.SetActive(false);
                    continue;
                }
                indicatorData.indicatorComponent.gameObject.SetActive(true);

                var point = GetScreenPosition(indicatorData.transform.position);

                var rectWidth = (rect.rect.width / 2) - (indicatorComponent.rectTransform.sizeDelta.x/2) + indicatorOffset.x;
                point.x = Mathf.Clamp(point.x, -rectWidth, rectWidth);
                
                var rectHeight = (rect.rect.height / 2) - (indicatorComponent.rectTransform.sizeDelta.y/2) + indicatorOffset.y;
                point.y = Mathf.Clamp(point.y, -rectHeight, rectHeight);
                
                indicatorData.indicatorComponent.rectTransform.localPosition = point;
            }
        }
    }

    private Vector2 GetScreenPosition(Vector3 position)
    {
        var rectTransformLocalPosition = camera.WorldToScreenPoint(position);
        
        int multiplier = rectTransformLocalPosition.z <= 0 ? -1 : 1;
                
        rectTransformLocalPosition.z = 0;
                
          
                
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, rectTransformLocalPosition, camera,
                out Vector2 point))
        {
            return point * multiplier;
        }

        return Vector2.zero;
    }
    private bool InsideCamera(Vector3 position)
    {
        Vector3 viewportPoint = camera.WorldToViewportPoint(position);

        return viewportPoint.z > 0.00f &&
               viewportPoint.x >= 0.05f && viewportPoint.x <= 0.95f &&
               viewportPoint.y >= 0.05f && viewportPoint.y <= 0.95f;
    }

   
}
