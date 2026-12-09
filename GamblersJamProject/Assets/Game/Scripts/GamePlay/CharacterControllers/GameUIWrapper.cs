using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.Scripts.GamePlay.CharacterControllers
{
    public class GameUIWrapper : MonoBehaviour
    {
        [SerializeField] private CustomPlayerInputManager playerInputManager;
        [SerializeField] private GraphicRaycaster gameGraphicRaycaster;
        private GraphicRaycaster[] _graphicRaycasters;

        private void Start()
        {
            _graphicRaycasters = gameGraphicRaycaster.gameObject.GetComponentsInChildren<GraphicRaycaster>();
            playerInputManager.PlayerInputActions.UI.Click.performed += HandleGameUI;
        }

        private void HandleGameUI(InputAction.CallbackContext obj)
        {
            PointerEventData eventData = new (EventSystem.current)
            {
                position = GameplayInputManager.Instance.GetMousePosition()
            };
            List<RaycastResult> results = new ();
            foreach (GraphicRaycaster graphicRaycaster in _graphicRaycasters)
            {
                graphicRaycaster.Raycast(eventData, results);
            }
            
            results.Sort((a, b) =>
            {
                int sortCompare = b.sortingOrder.CompareTo(a.sortingOrder);
                return sortCompare != 0 ? sortCompare : b.depth.CompareTo(a.depth);
            });
            
            if (results.Count > 0)
            {
                ExecuteEvents.ExecuteHierarchy(
                    results[0].gameObject,
                    eventData,
                    ExecuteEvents.pointerClickHandler
                );
            }

        }
    }
}