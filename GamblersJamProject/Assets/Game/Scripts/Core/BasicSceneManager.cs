using System;
using System.Collections;
using Game.Scripts.UI;
using Game.Scripts.Core;
using Game.Scripts.GamePlay.Managers;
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
      yield return new WaitForEndOfFrame();
      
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
