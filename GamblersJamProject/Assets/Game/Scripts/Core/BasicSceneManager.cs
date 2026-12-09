using System.Collections;
using Game.Scripts.UI;
using Unity.Loading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BasicSceneManager : MonoBehaviour
{
   
   public void Start()
   {
      StartCoroutine(LoadScene());
   }

   private IEnumerator LoadScene()
   {
      var windowsBootingUI = BasicUIManager.Instance.GetUI<WindowsBootingUI>();

      var gamePlaySceneLoading = SceneManager.LoadSceneAsync("GamePlay", new LoadSceneParameters(LoadSceneMode.Additive));
      
      while (!gamePlaySceneLoading.isDone)
      {
         yield return null;
      }

      yield return new WaitForSeconds(3);
      
            
      var windowsUI = BasicUIManager.Instance.GetUI<WindowsUI>();

      yield return windowsUI.Open();
      
      var gameplayHUD = BasicUIManager.Instance.GetUI<GameplayHUD>();

      yield return gameplayHUD.Open();

      yield return windowsBootingUI.Close();

   }
}
