namespace MyUtility.FSM
{
    public interface ITransition
    {
        string Name { get; }
        IState FromState { get; }
        IState ToState { get; }
        void Init();
        bool OnCheck();
        bool OnCompleteCallBack();
    }
}
