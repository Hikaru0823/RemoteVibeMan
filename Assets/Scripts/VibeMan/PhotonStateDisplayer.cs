using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class PhotonStateDisplayer : Photon.MonoBehaviour
{
    private TextMeshProUGUI photonStateText;
    // Start is called before the first frame update
    void Start()
    {
        photonStateText = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        string connectedServerState = PhotonNetwork.connected ? "サーバーに接続されています。" : "サーバーに接続されていません。";
        photonStateText.text = connectedServerState;
    }
}
