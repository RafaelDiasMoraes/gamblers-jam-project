using System;
using System.Collections;
using Game.Scripts.Core;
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
      var initialTime = Time.time;
      
      var windowsBootingUI = BasicUIManager.Instance.GetUI<WindowsBootingUI>();

      var gamePlaySceneLoading = SceneManager.LoadSceneAsync(GamePlayScene, new LoadSceneParameters(LoadSceneMode.Additive));

      var windowsUI = BasicUIManager.Instance.GetUI<WindowsUI>();

      yield return windowsUI.Open();
      
      var gameplayHUD = BasicUIManager.Instance.GetUI<GameplayHUD>();

      yield return gameplayHUD.Open();
      
      while (!gamePlaySceneLoading.isDone)
      {
         yield return null;
      }

      var elapsedTime = Time.time - initialTime;
      
      yield return new WaitForSeconds(Math.Max(3 - elapsedTime, 0));

      yield return windowsBootingUI.Close();
      
      GameplayManager.Instance.Initialize();
      EnemiesManager.Instance.Initialize();
   }
}
