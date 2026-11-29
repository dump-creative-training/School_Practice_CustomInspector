using UnityEngine;
using UnityEditor;

namespace Sample
{
    [CustomEditor(typeof(PlayerStatus))]
    public class PlayerStatusEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            SerializedProperty moveSpeed = serializedObject.FindProperty("moveSpeed");
            SerializedProperty jumpPower = serializedObject.FindProperty("jumpPower");
            SerializedProperty maxHp = serializedObject.FindProperty("maxHp");

            EditorGUILayout.Slider(moveSpeed, 0f, 20f, new GUIContent("移動速度"));
            if (moveSpeed.floatValue == 0f)
            {
                EditorGUILayout.HelpBox("移動速度が0です。プレイヤーが動きません。", MessageType.Warning);
            }

            EditorGUILayout.Slider(jumpPower, 0f, 30f, new GUIContent("ジャンプ力"));
            if (jumpPower.floatValue > 20f)
            {
                EditorGUILayout.HelpBox("ジャンプ力が大きすぎます。天井を突き抜ける可能性があります。", MessageType.Warning);
            }
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("体力の最大値");
            maxHp.intValue = EditorGUILayout.IntField(maxHp.intValue, GUILayout.Width(48));
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(10);

            if (GUILayout.Button("初期値に戻す"))
            {
                moveSpeed.floatValue = 5f;
                jumpPower.floatValue = 10f;
            }

            EditorGUILayout.Space(10);

            EditorGUILayout.HelpBox("メッセージを表示することもできる。", MessageType.Info);

            serializedObject.ApplyModifiedProperties();
        }
    }
}