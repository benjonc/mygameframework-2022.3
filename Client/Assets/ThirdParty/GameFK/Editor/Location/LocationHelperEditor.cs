using MyGameFK.Location;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

// TODO: 待实现
// [CustomEditor(typeof(LocationHelper))]
public class LocationHelperEditor : SelectableEditor
{
    private SerializedProperty _locationId;
    private SerializedProperty _locationStr;
 
    protected override void OnEnable()
    {
        base.OnEnable();
        
        _locationId = serializedObject.FindProperty("Id");
        _locationStr = serializedObject.FindProperty("LocationStr");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        
        // 画一个Button
        if (GUILayout.Button("Refresh"))
        {
            LoadEditorLocationStr();
        }
        
        EditorGUILayout.Space();

        // serializedObject.Update();
        // EditorGUILayout.PropertyField(_locationId);
        // EditorGUILayout.PropertyField(_locationStr);
        // serializedObject.ApplyModifiedProperties();
    }

    private void LoadEditorLocationStr()
    {
        // TODO: 待添加在Editor下读取多语言数据
        
    }
}
