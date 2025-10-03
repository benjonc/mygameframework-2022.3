using Cysharp.Threading.Tasks;
using MyGameFK.Core;
using MyUtility.Event;

namespace GameFK.Event
{
    public class EventManager : BaseModule, IEventManager 
    {
        public EventManager()
        {
            _eventCtrl = new EventController("EventManager");
        }
        
        #region module
        public override async UniTask OnCreate()
        {
            await UniTask.Yield();
        }

        public override void OnUpdate()
        {
        }

        public override void OnExit()
        {
        }

        public override void OnEditorGUI()
        {
        }
        #endregion
        
        public void AddEvent(string eventName, EventAction action)
        {
            _eventCtrl.AddEvent(eventName, action);
        }

        public void RemoveEvent(string eventName, EventAction action)
        {
            _eventCtrl.RemoveEvent(eventName, action);
        }

        public void SendEvent(string eventName, IEventMessage msg)
        {
            _eventCtrl.SendEvent(eventName, msg);
        }

        public void ClearEvent(string eventName)
        {
            _eventCtrl.ClearEvent(eventName);
        }

        public void ClearAll()
        {
            _eventCtrl.ClearAll();
        }

        private EventController _eventCtrl;

    }
}