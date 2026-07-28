using Mirror;

namespace MirrorHelloMessage
{
    public struct SubscriptionChangedMessage : NetworkMessage
    {
        public bool IsSubscribed;
    }
}