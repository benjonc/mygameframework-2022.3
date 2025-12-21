using UnityEngine;


[CreateAssetMenu(fileName = "SprotoConfig.asset", menuName = "GameTool/SprotoConfig", order = 0)]
public class SprotoConfig : ScriptableObject
{
    public string LuaPath;
    public string LuaRocksPath;
    public string SprotoPath;
    public ExportType ExType;
    public string ExFolder;
    public string PackageName;
    public string NameSpace;
}
