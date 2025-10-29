#if UNITY_EDITOR

using LisasPrimeTweenExtensions.Runtime;
using UnityEditor;
using UnityEngine;

namespace LisasPrimeTweenExtensions.Editor
{
    [CustomEditor(typeof(TweenSequence))]
    public class TweenSequenceWrapper : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var myTarget = (TweenSequence)target;

            if (!Application.isPlaying)
            {
                return;
            }

            if (GUILayout.Button("Play Tween"))
            {
                myTarget.PlaySequence();
            }
        }
    }

    [CustomPropertyDrawer(typeof(TweenSequenceElement))]
    public class TweenSequenceElementDrawer : PropertyDrawer
    {
        private static Texture2D _texture2D;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (_texture2D == null)
                _texture2D = EditorGUIUtility.IconContent("ScaleTool").image as Texture2D;

            EditorGUI.BeginProperty(position, label, property);

            var tweenRect = new Rect(position.x, position.y, position.width * 0.7f, EditorGUIUtility.singleLineHeight);
            var iconRect = new Rect(tweenRect.xMax + 5, position.y, 20, 20);

            var tweenBehaviourProp = property.FindPropertyRelative("TweenBehaviour");
            var isParallelProp = property.FindPropertyRelative("IsParallel");

            EditorGUI.PropertyField(tweenRect, tweenBehaviourProp, GUIContent.none);

            var iconContent = new GUIContent(_texture2D,
                isParallelProp.boolValue ? "Connected (parallel)" : "Not connected");

            var oldColor = GUI.color;
            if (!isParallelProp.boolValue)
            {
                GUI.color = new Color(1, 1, 1, 0.3f);
            }

            if (isParallelProp.boolValue)
            {
                var oldMatrix = GUI.matrix;
                GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), iconRect.center);

                if (GUI.Button(iconRect, iconContent, GUIStyle.none))
                    isParallelProp.boolValue = false;

                GUI.matrix = oldMatrix;
            }
            else
            {
                if (GUI.Button(iconRect, iconContent, GUIStyle.none))
                    isParallelProp.boolValue = true;
            }

            GUI.color = oldColor;

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }
    }
}

#endif