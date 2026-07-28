using System;
using VContainer.Unity;

namespace MirrorHelloMessage
{
    public sealed class ClientSetup : IInitializable, IDisposable
    {
        private readonly SubscriptionUI _subscriptionUI;
        private readonly ClientMessageSubscriptions _messageSubscriptions;
        private readonly NetworkState _networkState;

        public ClientSetup(
            SubscriptionUI subscriptionUI,
            ClientMessageSubscriptions messageSubscriptions,
            NetworkState networkState
            )
        {
            _subscriptionUI = subscriptionUI;
            _messageSubscriptions = messageSubscriptions;
            _networkState = networkState;
        }

        public void Initialize()
        {
            if (!_networkState.HasFlag(NetworkState.Client))
                return;
            
            _subscriptionUI.SetSubscribedToMessages(_messageSubscriptions.IsSubscribedToHelloMessage);
            _subscriptionUI.SetButtonVisible(true);
            _subscriptionUI.SubscribeButton
                .onClick.AddListener(ToggleHelloMessagesSubscription);
        }

        private void ToggleHelloMessagesSubscription() => 
            _messageSubscriptions.IsSubscribedToHelloMessage = !_messageSubscriptions.IsSubscribedToHelloMessage;

        public void Dispose()
        {
            if (!_networkState.HasFlag(NetworkState.Client))
                return;
            
            _subscriptionUI.SetButtonVisible(false);
            _subscriptionUI.SubscribeButton
                .onClick.RemoveListener(ToggleHelloMessagesSubscription);

            _messageSubscriptions.IsSubscribedToHelloMessage = false;
        }
    }
}