using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using MyUtility.Pool;
using UnityEngine;
using UnityEngine.UIElements;

namespace MyUtility.UniTaskTool
{
    /// <summary>
    /// 普通异步任务节点
    /// </summary>
    public class UniTaskNode
    {
        public static UniTaskNode CreateTask(Func<CancellationToken, UniTask> task, CancellationTokenSource cancellationTokenSource = default)
        {
            var taskNode = _pool.GetObject(task, cancellationTokenSource);
            return taskNode;
        }

        public static async UniTask DoTask(Func<CancellationToken, UniTask> task, CancellationTokenSource cancellationTokenSource = default)
        {
            var taskNode = _pool.GetObject(task, cancellationTokenSource);
            await taskNode.DoTask();
        }
        
        public static UniTaskNode DoVoidTask(Func<CancellationToken, UniTask> task, CancellationTokenSource cancellationTokenSource = default)
        {
            var taskNode = _pool.GetObject(task, cancellationTokenSource);

            taskNode.DoVoid();
            return taskNode;
        }
        
        
        public int Id { get; private set; }
        public bool IsDone { get; private set; }
        public Func<CancellationToken, UniTask> TaskFn { get; private set; }

        public CancellationTokenSource CancelTokenSrc 
        {
            get
            {
                if (_cancelTokenSrc == null || _cancelTokenSrc.IsCancellationRequested)
                    _cancelTokenSrc = new CancellationTokenSource();
                return _cancelTokenSrc;
            }
        }

        public UniTaskNode(int id, Func<CancellationToken, UniTask> task)
        {
            Id = id;
            TaskFn = task;
            IsDone = false;
            _cancelTokenSrc = new CancellationTokenSource();
        }
        
        public UniTaskNode(int id, Func<CancellationToken, UniTask> task, CancellationTokenSource cancelTokenSrc)
        {
            Id = id;
            TaskFn = task;
            IsDone = false;
            _cancelTokenSrc = cancelTokenSrc;
        }

        public void DoVoid()
        {
            DoTask().Forget();
        }

        public async UniTask DoTask()
        {
            try
            {
                if (TaskFn == null)
                {
                    throw new Exception("The task function is null！");
                }
                
                await TaskFn.Invoke(_token);
            }
            finally
            {
                IsDone = true;
                _allNodes.Remove(Id);
                _pool.Recycle(this);
            }
        }

        public void CancelTask()
        {
            CancelTokenSrc.Cancel();
        }

        private CancellationTokenSource _cancelTokenSrc;
        private CancellationToken _token => CancelTokenSrc.Token;

        static UniTaskNode()
        {
            _id = 0;
            _allNodes = new Dictionary<int, UniTaskNode>();
            
            _pool = ObjectPool<UniTaskNode>.GetPool("UniTaskNode_Pool", CreateTask, OnActive, OnRelease, OnDestroy);
        }
        
        private static int _id;
        private static Dictionary<int, UniTaskNode> _allNodes;


        private static UniTaskNode CreateTask(params object[] args)
        {
            if (args is { Length: < 1 })
            {
                Debug.LogError("传入参数数量错误，无法创建UniTaskNode!");
                return null;
            }

            Func<CancellationToken, UniTask> task = null;
            CancellationTokenSource cancelTokenSrc = null;
            
            if (args is { Length: >= 1 })
            {
                task  = args[0] as Func<CancellationToken, UniTask>;
            }
            
            if (args is { Length: >= 2 })
            {
                cancelTokenSrc = args[1] as CancellationTokenSource;
            }

            _id += 1;
            var node = new UniTaskNode(_id, task, cancelTokenSrc);
            return node;
        }

        private static void OnActive(UniTaskNode node, params object[] args)
        {
            _allNodes.TryAdd(node.Id, node);
            
            if (args is { Length: < 1 })
            {
                Debug.LogError("传入参数数量错误，无法刷新UniTaskNode!");
                return;
            }

            Func<CancellationToken, UniTask> task = null;
            CancellationTokenSource cancelTokenSrc = null;
            
            if (args is { Length: >= 1 })
            {
                task  = args[0] as Func<CancellationToken, UniTask>;
            }
            
            if (args is { Length: >= 2 })
            {
                cancelTokenSrc = args[1] as CancellationTokenSource;
            }

            node.TaskFn = task;
            node._cancelTokenSrc = cancelTokenSrc;
        }

        private static void OnRelease(UniTaskNode node)
        {
            _allNodes.Remove(node.Id);

            node.TaskFn = null;
            node.IsDone = false;
            node._cancelTokenSrc = null;
        }
        
        private static void OnDestroy(UniTaskNode node)
        {
        }
        
        private static ObjectPool<UniTaskNode> _pool;
    }
}