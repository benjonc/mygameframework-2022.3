using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;


public class ExcelEditor
{
    [MenuItem("GameEditor/Excel Editor")]
    public static void ShowExample()
    {
        var wnd = EditorWindow.GetWindow<ExcelToolEditorWindow>();
        wnd.titleContent = new GUIContent("ExcelToolEditorWindow");
    }
}
