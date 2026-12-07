using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Scripts.GamePlay.GameplayCamera
{
    public class GameplayCameraCulling : MonoBehaviour
    {
        private int _cullableLayerMask;
        private int _opacityID;
        private readonly RaycastHit[] _hits = new RaycastHit[10];
        private readonly Dictionary<GameObject, List<MeshRenderer>> _culledMeshes = new ();
        private MaterialPropertyBlock _materialPropertyBlock;

        private void Awake()
        {
            _cullableLayerMask = LayerMask.GetMask("Cullable");
            _opacityID = Shader.PropertyToID("_Opacity");
            _materialPropertyBlock = new MaterialPropertyBlock();
        }

        private void Update()
        {
            int result = Physics.SphereCastNonAlloc(transform.position - transform.forward * 2, 3f , transform.forward, _hits, 10f,  _cullableLayerMask, QueryTriggerInteraction.Ignore);
            HashSet<GameObject> culledMeshes = new HashSet<GameObject>();
            for (int i = 0; i < result; i++)
            {
                RaycastHit hit = _hits[i];
                culledMeshes.Add(hit.collider.gameObject);
            }
            List<GameObject> removedGameObjects = _culledMeshes.Keys.Except(culledMeshes).ToList();
            foreach (GameObject removedGameObject in removedGameObjects)
            {
                if (_culledMeshes.TryGetValue(removedGameObject, out List<MeshRenderer> renderers))
                {
                    foreach (MeshRenderer renderer in renderers)
                    {
                        renderer.GetPropertyBlock(_materialPropertyBlock);
                        _materialPropertyBlock.SetFloat(_opacityID, 1);
                        renderer.SetPropertyBlock(_materialPropertyBlock);
                    }
                }
                _culledMeshes.Remove(removedGameObject);
            }

            foreach (GameObject culledMesh in culledMeshes)
            {
                if (_culledMeshes.ContainsKey(culledMesh))
                {
                    continue;
                }
                List<MeshRenderer> meshRenderers = culledMesh.GetComponentsInChildren<MeshRenderer>().ToList();
                foreach (MeshRenderer meshRenderer in meshRenderers)
                {
                    meshRenderer.GetPropertyBlock(_materialPropertyBlock);
                    _materialPropertyBlock.SetFloat(_opacityID, 0.2f);
                    meshRenderer.SetPropertyBlock(_materialPropertyBlock);
                }
                _culledMeshes.Add(culledMesh, meshRenderers);
            }
        }
    }
}