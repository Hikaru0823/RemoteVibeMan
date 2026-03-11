using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;
using ExitGames.Demos.DemoAnimator;
using ExitGames.Client.Photon;

public class VibeManStates : MonoBehaviour, IPunCallbacks
{
    private Color ON_COLOR = new Color(1f, 1f, 1f);
    private Color OFF_COLOR = new Color(0.4f, 0.4f, 0.4f);
    private const int pin_startindex = 2;
    private const int pin_count = 8 + pin_startindex;

    [SerializeField]
    private PhotonView m_photonView;
    [SerializeField]
    private TMPro.TMP_Text mineStates;
    /*[SerializeField]
    private TMPro.TMP_Text WriteNumberText;*/
    [SerializeField]
    private GameObject vibeManBtn;
    [SerializeField]
    private GameObject vibeManBtn_Write8;
    [SerializeField]
    private LoadingScene loadingScene;

    public static string WriteNumber;
    public static bool vibeEnabled;

    private string s;
    //マスターかどうかを保存する変数
    public bool master_is_me { get; set; }
    //送信側か受信側かを判断するアイコン
    [SerializeField]
    private Sprite [] state_sprite;
    [SerializeField]
    private UnityEngine.UI.Image[] state_image;
    [SerializeField]
    private UnityEngine.UI.Image[] state_icons;
    //プレイヤーの人数を確認する
    [SerializeField]
    private TMPro.TextMeshProUGUI masterplayercount_tmp;
    [SerializeField]
    private TMPro.TextMeshProUGUI guestplayercount_tmp;

    //ルームの名前
    [SerializeField]
    private TMPro.TextMeshProUGUI roomname_tmp;
    //名前を表示するテキスト
    [SerializeField]
    private TMPro.TextMeshProUGUI name_tmp;

    //public bool panelsetting_flag { get; private set; }

    //HashTable
    private Dictionary<int, bool> playerid_masterflag_dic;

    //ログに使用
    [SerializeField]
    private GameObject loglist_content;
    [SerializeField]
    private GameObject loglist_prefab;
    private List<GameObject> loglists;
    [SerializeField]
    private Scrollbar loglist_scrollbar;
    [SerializeField]
    private ContentSizeFitter contentsizefitter;
    [SerializeField]
    private ScrollRect scrollrect;
    //public static string WriteMessage;
    private string WriteMessage;

    //動作中の状態と信号の種類を格納しておく
    private Dictionary<string, string> workingstate_dic;

    private OnlinePortPanelStates OPPS;

    [SerializeField]
    private Image panelsettingbutton_image;
    [SerializeField]
    private Image backbutton_image;
    [SerializeField]
    private Image exitbutton_image;
    [SerializeField]
    private Image logbutton_image;

    [SerializeField]
    private AudioSource _audiosource;
    //モードが切り替わるのを待つ
    [SerializeField]
    private GameObject modechange_wait_panel;


