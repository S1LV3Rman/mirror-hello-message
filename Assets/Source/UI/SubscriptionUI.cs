using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MirrorHelloMessage
{
    public sealed class SubscriptionUI : MonoBehaviour
    {
        [field: SerializeField] public Button SubscribeButton;
        [SerializeField] private TMP_Text _subscribeText;

        public void SetButtonVisible(bool isVisible)
        {
            SubscribeButton.gameObject.SetActive(isVisible);
        }
        
        public void SetSubscribedToMessages(bool isSubscribed)
        {
            _subscribeText.SetText(isSubscribed
                ? "Unsubscribe from Hello Messages"
                : "Subscribe to Hello Messages");
        }
    }
}