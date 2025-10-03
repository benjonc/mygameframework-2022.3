using MyUtility.Singleton;
using UnityEngine;

namespace Manager
{
    public class AppManager : BaseSingleton<AppManager>
    {
        public float TimeScale { get; set; } = 1;
        public float TimeDelta
        {
            get
            {
                var delta = Time.deltaTime;
                delta *= TimeScale;
                return delta;
            }
        }

        public void CreateAllModules()
        {
        }

        protected override void OnInit()
        {
            
        }

        protected override void OnDispose()
        {
        }
    }
}