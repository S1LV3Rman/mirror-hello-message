using VContainer;
using VContainer.Unity;

namespace MirrorHelloMessage
{
    public sealed class NetworkLifetimeScope : LifetimeScope
    {
        public NetworkState StartupNetworkState { get; set; }
        
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(StartupNetworkState);
            
            builder.Register<ClientMessageSubscriptions>(Lifetime.Singleton);
            builder.Register<ClientMessagesReceiver>(Lifetime.Singleton);
            builder.Register<ClientMessagesSender>(Lifetime.Singleton);
            
            builder.RegisterEntryPoint<ClientSetup>();
            
            builder.Register<ServerMessagesSubscriptions>(Lifetime.Singleton);
            builder.Register<ServerMessagesReceiver>(Lifetime.Singleton);
            builder.Register<ServerMessagesSender>(Lifetime.Singleton);
            
            builder.RegisterEntryPoint<ServerSetup>();
        }
    }
}