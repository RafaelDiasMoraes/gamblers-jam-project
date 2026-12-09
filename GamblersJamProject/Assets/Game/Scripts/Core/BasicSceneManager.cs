using System;
using System.Collections;
using Game.Scripts.UI;
using Unity.Loading;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.SceneManagement;
using Task = System.Threading.Tasks.Task;

public class BasicSceneManager : MonoBehaviour
{
   [SerializeField] private LoadableSceneId GamePlayScene;   
   
   public void Start()
   {
      StartCoroutine(LoadScene());
   }

   private IEnumerator LoadScene()
   {
      var windowsBootingUI = BasicUIManager.Instance.GetUI<WindowsBootingUI>();

      var gamePlaySceneLoading = SceneManager.LoadSceneAsync(GamePlayScene, new LoadSceneParameters(LoadSceneMode.Additive));
      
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
