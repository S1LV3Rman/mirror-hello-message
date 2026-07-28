using UnityEngine;
using VContainer.Unity;

namespace MirrorHelloMessage
{
    public sealed class AppSetup : IInitializable
    {
        private readonly SubscriptionUI _subscriptionUI;
        private readonly AppNetworkManager _networkManager;
        private readonly NetworkLifetimeScope _networkLifetimePrefab;

        private NetworkLifetimeScope _networkLifetimeScope;

        public AppSetup(
            SubscriptionUI subscriptionUI,
            AppNetworkManager networkManager,
            NetworkLifetimeScope networkLifetimePrefab
            )
        {
            _subscriptionUI = subscriptionUI;
            _networkManager = networkManager;
            _networkLifetimePrefab = networkLifetimePrefab;
        }

        public void Initialize()
        {
            _subscriptionUI.SetButtonVisible(false);
            
            _networkManager.OnOnline += BuildNetworkLifetime;
            _networkManager.OnOffline += DisposeNetworkLifetime;
        }

        private void BuildNetworkLifetime(NetworkState networkState)
        {
            _networkLifetimeScope = Object.Instantiate(_networkLifetimePrefab);
            
            _networkLifetimeScope.StartupNetworkState = networkState;
            _networkLifetimeScope.Build();
        }

        private void DisposeNetworkLifetime()
        {
            _networkLifetimeScope.Dispose();
            Object.Destroy(_networkLifetimeScope);
            _networkLifetimeScope = null;
        }
    }
}