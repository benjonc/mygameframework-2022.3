using System;
using System.Threading.Tasks;
using Autofac;
using Autofac.Core;

namespace MyUtility.IOC
{
    public abstract class IOCContainerBase : IDisposable, IAsyncDisposable
    {
        public void Init()
        {
            var builder = new ContainerBuilder();
            RegisterAll(builder);
            _scope = builder.Build();
        }
        
        public T Get<T>() where T : class
        {
            return _scope.Resolve<T>();
        }
        
        public void Dispose()
        {
            _scope?.Dispose();
        }

        public async ValueTask DisposeAsync()
        {
            if (_scope == null) return;
            await _scope.DisposeAsync();
        }
        
        protected abstract void RegisterAll(ContainerBuilder builder);
     
        private ILifetimeScope _scope;

        
    }
}