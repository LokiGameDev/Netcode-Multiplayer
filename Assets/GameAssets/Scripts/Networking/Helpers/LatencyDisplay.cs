using UnityEngine;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine.UI;

public class LatencyDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text latencyText;
    [SerializeField] private Image wifiSprite;
    [SerializeField] private float updateInterval = 0.5f;
    [SerializeField] private Color goodLatencyColor;
    [SerializeField] private Color badLatencyColor;
    [SerializeField] private Sprite goodLatencySprite;
    [SerializeField] private Sprite badLatencySprite;

    private UnityTransport transport;
    private float timer;

    private void Start()
    {
        transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

        if(NetworkManager.Singleton.IsHost)
        {
            latencyText.text = "";
            wifiSprite.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if(NetworkManager.Singleton.IsHost) return;

        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsConnectedClient)
        {
            latencyText.text = "-- ms";
            return;
        }

        timer += Time.deltaTime;

        if (timer < updateInterval)
            return;

        timer = 0f;

        ulong rtt = transport.GetCurrentRtt(NetworkManager.ServerClientId);

        latencyText.text = $"{rtt} ms";

        if(rtt < 600){
            latencyText.color = goodLatencyColor;
            wifiSprite.sprite = goodLatencySprite;
        }
        else{
            latencyText.color = badLatencyColor;
            wifiSprite.sprite = badLatencySprite;
        }
    }
}
