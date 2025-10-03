using UnityEditor;
using UnityEditor.Compilation;

namespace MYEditor.RefreshEditor
{
    public class RefreshEditor
    {
        [MenuItem("GameEditor/Refresh")]
        public static void Refresh()
        {
            CompilationPipeline.RequestScriptCompilation();
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        }

        [UnityEditor.Callbacks.DidReloadScripts]
        private static void OnScriptsReloaded()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        }
    }
}