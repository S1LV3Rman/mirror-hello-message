using UnityEngine;

namespace MirrorHelloMessage
{
    public sealed class ClientMessagesReceiver
    {
        public void OnHelloMessage(HelloMessage message)
        {
            Debug.Log(message.Text);
        }
    }
}