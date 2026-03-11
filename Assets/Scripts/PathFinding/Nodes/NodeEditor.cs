#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
namespace BaseScripts
{
    [CustomEditor(typeof(Node), true)]
    public class NodeEditor : Editor
    {
        private SerializedProperty _nodeTypeProp;
        private SerializedProperty _neighboursProp;
        private SerializedProperty _isScriptedProp;

        private void OnEnable()
        {
            _nodeTypeProp = serializedObject.FindProperty("nodeType");
            _neighboursProp = serializedObject.FindProperty("neighbours");
            _isScriptedProp = serializedObject.FindProperty("isScipted");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(_nodeTypeProp);
            EditorGUILayout.PropertyField(_neighboursProp);

            NodeType type = (NodeType)_nodeTypeProp.enumValueIndex;
            
            if (type == NodeType.Jump)
            {
                EditorGUILayout.PropertyField(_isScriptedProp);
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
#endif
}