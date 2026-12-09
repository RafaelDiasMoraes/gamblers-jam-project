using System.Collections;
using Game.Scripts.UI;
using UnityEngine;

public class StartStandaloneGameplayUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(OpenGameplayUI());
    }

    private IEnumerator OpenGameplayUI()
    {
        yield return new WaitForSeconds(0.5f);
        yield return BasicUIManager.Instance.GetUI<GameplayHUD>().Open();
    }
}
