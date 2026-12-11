using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.Scripts.Editor
{
    public static class EditorScreenshot
    {

        [MenuItem("Tools/Take Game View Screenshot")]
        public static void Capture()
        {
            string folder = "Screenshots";
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            
            string fileName = $"{folder}/Screenshot_{Guid.NewGuid():N}.png";
            
            ScreenCapture.CaptureScreenshot(fileName, 1);

            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        
            Debug.Log($"screenshot saved to: {Path.GetFullPath(fileName)}");
        }
    }
}
