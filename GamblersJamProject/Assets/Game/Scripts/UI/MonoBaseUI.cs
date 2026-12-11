using System;
using System.Collections;
using UnityEngine;

public abstract class MonoBaseUI : MonoBehaviour, IBaseUI
{
    [SerializeField]
    protected CanvasGroup canvasGroup;

    [SerializeField] 
    protected GameObject root;
    
    [SerializeField]
    protected float fadeInDuration;
    [SerializeField]
    protected float fadeOutDuration;

    public bool IsOpened
    {
        get;
        private set;
    }

    protected virtual void Start()
    {
        IsOpened = false;
        Disable();
        if(BasicUIManager.Instance)
            BasicUIManager.Instance.RegisterUI(this);
    }
    
    
    public virtual IEnumerator Open()
    {
        IsOpened = true;
        yield return FadeInAnimation();
    }
    
    public virtual IEnumerator Close()
    {
        IsOpened = false;
        yield return FadeOutAnimation();
    }

    public virtual void Disable()
    {
        canvasGroup.interactable = false;
        canvasGroup.alpha = 0;
        root.SetActive(false);
    }
    
    public virtual void Enable()
    {
        canvasGroup.interactable = true;
        root.SetActive(true);
    }


    public IEnumerator FadeInAnimation()
    {
        root.SetActive(true);
        canvasGroup.blocksRaycasts = true;

        float t = 0f;
        float start = canvasGroup.alpha;
        while (t < fadeInDuration)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(start, 1f, t / fadeInDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
    }
    
    public IEnumerator FadeOutAnimation()
    {
        canvasGroup.interactable = false;

        float t = 0f;
        float start = canvasGroup.alpha;
        while (t < fadeOutDuration)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(start, 0f, t / fadeOutDuration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
        root.SetActive(false);
    }
}
