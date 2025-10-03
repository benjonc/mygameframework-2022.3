using System.Collections.Generic;
using UnityEngine;

namespace MyUtility.FSM
{
    public abstract class BaseFsmState : IState
    {
        public string Name => _name;

        public string Tag
        {
            get => _tag;
            set => _tag = value;
        }
        public float Timer => _timer;
        public IStateMachine Parent => _parent;
        public List<ITransition> Transitions => _transitions;

        public IState PreState => _preState;
        public IState NextState => _nextState;

        public BaseFsmState(string name)
        {
            _name = name;
            _transitions = new List<ITransition>();
        }

        /// <summary>
        /// 添加状态转换
        /// </summary>
        /// <param name="transition"></param>
        public void AddTransition(ITransition transition)
        {
            if (!_transitions.Contains(transition))
            {
                _transitions.Add(transition);
                transition.Init();
            }
            else
            {
                // log warining : 该转换已经存在
            }

        }

        /// <summary>
        /// 进入本状态
        /// </summary>
        /// <param name="prev"></param>
        public void Enter(IState prev)
        {
            _timer = 0;
            _index = 0;
            _isWork = true;
            _preState = prev;
            _nextState = null;
            OnEnter(prev);
        }

        /// <summary>
        /// 离开本状态
        /// </summary>
        /// <param name="next"></param>
        public void Exit(IState next)
        {
            OnExit(next);
            
            _timer = 0;
            _index = 0;
            _isWork = false;
            _preState = null;
            _nextState = next;
        }

        /// <summary>
        /// 每帧执行
        /// </summary>
        /// <param name="deltaTime"></param>
        public void Update(float deltaTime)
        {
            if (!_isWork) return;

            _timer += deltaTime;

            if (_transitions.Count >= 1)
            {
                // 如果检测能够转换,则进入转换函数中
                if (_workingTransition != null && _workingTransition.OnCheck())
                {
                    // 如果转换完成
                    if (_workingTransition.OnCompleteCallBack())
                    {
                        Transition(_workingTransition);
                    }
                    return;
                }

                _index += 1;
                if (_index >= _transitions.Count) _index = 0;
                _workingTransition = _transitions[_index];
            }

            OnUpdate(deltaTime);
        }

        /// <summary>
        /// 设置本状态的父状态机
        /// </summary>
        /// <param name="stateMachine"></param>
        public void SetStateMachine(IStateMachine stateMachine)
        {
            _parent = stateMachine;
            OnPreInit();
            OnInit();
        }

        protected string _tag;
        protected string _name;
        protected float _timer;
        protected bool _isWork;
        protected int _index;
        protected IStateMachine _parent;
        protected List<ITransition> _transitions;
        protected ITransition _workingTransition;
        protected IState _preState;
        protected IState _nextState;

        /// <summary>
        /// 执行转换
        /// </summary>
        /// <param name="transition"></param>
        protected void Transition(ITransition transition)
        {
            Parent.CurState.Exit(transition.ToState);
            Parent.SetCurState(transition.ToState);
            Parent.CurState.Enter(transition.FromState);
            Debug.Log($"FSM:{transition.FromState.Name} -> {transition.ToState.Name}");

            OnTransition(transition);
        }

        protected virtual void OnPreInit(){}
        protected abstract void OnInit();
        protected abstract void OnEnter(IState prev);
        protected abstract void OnUpdate(float deltaTime);
        protected abstract void OnExit(IState next);
        protected abstract void OnTransition(ITransition transition);
    }
}