    // Start is called before the first frame update
    private void Awake()
    {
        playerid_masterflag_dic = new Dictionary<int, bool>();
        workingstate_dic = new Dictionary<string, string>();
        /*
        WriteNumber = "";
        s = "";
        if (PhotonNetwork.isMasterClient)
        {
            mineStates.text = "- Master -";
            vibeManBtn.SetActive(true);
        }
        else
        {
            mineStates.text = "- Client -";
            vibeManBtn.SetActive(false);
        }*/
    }
    void Start()
    {
        master_is_me = TitleManager.masterclient_flag;
        
        PhotonNetwork.isMessageQueueRunning = true;
        WriteNumber = "";
        s = "";

        PhotonNetwork.player.NickName = NameSet();
        name_tmp.text = PhotonNetwork.player.NickName;

        OPPS = FindObjectOfType<OnlinePortPanelStates>();

        if (master_is_me)
        {
            mineStates.text = "送信 (Master)";
            mineStates.color = new Color(255f / 255f, 126f / 255f, 49f / 255f);
            //vibeManBtn.SetActive(true);

            //vibeManBtn_Write8.SetActive(true);
            //状態を表すボタンの画像変更
            state_image[0].sprite = state_sprite[0];
            state_icons[0].color = ON_COLOR;
            state_icons[1].color = ON_COLOR;
            //状態を表すボタンの画像変更
            state_image[1].sprite = state_sprite[3];
            state_icons[2].color = OFF_COLOR;
            //master_is_me = true;
            StartCoroutine(WaitCor(true, 2f));


        }
        else
        {
            mineStates.text = "受信 (Client)";
            mineStates.color = new Color(168f / 255f, 77f / 255f, 23f / 255f);
            //vibeManBtn.SetActive(false);
            //vibeManBtn_Write8.SetActive(false);
            //状態を表すボタンの画像変更
            state_image[0].sprite = state_sprite[1];
            state_icons[0].color = OFF_COLOR;
            state_icons[1].color = OFF_COLOR;
            //状態を表すボタンの画像変更
            state_image[1].sprite = state_sprite[2];
            state_icons[2].color = ON_COLOR;

            //master_is_me = false;
            StartCoroutine(WaitCor(false,2f));

            Debug.Log("Client_Start");
        }

        m_photonView.RPC("PunRPC_PlayerFlagList_Clear", PhotonTargets.All);
        //PlayerListUpdate();

        //roomの名前
        if(PhotonNetwork.connected)
            roomname_tmp.text = PhotonNetwork.room.name;

        StartCoroutine(ModeChangeWait_Coroutine());
    }

    /// <summary>
    /// モードが切り替わるのを待つコルーチン
    /// </summary>
    /// <returns></returns>
    IEnumerator ModeChangeWait_Coroutine()
    {
        modechange_wait_panel.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        modechange_wait_panel.SetActive(false);
    }

    IEnumerator WaitCor(bool which, float waittime)
    {
        yield return new WaitForSeconds(waittime);

        foreach (var obj in OPPS.panel_objs)
        {
            //obj.GetComponentInChildren<Image>().raycastTarget = which;
            try
            {
                var oppm = obj.GetComponent<OnlinePortPanel_Manager>();
                oppm.this_btn.interactable = true;
                obj.GetComponentInChildren<Image>().raycastTarget = true;
                oppm.WorkTMP_Change(which);
                oppm.online_state_receve_flag = !which;
                oppm.lockImage.enabled = !which;
            }
            catch(System.NullReferenceException e)
            {
                obj.GetComponent<Mix_LocalPortPanel_Manager>().online_state_receve_flag = !which;
                Debug.Log(e);
            }
        }

    }

    #region<名前を設定する方法>
    private const string NAMEKEY = "PlayerName";
    private string NameSet()
    {
        string data = "";

        try
        {
            if (PlayerNameManager.NameList.Count != 0)
            {
                foreach (var k in PlayerNameManager.NameList)
                {
                    data = data + k;
                }
            }
            else
            {
                var name_list = new string[] { "Dog", "Cat", "Lion", "Mouse", "Rabbit", "Penguin", "Panda", "Hamster" };
                data = name_list[Random.Range(0, name_list.Length)] + GetLocalIPAddress();

                BayatGames.SaveGameFree.SaveGame.Save(NAMEKEY, data);
            }

            if (PlayerNameManager.NameList == null)
            {
                var name_list = new string[] { "Dog", "Cat", "Lion", "Mouse", "Rabbit", "Penguin", "Panda", "Hamster" };
                data = name_list[Random.Range(0, name_list.Length)] + GetLocalIPAddress();

                BayatGames.SaveGameFree.SaveGame.Save(NAMEKEY, data);
            }
        }
        catch (System.NullReferenceException e)
        {
            Debug.Log(e);
            var name_list = new string[] { "Dog", "Cat", "Lion", "Mouse", "Rabbit", "Penguin", "Panda", "Hamster" };
            data = name_list[Random.Range(0, name_list.Length)] + GetLocalIPAddress();

            BayatGames.SaveGameFree.SaveGame.Save(NAMEKEY, data);
        }

        return data;
    }

