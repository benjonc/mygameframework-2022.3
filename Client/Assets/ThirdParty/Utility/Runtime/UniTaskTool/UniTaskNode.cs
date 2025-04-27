using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace MyUtility.UniTaskTool
{
    /// <summary>
    /// 普通异步任务节点
    /// </summary>
    public class UniTaskNode
    {
        public static UniTaskNode CreateTask(Func<CancellationToken, UniTask> task, CancellationTokenSource cancellationTokenSource = default)
        {
            _id += 1;
            var taskNode = new UniTaskNode(_id, task, cancellationTokenSource);
            _allNodes.TryAdd(_id, taskNode);
            return taskNode;
        }

        public static async UniTask DoTask(Func<CancellationToken, UniTask> task, CancellationTokenSource cancellationTokenSource = default)
        {
            _id += 1;
            var taskNode = new UniTaskNode(_id, task, cancellationTokenSource);
            _allNodes.TryAdd(_id, taskNode);

            await taskNode.DoTask();
        }
        
        public static UniTaskNode DoVoidTask(Func<CancellationToken, UniTask> task, CancellationTokenSource cancellationTokenSource = default)
        {
            _id += 1;
            var taskNode = new UniTaskNode(_id, task, cancellationTokenSource);
            _allNodes.TryAdd(_id, taskNode);

            taskNode.DoVoid();
            return taskNode;
        }
        
        
        public int Id { get; }
        public bool IsDone { get; private set; }
        public Func<CancellationToken, UniTask> TaskFn { get; }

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
                if(_allNodes.ContainsKey(Id)) _allNodes.Remove(Id);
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
        }
        private static int _id;
        private static Dictionary<int, UniTaskNode> _allNodes;
    }
}