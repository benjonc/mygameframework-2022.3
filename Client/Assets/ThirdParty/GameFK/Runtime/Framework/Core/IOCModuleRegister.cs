using Autofac;
using GameFK.Event;
using MyGameFK.Audio;
using MyGameFK.DB;
using MyGameFK.Location;
using MyGameFK.Network;
using MyGameFK.Res;
using MyGameFK.Scene;
using MyGameFK.UI;

namespace MyGameFK.Core
{
    public class IOCModuleRegister
    {
        public void RegisterAllModules()
        {
            var builder = new ContainerBuilder();
            
            RegisterAllModules(builder);

            _scope = builder.Build();
        }

        public T Get<T>() where T : class, IModule
        {
            return _scope.Resolve<T>();
        }
        
        private void RegisterAllModules(ContainerBuilder builder)
        {
            builder.RegisterType<AudioManager>().AsSelf().As<IAudioManager>().As<IModule>().As<BaseModule>().SingleInstance();
            builder.RegisterType<ResManager>().AsSelf().As<IResManager>().As<IModule>().As<BaseModule>().SingleInstance();
            builder.RegisterType<SceneManager>().AsSelf().As<ISceneManager>().As<IModule>().As<BaseModule>().SingleInstance();
            builder.RegisterType<UIManager>().AsSelf().As<IUIManager>().As<IModule>().As<BaseModule>().SingleInstance();
            builder.RegisterType<LocationManager>().AsSelf().As<ILocationManager>().As<IModule>().As<BaseModule>().SingleInstance();
            builder.RegisterType<RealmDBManager>().AsSelf().As<IRealmDBManager>().As<IModule>().As<BaseModule>().SingleInstance();
            builder.RegisterType<EventManager>().AsSelf().As<IEventManager>().As<IModule>().As<BaseModule>().SingleInstance();
            builder.RegisterType<NetworkManager>().AsSelf().As<INetManager>().As<IModule>().As<BaseModule>().SingleInstance();
        }
        
        private ILifetimeScope _scope;
    }
}