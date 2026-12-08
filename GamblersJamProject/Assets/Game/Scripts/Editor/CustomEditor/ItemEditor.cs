using System.IO;
using Game.Scripts.GamePlay.Items;
using UnityEditor;
using UnityEngine;

namespace Game.Scripts.Editor.CustomEditor
{
    [UnityEditor.CustomEditor(typeof(BaseItemData), true)]
    public class ItemEditor : UnityEditor.Editor
    {
        private static string _iconPath = "Temp/InventoryIcons";
        private string[] _iconNames;

        private void OnEnable()
        {
            Texture2D[] icons = Resources.LoadAll<Texture2D>(_iconPath);
            _iconNames = new string[icons.Length + 1];
            _iconNames[0] = "None";
            for (int i = 0; i < icons.Length; i++)
            {
                _iconNames[i + 1] = icons[i].name;
            }
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
            }
            SerializedProperty itemPath = serializedObject.FindProperty("itemPath");
            int currentIndex = 0;
            if (!string.IsNullOrEmpty(itemPath.stringValue))
            {
                string fileName = Path.GetFileName(itemPath.stringValue);
                for (int index = 0; index < _iconNames.Length; index++)
                {
                    string icon = _iconNames[index];
                    if (fileName == icon)
                    {
                        currentIndex = index;
                    }
                }
            }
            
            int newIndex = EditorGUILayout.Popup("Select Icon", currentIndex, _iconNames);
            if (newIndex != currentIndex)
            {
                itemPath.stringValue = newIndex == 0 ? string.Empty : $"{_iconPath}/{_iconNames[newIndex]}";
            }
            EditorGUILayout.Space();
            DrawPropertiesExcluding(serializedObject, "m_Script","itemPath");
            serializedObject.ApplyModifiedProperties();
        }
    }
}