    public void PlayerListUpdate()
    {
        m_photonView.RPC("PunRPC_PlayerList_Recived", PhotonTargets.All, PhotonNetwork.player.ID, master_is_me);
    }

    [PunRPC]
    public void PunRPC_PlayerList_Recived(int id, bool master)
    {
        var manager = FindObjectOfType<PlayerListManager>();
        manager.UpdatePlayerList(PhotonNetwork.playerList);
        manager.SetFlags(id, master);
    }

    #region    <<ここにローカルIP取得メソッドがあります>>
    public string GetLocalIPAddress()
    {
        var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                string[] last_ip = ip.ToString().Split('.');

                return last_ip[(last_ip.Length - 1)].ToString();
            }
        }

        throw new System.Exception("No network adapters with an IPv4 address in the system!");
    }
    #endregion
    #endregion

    int m = 0, g = 0;
    [PunRPC]
    public void PunRPC_PlayerFlagList_Clear()
    {
        playerid_masterflag_dic.Clear();

        m_photonView.RPC("PunRPC_PlayerFlagList_Send", PhotonTargets.All);
        m_photonView.RPC("PunRPC_PlayerList_Recived", PhotonTargets.All, PhotonNetwork.player.ID, master_is_me);
    }

    [PunRPC]
    public void PunRPC_PlayerFlagList_Send()
    {
        m_photonView.RPC("PunRPC_PlayerFlagList_Recived", PhotonTargets.All, PhotonNetwork.player.ID, master_is_me);
    }

    /// <summary>
    /// プレイヤーが受け手なのか送りてなのかを配列に格納する。
    /// </summary>
    /// <param name="id"></param>
    /// <param name="master"></param>
    [PunRPC]
    public void PunRPC_PlayerFlagList_Recived(int id, bool master)
    {
        Debug.Log("PunRPC_PlayerFlagList_Recived");
        m = 0;
        g = 0;

        if (!playerid_masterflag_dic.ContainsKey(id))
            playerid_masterflag_dic.Add(id,master);


        foreach (var p in playerid_masterflag_dic)
        {
            if (p.Value)
            {
                //送信側
                m += 1;
            }
            else
            {
                //受信側
                g += 1;
            }
        }
        masterplayercount_tmp.text = m.ToString("F0");
        guestplayercount_tmp.text = g.ToString("F0");


    }



    // Update is called once per frame
    void Update()
    {
        //WriteNumberText.text = WriteNumber;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.T))
        {
            Escape_Button();
        }

        //BGMの切り替え
        if (Input.GetKeyDown(KeyCode.B))
        {
            StartCoroutine(BGM_SE_MuteManagement.MuteStateChange());
            Debug.Log("AudioSetting_Canvas.MixerChange()");
        }
        //
        if (Input.GetKeyDown(KeyCode.G))
        {
            FindObjectOfType<GazeLinkLine_Create>().gazeLinkLineBoolReset();
        }

        // 背景透明化
        if (Input.GetKeyDown(KeyCode.O))
        {
            FindObjectOfType<TransParencyController>().ChengeTransparencyState();
        }

    }

    public void Escape_Button()
    {
        StartCoroutine(OPPS.SceneMove_Judge("escape"));
    }

    public void Exit_Button()
    {
        StartCoroutine(OPPS.SceneMove_Judge("exit"));
    }


    /// <summary>
    /// VibeBtnを押したときに、WriteNumberが更新される。それにより値の送信と変更が行われる。
    /// </summary>
    /// <param name="stream"></param>
    /// <param name="info"></param>
    void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        /*
        if (stream.isWriting)
        {
            //stream.SendNext(WriteNumber);
            Debug.Log("Writing.");
        }
        else
        {
            //WriteNumber = (string)stream.ReceiveNext();
            Debug.Log("Receiving.");
        }
        */
    }
    [PunRPC]
    void ResetWriteNumber()
    {
        WriteNumber = "";
    }

    public void OnPhotonPlayerDisconnected(PhotonPlayer otherPlayer)
    {
        FindObjectOfType<PlayerListManager>().DestroyNamePlate(otherPlayer.ID);
        Start();
    }
    
    void OnPhotonPlayerConnected(PhotonPlayer otherPlayer)
    {
        /*
         * //入室時にマスター権を浄土
        if(PhotonNetwork.isMasterClient)
        {
            if(vibeEnabled)
            {
                PhotonNetwork.SetMasterClient(otherPlayer);
            }
        }
        */
        Start();
    }

    //マスターとクライアントの入れ替えを行うメソッド
    public void MasterAccount_Swich(bool isMaster)
    {
        if(master_is_me == isMaster)
            return;
        FindObjectOfType<OnlineMouseMoveInputManager>().ResetMouseMoveParam();
        if (!isMaster)
        {
            //マスターの場合
            //プレイヤーのリストを取得
            List<PhotonPlayer> players = new List<PhotonPlayer>();
            try
            {
                //自分以外のアカウントを配列へ格納
                foreach (var player in PhotonNetwork.playerList)
                {
                    if (player != PhotonNetwork.player)
                    {
                        players.Add(player);
                    }
                }
            }
            finally
            {
                foreach (var player in players)
                {
                    Debug.Log("player_ID" + player.ID);
                }
            }

            //アカウント移行先が一つのみ
            if (players.Count == 1)
            {
                if (master_is_me)
                {
                    //if (vibeEnabled)                  
                    //マスター権利移行
                    //PhotonNetwork.SetMasterClient(players[0]);

                    TitleManager.masterclient_flag = false;
                    Start();
                    m_photonView.RPC("PunRPC_PlayerFlagList_Clear", PhotonTargets.All);

                }
            }
            else//移行先が一つ以上
            {
                if (master_is_me)
                {
                    //if (vibeEnabled)                    
                    //ランダムにマスター権利移行
                    //PhotonNetwork.SetMasterClient(players[Random.Range(0,players.Count)]);

                    TitleManager.masterclient_flag = false;
                    Start();
                    m_photonView.RPC("PunRPC_PlayerFlagList_Clear", PhotonTargets.All);
                }
            }
        }
        else
        {
            //クライアントの場合
            //マスターに権限の意向を申請する
            //PhotonNetwork.SetMasterClient(PhotonNetwork.player);

            //master_is_me = true;
            TitleManager.masterclient_flag = true;
            Start();
            m_photonView.RPC("PunRPC_PlayerFlagList_Clear", PhotonTargets.All);
        }

    }
    
    public void PunRPC_VibeWrite_Send(string message, string name , string work , string time, string pin, string nowTime)
    {
        //自分以外にしないと、自分のピンも光る
        m_photonView.RPC("PunRPC_VibeWrite_Recive", PhotonTargets.All , message, pin,work,time, PhotonNetwork.player.ID);
        //ログに表示
        m_photonView.RPC("PunRPC_WriteMessages", PhotonTargets.All, time, name, pin ,work, nowTime, PhotonNetwork.player.ID);
    }

    //バイブマンに書き込むとこ
    [PunRPC]
    public void PunRPC_VibeWrite_Recive(string message, string pin, string work,string time, int playerid)
    {
        //受信側である場合のみでもない
        Debug.Log("pin_number" + (int.Parse(pin) - pin_startindex).ToString());
        //クリック音を出す。
        _audiosource.PlayOneShot(_audiosource.clip);
#if !UNITY_WEBGL
        if (!workingstate_dic.ContainsKey(pin))
        {
            if (playerid == PhotonNetwork.player.ID)
            {
                //初め
                workingstate_dic.Add(pin, work);
                switch (work)
                {
                    case "ラッチ":
                        StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], false));
                        break;
                    case "ラッチ(点滅)":
                        StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], false));
                        break;
                    case "タイマー":
                        StartCoroutine(Timer_WaitCorutine(float.Parse(time) / 1000f, this.gameObject));
                        workingstate_dic.Remove(pin);
                        break;
                    case "ワンショット":
                        StartCoroutine(Timer_WaitCorutine(float.Parse(time) / 1000f, this.gameObject));
                        workingstate_dic.Remove(pin);
                        break;
                    case "ロールオーバー":
                        StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], false));
                        break;
                }
            }
            else
            {
                //初め
                workingstate_dic.Add(pin, work);
                if (!master_is_me)
                {
                    switch (work)
                    {
                        case "ラッチ":
                            SerialManager.Write(message);
                            StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().RachOn_So_Wait(1.0f, 1.0f));
                            StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], false));
                            break;
                        case "ラッチ(点滅)":
                            StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().BlinkingOn_So_Wait(0.5f, 0.5f,true));
                            StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], false));
                            break;
                        case "タイマー":
                            SerialManager.Write(message);
                            StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().VibeOn_So_Wait(float.Parse(time) / 1000, 1.0f));
                            StartCoroutine(Timer_WaitCorutine(float.Parse(time) / 1000f, this.gameObject));
                            workingstate_dic.Remove(pin);
                            break;
                        case "ワンショット":
                            SerialManager.Write(message);
                            StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().VibeOn_So_Wait(float.Parse(time) / 1000, 1.0f));
                            StartCoroutine(Timer_WaitCorutine(float.Parse(time) / 1000f,this.gameObject));
                            workingstate_dic.Remove(pin);
                            break;
                        case "ロールオーバー":
                            SerialManager.Write(message);
                            StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().RachOn_So_Wait(1.0f, 1.0f));
                            StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], false));
                            break;
                    }
                }
                else
                {
                    switch (work)
                    {
                        // case "ラッチ":
                        //     StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().RachOn_So_Wait(1.0f, 1.0f));
                        //     StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], false));
                        //     break;
                        // case "ラッチ(点滅)":
                        //     StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().BlinkingOn_So_Wait(0.5f, 0.5f, true));
                        //     StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], false));
                        //     break;
                        // case "タイマー":
                        //     StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().VibeOn_So_Wait(float.Parse(time) / 1000, 1.0f));
                        //     StartCoroutine(Timer_WaitCorutine(float.Parse(time) / 1000f, this.gameObject));
                        //     workingstate_dic.Remove(pin);
                        //     break;
                        // case "ワンショット":
                        //     StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().VibeOn_So_Wait(float.Parse(time) / 1000, 1.0f));
                        //     StartCoroutine(Timer_WaitCorutine(float.Parse(time) / 1000f, this.gameObject));
                        //     workingstate_dic.Remove(pin);
                        //     break;
                        // case "ロールオーバー":
                        //     StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().RachOn_So_Wait(1.0f, 1.0f));
                        //     StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], false));
                        //     break;
                    }
                }
            }
        }
        else
        {
            if (playerid == PhotonNetwork.player.ID)
            {
                if (workingstate_dic[pin] == work)
                {
                    switch (work)
                    {
                        case "ラッチ":
                            StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], true));
                            break;
                        case "ラッチ(点滅)":
                            StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], true));
                            break;
                        case "タイマー":
                            break;
                        case "ワンショット":
                            break;
                        case "ロールオーバー":
                            StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], true));
                            break;
                    }
                }
            }
            else
            {
                if (workingstate_dic[pin] == work)
                {
                    //既に存在する
                    switch (work)
                    {
                        case "ラッチ":
                            SerialManager.Write(message);
                            StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().RachOn_So_Wait(1.0f, 1.0f));
                            StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], true));
                            break;
                        case "ラッチ(点滅)":
                            //SerialManager.Write(message);
                            StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().BlinkingOn_So_Wait(0.5f, 0.5f, true));
                            StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], true));
                            break;
                        case "タイマー":
                            //書き込まない
                            break;
                        case "ワンショット":
                            break;
                        case "ロールオーバー":
                            SerialManager.Write(message);
                            StartCoroutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex].GetComponent<OnlinePortPanel_Manager>().RachOn_So_Wait(1.0f, 1.0f));
                            StartCoroutine(Ratch_WaitCorutine(OPPS.panel_objs[int.Parse(pin) - pin_startindex], true));
                            break;
                    }
                }
                else
                {
                    //動かし方が別
                    //書き込まない
                }
            }

            workingstate_dic.Remove(pin);
        }
        #endif
    }

    #region<ログの表示>
    private const string brank = ":";
    private const string next = "\n";
    /// <summary>
    /// マスターのバイブマンへ書き込む処理
    /// </summary>
    /// <param name="number">第１引数</param>
    /// <param name="time">第2引数[ms]</param>
    [PunRPC]
    public void PunRPC_WriteMessages(string time, string name, string pin, string work, string nowTime, int playerID)
    {
        Debug.Log(pin);
        //タイマの指定が0秒の時は、"7"を出力する。一方、タイマの指定時間がある場合は、"8,時間"を出力する。
        if (work == "ラッチ")
        {
            //var write_num = "7";
            string number = "7";
            WriteMessage = number + brank + pin + next;
            //WriteMessage = number + brank + "(pin:" + pin + ")";
        }
        else
        {
            //var write_num = "8";
            string number = "8";
            WriteMessage = number + brank + pin + brank + time + next;
            //WriteMessage = number + brank + time + brank + pin;
            //WriteMessage = number + brank + time + "(pin:" + pin + ")";
        }
        //ログに表示
        WhoIsSendMessage(name, pin, work, time, nowTime, playerID);
        //SaveCorutine(float.Parse(time), pin);
    }
    private List<string> labelset = new List<string>(5) { "ラッチ", "ラッチ(点滅)", "タイマー", "ワンショット", "ロールオーバー"};
    private List<string> currentLabelset = new List<string>(5) { "Latch", "Latch.w", "Timer", "Shot", "R.O."};
    private void WhoIsSendMessage(string name, string pin, string work, string time, string nowTime, int playerID)
    {
        if (loglists == null)
        {
            loglists = new List<GameObject>();
        }
        var obj = Instantiate(loglist_prefab);
        if(playerID == PhotonNetwork.player.ID)
            obj.GetComponent<Image>().color = Color.green;
        string[] formats = new string[5];
        formats[0]= string.Format("{0,-8}", nowTime);
        formats[1] = string.Format("{0,-8}", name);  
        formats[2] = string.Format("{0,-4}", currentLabelset[labelset.IndexOf(work)]);
        formats[3] = "";
        if (work == "タイマー")
            formats[3] = string.Format("{0,-4}", time);
        formats[4] = string.Format("{0,-8}", int.Parse(pin) - 1);

        for(int i = 0; i < formats.Length; i++)
            obj.GetComponentsInChildren<TMPro.TextMeshProUGUI>()[i].text = formats[i];
        //obj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = format + "  " + format2 + "  " + format3;
        //obj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = name + "  " + labelset[int.Parse(pin) - pin_startindex] + "  " + time;
        //obj.GetComponent<Image>().color = colors[int.Parse(pin) - pin_startindex];
        obj.transform.SetParent(loglist_content.transform, false);
        loglists.Add(obj);

        //常に最新のものを表示
        //contentsizefitter.SetLayoutVertical();
        //scrollrect.verticalNormalizedPosition = 0;
        //常に最新のものを表示
        StartCoroutine(enumerator());

        Debug.Log("SendPersonName : " + name);
        Debug.Log("SendMessage : " + WriteMessage);
    }
    
    private IEnumerator enumerator()
    {
        yield return new WaitForSeconds(0.1f);
        loglist_scrollbar.value = 0.00f;
    }
    #endregion

    private const string cooltime_flag_string = "coolime_flag";
    public static bool VibeManSceneOnline_TimerFlag = false;
    /// <summary>
    /// タイマー起動時に、自分とほかのパネルを押せないようにする
    /// </summary>
    /// <param name="waittime"></param>
    /// <returns></returns>
    public IEnumerator Timer_WaitCorutine(float waittime, GameObject hit_obj)
    {
        VibeManSceneOnline_TimerFlag = true;
        foreach (var obj in OPPS.panel_objs)
        {
            //if (obj != hit_obj)
            obj.GetComponentInChildren<Image>().raycastTarget = false;
        }
        panelsettingbutton_image.raycastTarget = false;
        backbutton_image.raycastTarget = false;
        exitbutton_image.raycastTarget = false;
        OPPS.userassistant_image.enabled = true;
        backbutton_image.color = OFF_COLOR;
        exitbutton_image.color = OFF_COLOR;
        yield return new WaitForSeconds(waittime);
        if (master_is_me)
        {
            //連続再生なしの場合
            if (!BayatGames.SaveGameFree.SaveGame.Load<bool>(cooltime_flag_string, false))
            {
                foreach (var obj in OPPS.panel_objs)
                {
                        obj.GetComponentInChildren<Image>().raycastTarget = true;
                        obj.GetComponent<ButtonMouseOver>().timer_flag = true;
                }
            }
            else
            {
                foreach (var obj in OPPS.panel_objs)
                {
                    obj.GetComponentInChildren<Image>().raycastTarget = true;
                }
            }
        }
        panelsettingbutton_image.raycastTarget = true;
        backbutton_image.raycastTarget = true;
        exitbutton_image.raycastTarget = true;
        OPPS.userassistant_image.enabled = false;
        backbutton_image.color = ON_COLOR;
        exitbutton_image.color = ON_COLOR;
        VibeManSceneOnline_TimerFlag = false;
    }

    /// <summary>
    /// ラッチ起動時に、ほかのパネルを押せないようにする
    /// </summary>
    /// <param name="waittime"></param>
    /// <returns></returns>
    public IEnumerator Ratch_WaitCorutine(GameObject _obj, bool which)
    {
        /*
        panelsettingbutton_image.raycastTarget = which;
        backbutton_image.raycastTarget = which;
        exitbutton_image.raycastTarget = which;
        OPPS.userassistant_image.enabled = !which;

        if (!which)
        {
            backbutton_image.color = OFF_COLOR;
            exitbutton_image.color = OFF_COLOR;
        }
        else
        {
            backbutton_image.color = ON_COLOR;
            exitbutton_image.color = ON_COLOR;
        }
        */
        if (master_is_me)
        {
            //送信側
            foreach (var obj in OPPS.panel_objs)
            {
                if (obj != _obj)
                {
                    //ラッチ以外の動作なら使用させない
                    try
                    {
                        int a = obj.GetComponent<OnlinePortPanel_Manager>().work_select_prop;
                        if (a != 1 && a!= 2 && a != 3)
                            obj.GetComponent<Button>().interactable = false;//obj.GetComponentInChildren<Image>().raycastTarget = which;
                    }
                    catch(System.Exception e)
                    {
                        Debug.Log(e);
                        //if (obj.GetComponent<Mix_LocalPortPanel_Manager>().work_dropdown.value != 1)
                        int a = obj.GetComponent<Mix_LocalPortPanel_Manager>().work_dropdown.value;
                        if (a != 0 && a != 1 && a != 2)
                            obj.GetComponent<Button>().interactable = false;//obj.GetComponentInChildren<Image>().raycastTarget = which;
                    }
                }               
            }
        }
        else
        {
            //受信側
            foreach (var obj in OPPS.panel_objs)
            {

                obj.GetComponentInChildren<Image>().raycastTarget = false;
            }
        }
        yield return null;
    }

    //ちょい厄介な奴(ラッチ起動中でもタイマーも使えるようになれば用済み)
    public bool RatchButtonIS_Playing { get; private set; } = false;
    public IEnumerator CheckRachButtonIsPlaying(GameObject use_obj)
    {
        OPPS.userassistant_image.enabled = true;
        panelsettingbutton_image.raycastTarget = false;
        backbutton_image.raycastTarget = false;
        exitbutton_image.raycastTarget = false;
        backbutton_image.color = OFF_COLOR;
        exitbutton_image.color = OFF_COLOR;

        bool which = false;
        foreach (var obj in OPPS.panel_objs)
        {
            try
            {
                if (obj.GetComponent<OnlinePortPanel_Manager>().RatchButtonIS_Playing)
                {
                    which = true;
                    break;
                }
            }
            catch(System.Exception e)
            {
                
                if (obj.GetComponent<Mix_LocalPortPanel_Manager>().RatchButtonIS_Playing)
                {
                    which = true;
                    break;
                }
                Debug.Log(e);
            }
        }
        RatchButtonIS_Playing = which;
        Debug.Log("RatchButtonIS_Playing:" + RatchButtonIS_Playing);

        yield return null;
        if (!which)
        {
            foreach (var obj in OPPS.panel_objs)
            {
                if (obj != use_obj)
                {
                    var btn = obj.GetComponent<Button>();//var img = obj.GetComponentInChildren<Image>();
                    if (!btn.interactable)
                    {
                        btn.interactable = true;
                    }
                }
            }

            OPPS.userassistant_image.enabled = false;
            panelsettingbutton_image.raycastTarget = true;
            backbutton_image.raycastTarget = true;
            exitbutton_image.raycastTarget = true;
            backbutton_image.color = ON_COLOR;
            exitbutton_image.color = ON_COLOR;
        }


    }


    public void LogButton_OnClick()
    {
        if (logbutton_image.color == OFF_COLOR)
        {
            //ログ画面有効に切り替える
            logbutton_image.color = ON_COLOR;
            scrollrect.gameObject.SetActive(true);
        }
        else
        {
            //ログ画面無効に切り替える
            logbutton_image.color = OFF_COLOR;
            scrollrect.gameObject.SetActive(false);
        }
    }

    #region PunCallBacks
    public void OnConnectedToPhoton()
    {
    }

    public void OnLeftRoom()
    {
    }

    public void OnMasterClientSwitched(PhotonPlayer newMasterClient)
    {
    }

    public void OnPhotonCreateRoomFailed(object[] codeAndMsg)
    {
    }

    public void OnPhotonJoinRoomFailed(object[] codeAndMsg)
    {
    }

    public void OnCreatedRoom()
    {
    }

    public void OnJoinedLobby()
    {
    }

    public void OnLeftLobby()
    {
  }

    public void OnFailedToConnectToPhoton(DisconnectCause cause)
    {

    }

    public void OnConnectionFail(DisconnectCause cause)
    {

    }

    public void OnDisconnectedFromPhoton()
    {

    }

    public void OnPhotonInstantiate(PhotonMessageInfo info)
    {

    }

    public void OnReceivedRoomListUpdate()
    {

    }

    public void OnJoinedRoom()
    {

    }

    void IPunCallbacks.OnPhotonPlayerConnected(PhotonPlayer newPlayer)
    {
    }   

    public void OnPhotonRandomJoinFailed(object[] codeAndMsg)
    {

    }

    public void OnConnectedToMaster()
    {

    }

    public void OnPhotonMaxCccuReached()
    {

    }

    public void OnPhotonCustomRoomPropertiesChanged(ExitGames.Client.Photon.Hashtable propertiesThatChanged)
    {

    }

    public void OnPhotonPlayerPropertiesChanged(object[] playerAndUpdatedProps)
    {

    }

    public void OnUpdatedFriendList()
    {

    }

    public void OnCustomAuthenticationFailed(string debugMessage)
    {

    }

    public void OnCustomAuthenticationResponse(Dictionary<string, object> data)
    {

    }

    public void OnWebRpcResponse(OperationResponse response)
    {

    }

    public void OnOwnershipRequest(object[] viewAndPlayer)
    {

    }

    public void OnLobbyStatisticsUpdate()
    {

    }

    public void OnPhotonPlayerActivityChanged(PhotonPlayer otherPlayer)
    {
  }

    public void OnOwnershipTransfered(object[] viewAndPlayers)
    {

    }
    #endregion
}

