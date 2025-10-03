using MyUtility.Pool;
using UnityEngine;

namespace MyUtility.Event
{
    /// <summary>
    /// 事件委托
    /// </summary>
    /// <param name="args"></param>
    public delegate void EventAction(IEventMessage msg);


    /// <summary>
    /// 事件节点
    /// </summary>
    internal class EventNode
    {
        public static EventNode GetEventNode(string name)
        {
            if (_pool == null)
            {
                Debug.Log("Event Node Pool is null!");
                return null;
            }

            var node = _pool.GetObject(name);
            return node;
        }

        public static void Release(EventNode node)
        {
            _pool.Recycle(node);
        }

        /// <summary>
        /// 事件名
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// 添加事件
        /// </summary>
        /// <param name="name"></param>
        /// <param name="action"></param>
        public void AddEvent(EventAction action)
        {
            if (action == null) return;

            _action += action;
        }

        /// <summary>
        /// 移除事件
        /// </summary>
        /// <param name="action"></param>
        /// <returns> [true 此事件下无注册函数了] [false 此事件下还有注册函数] </returns>
        public bool RemoveEvent(EventAction action)
        {
            if (action == null) return false;

            var actionList = _action.GetInvocationList();
            if (actionList == null || actionList.Length == 0) return true;

            var len = actionList.Length;
            foreach (var a in actionList)
            {
                if ((EventAction)a == action)
                {
                    len -= 1;
                    _action -= action;
                    break;
                }
            }

            return len == 0;
        }

        /// <summary>
        /// 执行事件
        /// </summary>
        /// <param name="msg"></param>
        public void DoEvent(IEventMessage msg)
        {
            if (_action == null)
            {
                Debug.Log("Event doesn't register!");
                return;
            }
            
            _action(msg);
        }

        /// <summary>
        /// 清理事件
        /// </summary>
        public void Clear()
        {
            _action = null;
        }

        private EventNode(string name)
        {
            _name = name;
        }

        private string _name;
        private event EventAction _action;
        private const string EVENTNODE = "EventNode";


        #region pool
        private static EventNode Create(params object[] args)
        {
            var name = (string)args[0];
            var node = new EventNode(name);
            return node;
        }

        private static void OnActive(EventNode node, params object[] args)
        {
            
        }

        private static void ReleaseNode(EventNode node)
        {
            node?.Clear();
        }

        static EventNode()
        {
            _pool = ObjectPool<EventNode>.GetPool("EventNode_Pool", Create, OnActive, ReleaseNode, null);
        }


        private static readonly ObjectPool<EventNode> _pool;
        #endregion
    }
}


