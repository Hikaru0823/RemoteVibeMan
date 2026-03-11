using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Photon;

public class PhotonConnectionManager : Photon.MonoBehaviour
{      
    //故意的に接続を切った際はダイアログを表示させない。
    public bool isSelfDisconnect = false;
    void OnDisconnectedFromPhoton()
    {
        if(isSelfDisconnect)
            return;
        FindObjectOfType<OKDialog>().OpenDialog("サーバーとの接続が切れました", OnClickOKButton);
    }

    private void OnClickOKButton()
    {
        TitleManager.JoinedLobby = false;
        SceneManager.LoadScene("TitleScene");
    }
}
