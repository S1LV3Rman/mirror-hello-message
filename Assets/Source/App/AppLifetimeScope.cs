using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace MirrorHelloMessage
{
    public sealed class AppLifetimeScope : LifetimeScope
    {
        [SerializeField] private SubscriptionUI _subscriptionUI;
        [SerializeField] private AppNetworkManager _networkManager;
        [SerializeField] private NetworkLifetimeScope _networkLifetimeScope;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(_subscriptionUI);
            builder.RegisterInstance(_networkManager);
            builder.RegisterInstance(_networkLifetimeScope);

            builder.RegisterEntryPoint<AppSetup>();
        }
    }
}