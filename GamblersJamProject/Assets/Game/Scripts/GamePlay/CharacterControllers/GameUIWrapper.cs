using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.Scripts.GamePlay.CharacterControllers
{
    public class GameUIWrapper : MonoBehaviour
    {
        [SerializeField] private GraphicRaycaster gameGraphicRaycaster;
        private GraphicRaycaster[] _graphicRaycasters;

        private void Start()
        {
            _graphicRaycasters = gameGraphicRaycaster.gameObject.GetComponentsInChildren<GraphicRaycaster>();
            foreach (GraphicRaycaster graphicRaycaster in _graphicRaycasters)
            {
                graphicRaycaster.enabled = false;
            }
            HoverGameUITask(destroyCancellationToken).Forget();
        }

        private async UniTask HoverGameUITask(CancellationToken token)
        {
            HashSet<GameObject> currentResults = new ();
            List<RaycastResult> results = new ();
            while (!token.IsCancellationRequested)
            {
                await UniTask.Yield(token);
                PointerEventData eventData = new (EventSystem.current)
                {
                    position = GameplayInputManager.Instance.GetMousePosition()
                };
                results.Clear();
                foreach (GraphicRaycaster graphicRaycaster in _graphicRaycasters)
                {
                    graphicRaycaster.Raycast(eventData, results);
                }
                HashSet<GameObject> pointerEntered = new HashSet<GameObject>();
                foreach (RaycastResult raycastResult in results)
                {
                    if (currentResults.Contains(raycastResult.gameObject))
                    {
                        currentResults.Remove(raycastResult.gameObject);
                    }
                    else
                    {
                        pointerEntered.Add(raycastResult.gameObject);
                    }
                }

                foreach (GameObject pointerEnteredObject in pointerEntered)
                {
                    ExecuteEvents.ExecuteHierarchy(
                        pointerEnteredObject,
                        eventData,
                        ExecuteEvents.pointerEnterHandler
                    );
                }

                foreach (GameObject currentResult in currentResults)
                {
                    ExecuteEvents.ExecuteHierarchy(
                        currentResult,
                        eventData,
                        ExecuteEvents.pointerExitHandler
                    );
                }
                currentResults = new HashSet<GameObject>(results.Select(result => result.gameObject));
            
                if (!CustomPlayerInputManager.Instance.PlayerInputActions.UI.Click.WasPerformedThisFrame())
                {
                    continue;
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
}