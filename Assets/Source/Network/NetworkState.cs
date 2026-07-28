using System;

namespace MirrorHelloMessage
{
    [Flags]
    public enum NetworkState
    {
        Offline = 0,
        Client = 1 << 0,
        Server = 1 << 1,
        Host = Client | Server,
    }
}