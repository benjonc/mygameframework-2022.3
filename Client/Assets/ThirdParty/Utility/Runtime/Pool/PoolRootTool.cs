using MyUtility.Extension;
using UnityEngine;

namespace MyUtility.Pool
{

    internal static class PoolRootTool
    {
        public static GameObject Root { get; private set; }

        static PoolRootTool()
        {
            Root = GameObject.Find(POOLNAME);
            if (Root == null)
            {
                Root = new GameObject(POOLNAME);
                Root.ResetTransform();
            }
            GameObject.DontDestroyOnLoad(Root);
        }

        private const string POOLNAME = "@ObjectPoolRoot";
    }

}