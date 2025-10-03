using System;
using UnityEngine;


[Serializable]
public class ExcelToolData : ScriptableObject
{
    public string ExportPath;
    public string CSharpPath;
    public string LubanToolPath;
    public string DataTablesPath;
    public ExcelExportType ExcelExportType;
}
