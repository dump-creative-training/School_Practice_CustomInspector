using UnityEditor;
using UnityEngine;

namespace Sample
{
    [CustomEditor(typeof(EnemyStatus))]
    public class EnemyStatusEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            SerializedProperty maxHp = serializedObject.FindProperty("maxHp");
            SerializedProperty hp = serializedObject.FindProperty("hp");

            EditorGUILayout.PropertyField(maxHp, new GUIContent("最大HP"));
            EditorGUILayout.IntSlider(hp, 0, maxHp.intValue, new GUIContent("現在HP"));

            if (GUILayout.Button("HPを全回復"))
            {
                hp.intValue = maxHp.intValue;
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}