using System;
using System.Collections;
using Cysharp.Threading.Tasks;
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
      
      while (!gamePlaySceneLoading.isDone)
      {
         yield return null;
      }
      
      var elapsedTime = Time.time - initialTime;
      
      yield return new WaitForSeconds(Math.Max(3 - elapsedTime, 0));

      yield return windowsBootingUI.Close();
      

      SoundManager.Instance.PlayMusic();
      ShowTutorial().Forget();
   }
   
   private async UniTask ShowTutorial()
   {
      await BasicUIManager.Instance.GetUI<TutorialUI>().OpenAndWaitCloseAsync();
      GameplayManager.Instance.Initialize();
      EnemiesManager.Instance.Initialize();
   }
}
