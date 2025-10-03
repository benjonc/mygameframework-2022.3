using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using MyGameFK.Core;
using Realms;
using UnityEngine;

namespace MyGameFK.DB
{
    public class RealmDBManager : BaseModule, IRealmDBManager
    {
        
        public override async UniTask OnCreate()
        {
            _waitSaveList = new Queue<BaseDB>();
            await UniTask.Yield();

            _isWork = true;
            Work().Forget();
        }

        public override void OnEditorGUI()
        {
        }

        public override void OnExit()
        {
        }

        public override void OnUpdate()
        {
        }

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <typeparam name="T"> 数据类型 </typeparam>
        /// <param name="dataName"> 数据名 </param>
        /// <returns> 数据对象 </returns>
        public T GetData<T>(string dataName) where T : BaseDB
        {
            var rm = Realm.GetInstance();
            var node = rm.All<RealmNode>().FirstOrDefault(item => item.Name == dataName);
            if (node == null) return null;

            var dataObj = node.GetData<T>();
            return dataObj;
        }

        /// <summary>
        /// 存储数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        public void Save<T>(T data) where T : BaseDB
        {
            if (_waitSaveList.Contains(data)) return;

            _waitSaveList.Enqueue(data);
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="dataName"> 数据名 </param>
        public void Delete(string dataName)
        {
            UniTask.RunOnThreadPool(() =>
            {
                var rm = Realm.GetInstance();
                rm.Write(() =>
                {
                    var node = rm.All<RealmNode>().FirstOrDefault(item => item.Name == dataName);
                    if (node != null)
                    {
                        rm.Remove(node);
                    }
                });
            });
        }

        /// <summary>
        /// 清理所有
        /// </summary>
        public void ClearDB()
        {
            UniTask.RunOnThreadPool(() =>
            {
                var rm = Realm.GetInstance();
                rm.Write(() =>
                {
                    rm.RemoveAll();
                });
            });
        }

        /// <summary>
        /// 在新线程中存储数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="data"></param>
        private void SaveData<T>(T data) where T : BaseDB
        {
            UniTask.RunOnThreadPool(() =>
            {
                var rm = Realm.GetInstance();
                rm.Write(() =>
                {
                    var node = rm.All<RealmNode>().FirstOrDefault(item => item.Name == data.Name);
                    if (node == null)
                    {
                        node = new RealmNode();
                        node.SetData(data);
                        rm.Add(node);
                    }
                    else
                    {
                        node.SetData(data);
                    }
                    rm.Refresh();
                });
            });
        }

        /// <summary>
        /// 每隔0.5s存储一次数据
        /// </summary>
        /// <returns></returns>
        private async UniTask Work()
        {
            while (_isWork)
            {
                await UniTask.Yield();

                _curTime += Time.deltaTime;
                if (_curTime >= _interval)
                {
                    _curTime = 0;
                    if (_waitSaveList.Count == 0) continue;

                    var data = _waitSaveList.Dequeue();
                    SaveData(data);
                }
            }
        }

        private bool _isWork;
        private float _curTime;
        private float _interval = 0.5f;
        private Queue<BaseDB> _waitSaveList;
    }
}
