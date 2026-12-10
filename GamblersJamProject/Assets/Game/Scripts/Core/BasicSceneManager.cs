using System;
using System.Collections;
using Game.Scripts.UI;
using Game.Scripts.Core;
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
      // TEMP-FIX
      // The UI have a concurrency issue | The LoadScene is started from the Start method, and the
      // UI's register themselves also in the Start method
      yield return new WaitForSecondsRealtime(1f);
      
      var initialTime = Time.time;
      
      var windowsBootingUI = BasicUIManager.Instance.GetUI<WindowsBootingUI>();

      var gamePlaySceneLoading = SceneManager.LoadSceneAsync("GamePlay", new LoadSceneParameters(LoadSceneMode.Additive));
      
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
      SoundManager.Instance.PlayMusic();
   }
}
