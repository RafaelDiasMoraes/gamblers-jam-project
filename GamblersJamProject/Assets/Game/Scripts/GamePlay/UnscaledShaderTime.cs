using UnityEngine;

namespace Game.Scripts.GamePlay
{
    public class UnscaledShaderTime : MonoBehaviour
    {
        private static readonly int UnscaledTimeID = Shader.PropertyToID("_UnscaledTime");

        void Update()
        {
            Shader.SetGlobalFloat(UnscaledTimeID, Time.unscaledTime);
        }
    }
}