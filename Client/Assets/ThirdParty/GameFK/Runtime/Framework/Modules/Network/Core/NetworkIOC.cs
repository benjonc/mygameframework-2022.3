using Autofac;
using MyUtility.IOC;

namespace MyGameFK.Network
{

    public class NetworkIOC : IOCContainerBase
    {
        protected override void RegisterAll(ContainerBuilder builder)
        {
            builder.RegisterType<MyTcpClient>().As<INetClient>().UsingConstructor(typeof(ICodec))
                .WithParameter(new TypedParameter(typeof(ICodec), Get<NetCodec>()));

            builder.RegisterType<LocalStorgeClient>().As<INetClient>();
            builder.RegisterType<NetCodec>().As<ICodec>();
        }
    }
}