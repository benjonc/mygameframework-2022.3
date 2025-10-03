using System.Collections.Generic;

namespace MyUtility.FSM
{
    public interface IStateMachine
    {
        IState CurState { get; }
        IContext Context { get; }
        IState DefaultState { get; }
        void AddState(IState state, bool isDefault = false);
        void RemoveState(IState state);
        void SetCurState(IState state);
        void ChangeState(IState newState);
        IState GetStateWithTag(string tag);
        IState GetStateWithName(string name);
        Dictionary<string, IState> States { get; }
    }
}
