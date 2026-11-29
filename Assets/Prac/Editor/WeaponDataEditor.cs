using UnityEditor;
using UnityEngine;

namespace Prac
{
    [CustomEditor(typeof(WeaponData))]
    public class WeaponDataEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            SerializedProperty weaponName = serializedObject.FindProperty("weaponName");
            SerializedProperty attack = serializedObject.FindProperty("attack");
            SerializedProperty attackInterval = serializedObject.FindProperty("attackInterval");

            EditorGUILayout.PropertyField(weaponName, new GUIContent("武器名（10文字以内）"));

            if (weaponName.stringValue.Length > 10)
            {
                weaponName.stringValue = weaponName.stringValue.Substring(0, 10);
            }

            EditorGUILayout.IntSlider(attack, 1, 100, new GUIContent("攻撃力（1-100）"));
            EditorGUILayout.Slider(attackInterval, 0.1f, 3f, new GUIContent("攻撃間隔（0.1-3秒）"));

            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.Space();

            WeaponData weaponData = target as WeaponData;
            float dps = weaponData.GetDPS();
            EditorGUILayout.LabelField("秒間ダメージ（DPS）", dps.ToString("F1"));
        }
    }
}