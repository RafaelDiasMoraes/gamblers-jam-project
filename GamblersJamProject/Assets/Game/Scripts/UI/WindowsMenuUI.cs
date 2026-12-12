using System;
using System.Collections.Generic;
using Game.Scripts.GamePlay.TaskManager;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Game.Scripts.UI
{
    public class WindowsMenuUI : MonoBaseUI
    {
        [SerializeField] TextMeshProUGUI username;
        [SerializeField] Button turnOffButton, closeButton, openGameButton, openTaskManagerButton;
        [SerializeField] private string[] randomNames = {"Ocelot", "Kingfisher", "Axolotl", "Hammerhead Shark", 
            "Capybara", "Falcon", "Octopus", "Pangolin", "Meerkat", "Chameleon", "Narwhal", "Wombat", "Pelican", "Tapir", 
            "Mantis Shrimp", "Snow Leopard", "Puffin", "Cobra", "Armadillo", "Hedgehog"};
        [SerializeField] private string[] randomAdjectives = {"Happy", "Sunny", "Cozy", "Bright", "Calm", "Lucky", "Sweet", 
            "Breezy", "Jolly", "Gentle", "Lively", "Peaceful", "Playful", "Warm", "Fresh", "Cheerful", "Mellow", "Kind", 
            "Shiny", "Neat"};

        private void Awake()
        {
            turnOffButton.onClick.AddListener(HandleOnQuitGameClicked);
            closeButton.onClick.AddListener(CloseMenu);
            openGameButton.onClick.AddListener(HandleOpenGameButton);
            openTaskManagerButton.onClick.AddListener(HandleOpenTaskManagerButton);
            #if UNITY_WEBGL

            int index = Random.Range(0, randomNames.Length);
            string newName = randomNames[index];

            index = Random.Range(0, randomAdjectives.Length);
            string adjective = randomAdjectives[index];
            username.text = $"{adjective}_{newName}";
            #else
            username.text = Environment.UserName;
            #endif
        }

        private void HandleOnQuitGameClicked()
        {
#if UNITY_WEBGL
            SceneManager.LoadScene("Main");
#else
            Application.Quit()

#endif
        }

        private void HandleOpenGameButton()
        {
            GameWindowUI gameWindowUI = BasicUIManager.Instance.GetUI<GameWindowUI>();
            if (gameWindowUI.IsOpened)
            {
                CloseMenu();
                return;
            }

            StartCoroutine(gameWindowUI.Open());
        }

        private void HandleOpenTaskManagerButton()
        {
            GameTaskManagerUI gameTaskManagerUI = BasicUIManager.Instance.GetUI<GameTaskManagerUI>();
            if (gameTaskManagerUI.IsOpened)
            {
                CloseMenu();
                return;
            }
            StartCoroutine(gameTaskManagerUI.Open());
        }

        private void CloseMenu()
        {
            StartCoroutine(Close());
        }
    }
}