using UnityEditor;

namespace MyGameFK.Editor
{
    public class MYGameFKEditor : EditorWindow
    {
        [MenuItem("GameEditor/HomeEditor")]
        private static void OpenWindow()
        {
            GetWindow<MYGameFKEditor>().Show();
        }


        //protected override OdinMenuTree BuildMenuTree()
        //{
        //    var tree = new OdinMenuTree();
        //    tree.Selection.SupportsMultiSelect = false;

        //    tree.Add("UIConfig", new UIEditor1());

        //    return tree;
        //}
    }
}
