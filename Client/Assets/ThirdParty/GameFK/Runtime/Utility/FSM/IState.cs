using System.Collections.Generic;

namespace MyUtility.FSM
{
    public interface IState
    {
        float Timer { get; }
        string Name { get; }
        string Tag { get; set; }
        void Enter(IState prev);
        void Exit(IState next);
        void Update(float deltaTime);
        List<ITransition> Transitions { get; }
        void AddTransition(ITransition transition);
        IStateMachine Parent { get; }
        void SetStateMachine(IStateMachine stateMachine);
    }
}
