using MyUtility.Extension;
using UnityEngine;

namespace MyUtility.Pool
{
    internal class PoolRoot
    {
        public GameObject ShowRoot => _showRoot;
        public GameObject HideRoot => _hideRoot;
        public GameObject Root { get; private set; }

        public PoolRoot(string poolName)
        {
            _poolName = $"@{poolName}";
            CreateRoot();
        }


        private void CreateRoot()
        {
            Root = GameObject.Find(_poolName);
            if (Root == null)
            {
                Root = new GameObject(_poolName);
                Root.ResetParent(PoolRootTool.Root);
            }

            GetOrCreate(Root, SHOWROOTNAME, ref _showRoot);
            GetOrCreate(Root, HideROOTNAME, ref _hideRoot);
            HideRoot.transform.localPosition = Vector3.right * FARDIS;

            GameObject.DontDestroyOnLoad(Root);
        }

        private void GetOrCreate(GameObject root, string name, ref GameObject obj)
        {
            var tempObj = root.transform.Find(name);
            if (tempObj == null)
            {
                tempObj = new GameObject(name).transform;
                tempObj.ResetParent(root);
            }
            obj = tempObj.gameObject;
        }


        private string _poolName;

        private GameObject _showRoot;
        private GameObject _hideRoot;

        private const float FARDIS = 10000f;
        private const string SHOWROOTNAME = "ShowRoot";
        private const string HideROOTNAME = "HideRoot";
    }

}