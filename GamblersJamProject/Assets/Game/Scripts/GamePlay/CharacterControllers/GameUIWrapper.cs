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
            GameObject lastHover = new ();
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
                results.Sort((a, b) =>
                {
                    int sortCompare = b.sortingOrder.CompareTo(a.sortingOrder);
                    return sortCompare != 0 ? sortCompare : b.depth.CompareTo(a.depth);
                });

                if (results.Count == 0)
                {
                    if (lastHover != null)
                    {
                        ExecuteEvents.ExecuteHierarchy(
                            lastHover,
                            eventData,
                            ExecuteEvents.pointerExitHandler
                        );
                        lastHover = null;
                    }
                    continue;
                }
                if (lastHover != results[0].gameObject)
                {
                    if (lastHover != null)
                    {
                        ExecuteEvents.ExecuteHierarchy(
                            lastHover,
                            eventData,
                            ExecuteEvents.pointerExitHandler
                        );
                    }

                    lastHover = results[0].gameObject;
                    ExecuteEvents.ExecuteHierarchy(
                        lastHover,
                        eventData,
                        ExecuteEvents.pointerEnterHandler
                    );
                }
            
                if (!CustomPlayerInputManager.Instance.PlayerInputActions.UI.Click.WasPerformedThisFrame())
                {
                    continue;
                }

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