using cfg;
using MyGameFK.Core;
using MyGameFK.Debug;
using MyUtility.Singleton;
using SimpleJSON;
using UnityEngine;

namespace Manager
{
    public class TableManager : BaseSingleton<TableManager>
    {
        public Tables AllTables => _tables;

        public void LoadAllTables()
        {
            _tables = new Tables(LoadTable);
        }

        private JSONNode LoadTable(string tableName)
        {
            var textAsset = GameFacade.ResMgr.LoadAsset<TextAsset>($"Tables_{tableName}");
            if (textAsset == null)
            {
                Log.Error($"Load Tables_{tableName} failed, Please check table file.");
                return null;
            }

            var node = JSON.Parse(textAsset.text);
            return node;
        }

        protected override void OnInit()
        {
        }

        protected override void OnDispose()
        {
        }

        private Tables _tables;
    }
}