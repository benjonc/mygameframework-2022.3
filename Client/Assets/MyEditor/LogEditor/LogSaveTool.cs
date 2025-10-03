using MyGameFK.Core;
using MyUtility.Extension;
using MyUtility.Singleton;
using System.IO;
using System.Text;
using UnityEngine;

namespace MYEditor.LogEditor
{
    public class LogSaveTool : BaseMonoSingleton<LogSaveTool>
    {
        private static bool _isInit = false;

        public static void CreateLogManager()
        {
            if (GameFKConfig.SaveLog)
            {
                if (!_isInit)
                {
                    GameObject prefab = Resources.Load<GameObject>("Prefabs/Log");
                    var obj = GameObject.Instantiate(prefab);
                    obj.ResetParent(GameCenter.FKRoot);
                    _isInit = true;
                }
            }
        }

        private void Start()
        {
            _strBuilder = new StringBuilder();
            Application.logMessageReceivedThreaded += OnReceivedMsg;
        }

        private void OnReceivedMsg(string condition, string stackTrace, LogType type)
        {
            _isNew = true;
            _strBuilder.Append($"{type} :{condition}\n{stackTrace} \n");
        }

        private void Update()
        {
            _tempTime += Time.deltaTime;
            if (_tempTime >= 1f)
            {
                _tempTime = 0;

                SaveLog();
            }
        }

        private void SaveLog()
        {
            if (!_isNew) return;

            var path = $"{Application.persistentDataPath}/log.txt";
            StreamWriter sw = null;
            if (!File.Exists(path))
            {
                sw = File.CreateText(path);
            }
            else
            {
                sw = File.AppendText(path);
            }

            sw.WriteLine(_strBuilder.ToString());
            sw.Close();

            _strBuilder.Clear();
        }


        private bool _isNew;
        private float _tempTime;
        private StringBuilder _strBuilder;
    }
}