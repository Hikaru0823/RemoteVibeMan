using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class GroupSessionScene : MonoBehaviour {

    private Color ModeON_COLOR = new Color(1f, 0.7f, 0.25f);

    //[SerializeField]
    //private PhotonView m_photonView;
    public PhotonView m_photonView;
    [SerializeField]
    private TMPro.TMP_Text mineStates;

    public static string WriteMessage;
    public static bool vibeEnabled;

    [SerializeField]
    private GameObject vibeManBtn;
    [SerializeField]
    private GameObject vibeManBtn_Write8;
    [SerializeField]
    private LoadingScene loadingScene;

    private string s;
    //マスターかどうかを保存する変数
    private bool master_is_me;
    //送信側か受信側かを判断するアイコン
    [SerializeField]
    private Sprite[] state_sprite;
    [SerializeField]
    private UnityEngine.UI.Image[] state_image;

    //マスター側のパネル
    [SerializeField]
    private GameObject master_canvas;
    //クライアント側のパネル
    [SerializeField]
    private GameObject guest_canvas;

    //名前を表示するテキスト
    [SerializeField]
    private TMPro.TextMeshProUGUI name_tmp;
    //選択したポート名を表示するテキスト
    [SerializeField]
    private TMPro.TextMeshProUGUI portname_tmp;

    //現在のルーム内にいる人数
    [SerializeField]
    private TMPro.TextMeshProUGUI connectingplayer_tmp;
    //ルームの名前
    [SerializeField]
    private TMPro.TextMeshProUGUI roomname_tmp;

    private const int pin_startindex = 2;
    private const int pin_count = 8 + pin_startindex;

    private bool sendmessage;

    //無効時間のやつ
    private bool vibe_on;

    private const string dwell_ = "dwell_time";
    private const string selectmode_ = "select_mode_enter";

    [SerializeField]
    private GameObject donttouchpanel_obj;

    private void Awake()
    {
        if (!PhotonNetwork.connected)
        {
            this.enabled = false;
        }
        donttouchpanel_obj.SetActive(false);
    }

    #region<マスターとクライアント共通処理>
    // Use this for initialization
    void Start()
    {
        vibe_on = false;
        //DwellModeButton();
        //ClickModeButton();
        switch (BayatGames.SaveGameFree.SaveGame.Load<int>(selectmode_, 2))
        {
            case 0:
                DwellModeButton();
                break;
            case 1:
                MouseOverModeButton();
                break;
            case 2:
                ClickModeButton();
                break;
        }
        dwell_time = BayatGames.SaveGameFree.SaveGame.Load<float>(dwell_);
        DwellTimeChangeButton(0);

        PhotonNetwork.isMessageQueueRunning = true;
        WriteMessage = "";
        s = "";

        PhotonNetwork.player.NickName = NameSet();
        name_tmp.text = PhotonNetwork.player.NickName;

        if (!PhotonNetwork.isMasterClient)
        {
            LampImage_Btn.gameObject.GetComponent<Image>().raycastTarget = false;
            //LampImage_Btn.gameObject.GetComponent<Button>().enabled = true;
            LampImage_Btn.gameObject.GetComponent<Button>().enabled = false;

            mineStates.text = "- 送信(Client) -";
            mineStates.color = new Color(255f / 255f, 126f / 255f, 49f / 255f);
            ChangeLampColor();
            //LampImage_Btn.color = OFFCOLOR;
            vibeManBtn.SetActive(true);
            //vibeManBtn_Write8.SetActive(true);
            //状態を表すボタンの画像変更
            state_image[0].sprite = state_sprite[0];
            //状態を表すボタンの画像変更
            state_image[1].sprite = state_sprite[3];
            //master_is_me = true;
            master_canvas.SetActive(false);
            guest_canvas.SetActive(true);

            //プレイヤーリストの更新
            //CheckPlayerList();
            CheckPinList();

        }
        else
        {
            LampImage_Btn.gameObject.GetComponent<Image>().raycastTarget = false;
            LampImage_Btn.gameObject.GetComponent<Button>().enabled = false;

            mineStates.text = "- 受信(Master) -";
            mineStates.color = new Color(168f / 255f, 77f / 255f, 23f / 255f);
            ChangeLampColor();
            //LampImage_Btn.color = OFFCOLOR;
            vibeManBtn.SetActive(true);
            //vibeManBtn_Write8.SetActive(false);
            //状態を表すボタンの画像変更
            state_image[0].sprite = state_sprite[1];
            //状態を表すボタンの画像変更
            state_image[1].sprite = state_sprite[2];
            //master_is_me = false;
            guest_canvas.SetActive(false);
            master_canvas.SetActive(true);

            CheckPinList();
            #if !UNITY_WEBGL
            if (SerialManager.CurrentPorts != null)
            {
               // SerialManager.SerialOpen();
            }
            //選択したポートの名前を入れる
            portname_tmp.text = SerialManager.CurrentPorts[0].PortName;
            #endif
        }


        //StartMetronome();
        //StartCoroutine(MetronomeManager(0,));

        //CheckPinList();
        //接続中の人数
        connectingplayer_tmp.text = "ConnectingPlayer : " + PhotonNetwork.playerList.Length.ToString();
        //roomの名前
        roomname_tmp.text = PhotonNetwork.room.name;
        //tenpoの初期値
        try
        {
            tenpo = (int)PhotonNetwork.room.customProperties["Tenpo_Value"];
        }
        finally
        {
            SetTimes(0);
        }
        //onpuの初期値
        ChangeOnpuButton(select_onpu);

        //Debug.Log("room : " + PhotonNetwork.room.Name);

    }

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

        if (!PhotonNetwork.isMasterClient)
        {
            //ボタンクリックと同義
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetButtonDown("Fire1"))
            {
                Debug.Log("Push");
                Click_Button();
            }
        }

        //portname_tmp.text = PhotonNetwork.time.ToString("F2");

        if (!vibe_on)
        {
            if (start_dwell_flag)
            {
                //注視開始範囲の測定
                var mouse_pos = Input.mousePosition;

                var r_2 = ((mouse_pos.x - LampImage_Btn.gameObject.transform.position.x) * (mouse_pos.x - LampImage_Btn.gameObject.transform.position.x)) + ((mouse_pos.y - LampImage_Btn.gameObject.transform.position.y) * (mouse_pos.y - LampImage_Btn.gameObject.transform.position.y));
                //var r = Mathf.Pow(r_2, -1);
                Debug.Log("r_2" + r_2);

                if (r_2 < r_max_2)
                {

                    //MouseOver
                    if (modeselect == 1)
                    {
                        if (!mouseover_set_flag)
                        {
                            Click_Button();
                            mouseover_set_flag = true;
                        }
                    }
                    //Dwell
                    if (modeselect == 0)
                    {
                        time += Time.deltaTime;
                        button_cover.fillAmount = time / dwell_time;
                        if (time >= dwell_time)
                        {
                            Click_Button();
                            time = 0f;
                            button_cover.fillAmount = time / dwell_time;
                        }


                    }
                    //Click
                    if (modeselect == 2)
                    {
                        //ボタンクリックと同義
                        if (Input.GetMouseButtonDown(0))
                        {
                            Click_Button();
                        }
                    }
                }
                else
                {
                    //MouseOver
                    if (modeselect == 1)
                    {
                        mouseover_set_flag = false;
                    }
                    //Dwell
                    if (modeselect == 0)
                    {
                        time = 0f;
                        button_cover.fillAmount = time / dwell_time;
                    }
                    //Click
                    if (modeselect == 2)
                    {

                    }
                }

            }
        }

        }


    //注視を始めるフラグ
    private bool start_dwell_flag;
    private RectTransform btn_rt;
    private float min_x, max_x, min_y, max_y, r_max_2;
    private float time;
    private float dwell_time = 2.0f;
    [SerializeField]
    private Image button_cover;
    /// <summary>
    /// ボタンの上にマウスが載っているとき
    /// </summary>
    public void Event_OnMouseEnterButton()
    {

        time = 0f;
        btn_rt = LampImage_Btn.gameObject.GetComponent<RectTransform>();
        if(modeselect == 0)
        {
            mouseover_set_flag = false;
        }

        if (modeselect == 1)
        {
        }
        //Click
        if (modeselect == 2)
        {

        }

        max_x = LampImage_Btn.gameObject.transform.position.x + ((btn_rt.sizeDelta.x - 100f) / 2);
        min_x = LampImage_Btn.gameObject.transform.position.x - ((btn_rt.sizeDelta.x - 0f) / 2);
        max_y = LampImage_Btn.gameObject.transform.position.y + ((btn_rt.sizeDelta.y - 0f) / 2);
        min_y = LampImage_Btn.gameObject.transform.position.y - ((btn_rt.sizeDelta.y - 0f) / 2);

        r_max_2 = Mathf.Pow(max_x,2);
        Debug.Log("r_max_2" + r_max_2);

        start_dwell_flag = true;
    }

    /// <summary>
    /// ボタンの上からマウスが離れたとき
    /// </summary>
    public void Event_OnMouseExitButton()
    {
        //MouseOver
        if (modeselect == 1)
        {
            mouseover_set_flag = false;
            /*
            if (mouseover_set_flag)
            {
                Click_Button();
                mouseover_set_flag = false;
            }
            */
        }
        //Dwell
        if (modeselect == 0)
        {
            time = 0f;
            button_cover.fillAmount = time / dwell_time;
        }
        //Click
        if(modeselect == 2)
        {

        }
        start_dwell_flag = false;
    }

    private int modeselect;
    [SerializeField]
    private GameObject dwellbutton_obj;
    [SerializeField]
    private GameObject dwelltimebutton_obj;
    [SerializeField]
    private GameObject mouseoverbutton_obj;
    [SerializeField]
    private GameObject clickbutton_obj;
    /// <summary>
    /// 注視モードを使用する
    /// </summary>
    public void DwellModeButton()
    {
        modeselect = 0;
        BayatGames.SaveGameFree.SaveGame.Save(selectmode_, modeselect);
        mouseoverbutton_obj.GetComponent<Image>().color = OFFCOLOR;
        dwellbutton_obj.GetComponent<Image>().color = ModeON_COLOR;
        dwelltimebutton_obj.GetComponent<Image>().color = ONCOLOR;
        dwelltimebutton_obj.GetComponentsInChildren<Button>()[0].interactable = true;
        dwelltimebutton_obj.GetComponentsInChildren<Button>()[1].interactable = true;
        clickbutton_obj.GetComponent<Image>().color = OFFCOLOR;

        ChangeLampColor();
    }

    public void DwellTimeChangeButton(int value)
    {
        if (value > 0)
        {
            if(dwell_time < 5.0f)
            {
                dwell_time += (value/10f);
            }
        }
        else
        {
            if (dwell_time > 0.2f)
            {
                dwell_time += (value / 10f);
            }
        }

        //dwelltimebutton_obj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "注視時間\n" + dwell_time.ToString("F1") + "s";
        dwelltimebutton_obj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text =  dwell_time.ToString("F1") + "s";

    }

    private bool mouseover_set_flag;
    /// <summary>
    /// マウスオーバーモードを使用する
    /// </summary>
    public void MouseOverModeButton()
    {
        modeselect = 1;
        BayatGames.SaveGameFree.SaveGame.Save(selectmode_, modeselect);
        mouseoverbutton_obj.GetComponent<Image>().color = ModeON_COLOR;
        dwellbutton_obj.GetComponent<Image>().color = OFFCOLOR;
        dwelltimebutton_obj.GetComponent<Image>().color = OFFCOLOR;
        dwelltimebutton_obj.GetComponentsInChildren<Button>()[0].interactable = false;
        dwelltimebutton_obj.GetComponentsInChildren<Button>()[1].interactable = false;
        clickbutton_obj.GetComponent<Image>().color = OFFCOLOR;

        ChangeLampColor();
    }

    /// <summary>
    /// クリックモードを使用する
    /// </summary>
    public void ClickModeButton()
    {
        modeselect = 2;
        BayatGames.SaveGameFree.SaveGame.Save(selectmode_, modeselect);
        clickbutton_obj.GetComponent<Image>().color = ModeON_COLOR;
        mouseoverbutton_obj.GetComponent<Image>().color = OFFCOLOR;
        dwellbutton_obj.GetComponent<Image>().color = OFFCOLOR;
        dwelltimebutton_obj.GetComponent<Image>().color = OFFCOLOR;
        dwelltimebutton_obj.GetComponentsInChildren<Button>()[0].interactable = false;
        dwelltimebutton_obj.GetComponentsInChildren<Button>()[1].interactable = false;

        ChangeLampColor();
    }

    public void Escape_Button()
    {
        if (PhotonNetwork.connected)
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.Disconnect();
            loadingScene.LoadTitleScene();
        }
    }

    public void ExitButton()
    {
        if (PhotonNetwork.connected)
        {
            PhotonNetwork.LeaveRoom();
            Application.Quit();
        }
    }

    /// <summary>
    /// 誰かが入室したとき
    /// </summary>
    /// <param name="otherPlayer"></param>
    void OnPhotonPlayerConnected(PhotonPlayer otherPlayer)
    {
        /*
         *         //入室時にマスター権を浄土
        if(PhotonNetwork.isMasterClient)
        {
            if(vibeEnabled)
            {
                PhotonNetwork.SetMasterClient(otherPlayer);
            }
        }
        */

        //Start();

        if (PhotonNetwork.isMasterClient)
        {
            //プレイヤーリストの更新
            //CheckPlayerList();
            //m_photonView.RPC("PunRPC_ReceivePinList",otherPlayer);
            CheckPinList();
        }
        else
        {
            //プレイヤーリストの更新
            //CheckPlayerList();
            CheckPinList();
        }
        //接続中の人数
        connectingplayer_tmp.text = "ConnectingPlayer : " + PhotonNetwork.playerList.Length.ToString();

    }

    /// <summary>
    /// 誰かが退出したとき
    /// </summary>
    /// <param name="player"></param>
    private void OnPlayerDisconnected(PhotonPlayer player)
    {

        if (PhotonNetwork.isMasterClient)
        {
            //プレイヤーリストの更新
            //CheckPlayerList();
            CheckPinList();
        }
        else
        {
            //プレイヤーリストの更新
            //CheckPlayerList();
            CheckPinList();
        }
        //接続中の人数
        connectingplayer_tmp.text = "ConnectingPlayer : " + PhotonNetwork.playerList.Length.ToString();
    }
    

    //マスターとクライアントの入れ替えを行うメソッド
    public void MasterAccount_Swich()
    {
        if (PhotonNetwork.isMasterClient)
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
                if (PhotonNetwork.isMasterClient)
                {
                    //if (vibeEnabled)                  
                    //マスター権利移行
                    PhotonNetwork.SetMasterClient(players[0]);

                }
            }
            else//移行先が一つ以上
            {
                if (PhotonNetwork.isMasterClient)
                {
                    //if (vibeEnabled)                    
                    //ランダムにマスター権利移行
                    //PhotonNetwork.SetMasterClient(players[Random.Range(0, players.Count)]);

                }
            }
        }
        else
        {
            //クライアントの場合
            //マスターに権限の意向を申請する
            PhotonNetwork.SetMasterClient(PhotonNetwork.player);
        }

    }

    //マスターが交代したとき
    private void OnMasterClientSwitched(PhotonPlayer newMasterClient)
    {
        if (newMasterClient == PhotonNetwork.player)
        {
            //自分が新しいマスター
            Start();
        }
        else
        {
            Start();
        }
    }

    //プレイヤーのリストを編集する
    [SerializeField]
    private GameObject playerlistpanel;
    private GameObject[] playerlistpanels;
    [SerializeField]
    private GameObject playerlists_content;
    private List<int> player_ids;

    #endregion

    #region<主にマスターの処理>

    //Pinの設定
    [SerializeField]
    private GameObject pinlist_content;
    [SerializeField]
    private GameObject pin_prefab;
    private List<GameObject> pinlists;
    private Color black = new Color(0.2f,0.2f,0.2f);
    private Color[] Colors = new Color[8] { Color.red, Color.blue, Color.yellow, Color.green, Color.cyan, Color.magenta, Color.black, Color.white };
    private Color[] colors = new Color[8] { Color.red, Color.blue , Color.yellow, Color.green , Color.cyan , Color.magenta , new Color(0.35f, 0.35f, 0.35f), Color.white};
    private string[] labelset = new string[8] { "ド", "レ", "ミ", "ファ", "ソ", "ラ", "シ", "ド" };
    public void CheckPinList()
    {
        //全員の名前を入れる
        var playerlists = PhotonNetwork.playerList;
        //playerlistpanels = new GameObject[playerlists.Length];
        player_ids = new List<int>(playerlists.Length);
        for (int i = 0; i < playerlists.Length; i++)
        {
            //ID
            player_ids.Add(playerlists[i].ID);
        }


        if (pinlists != null)
        {
            foreach(var p in pinlists)
            {
                Destroy(p);
            }
        }
        pinlists = new List<GameObject>();
        

        //ピンの番号を取得して色を変更する
        //元からピンごとに色割り振る方がいいかも。それで施策。
        //9は単体。8;timeも交える
        /*
        //シリアル通信するとこ--------
        SerialManager.Write("");
        var pin_count = SerialManager.Decport.ReadByte();
        //----------------------------
        */


        for (int i = pin_startindex; i < pin_count; i++)
        {
            var obj = Instantiate(pin_prefab);
            //obj.GetComponent<Image>().color = colors[pinlists.Count];
            obj.GetComponentsInChildren<TMPro.TextMeshProUGUI>()[0].text = labelset[i-pin_startindex];
            obj.GetComponent<Image>().color = Colors[i - pin_startindex];

            obj.GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text = "";
            obj.GetComponentsInChildren<TMPro.TextMeshProUGUI>()[2].text = "";

            //pinの番号埋め込み(米アウト)
            obj.GetComponentInChildren<Text>().text = "No." + (i-1).ToString();
            obj.transform.SetParent(pinlist_content.transform, false);
            //ピンのOnClickに設定
            obj.GetComponent<Button>().onClick.AddListener(() =>
            {
                ClickPinButton(obj,m_photonView);
            });
            //obj.GetComponentInChildren<Button>().onClick.AddListener(ClickPinButton);

            //img.Add(obj.GetComponentsInChildren<Image>()[2]);
            pinlists.Add(obj);

            if (PhotonNetwork.isMasterClient)
            {
                if (obj.GetComponent<Button>().enabled)
                    obj.GetComponent<Button>().enabled = false;
            }
            else
            {
                if(!obj.GetComponent<Button>().enabled)
                    obj.GetComponent<Button>().enabled = true;
            }
        }

        //使用するポートの名前を返す.色になるかも？
        m_photonView.RPC("PunRPC_ReturnUsePortName", PhotonTargets.All);
        //ピンのリストを作成する
        //m_photonView.RPC("PunRPC_ReceivePinList", PhotonTargets.Others);

        for (int p = 0; p < pinlists.Count; p++)
        {
            pinlists[p].GetComponentsInChildren<Image>()[2+2].enabled = img[p];
            pinlists[p].GetComponentsInChildren<Image>()[3+2].enabled = !img[p];
        }
    }

    [PunRPC]
    public void PunRPC_RecivePinChange()
    {
        CheckPinList();
    }

    private static bool[] img = new bool[8] { true,true,true,true,true,true,true,true};
    //ピンのボタンをクリックしたとき
    public void ClickPinButton(GameObject obj, PhotonView pv)
    {
        if(!LampImage_Btn.gameObject.GetComponent<Image>().raycastTarget)
            LampImage_Btn.gameObject.GetComponent<Image>().raycastTarget = true;

        for (int i = 0; i < img.Length; i++)
        {
            img[i] = true;
        }

        int num = pinlists.IndexOf(obj);
        img[num] = false;
        for(int p = 0; p < pinlists.Count; p++)
        {
            pinlists[p].GetComponentsInChildren<Image>()[2+2].enabled = img[p];
            pinlists[p].GetComponentsInChildren<Image>()[3+2].enabled = !img[p];
        }
        Debug.Log("Push");

        //var go = GetComponent<Image>().color;
        if (pinlists.Contains(obj))
        {
            //ピンの番号を登録
            write_pin = (pinlists.IndexOf(obj) + pin_startindex).ToString();
        }

        LampImage_Btn.color = colors[pinlists.IndexOf(obj)];

        ChangeLampColor();
        //LampImage_Btn.color = colors[pinlists.IndexOf(obj)];
        //LampImage_Btn_2.color = colors[pinlists.IndexOf(obj)];

        pv.RPC("PunRPC_RecivePinChange", PhotonTargets.All);
    }



    //使用するAruduino内のPortを表示させる
    [PunRPC]
    public void PunRPC_ReceiveUsePortName(int id, string write_portnum, int onpu_num)
    {
        //全員の名前を入れる
        var playerlists = PhotonNetwork.playerList;

        int index = player_ids.IndexOf(id);
        //playerlistpanels[index].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text = write_portnum;
        if (write_portnum != "")
        {
            //選択するピンの種類
            //playerlistpanels[index].GetComponentsInChildren<Image>()[2].color = colors[int.Parse(write_portnum) - pin_startindex];
            var n = int.Parse(write_portnum) - pin_startindex;
            if (pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text != playerlists[player_ids.IndexOf(id)].NickName)
            {
                if (pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text == "")
                {
                    pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text = playerlists[player_ids.IndexOf(id)].NickName;
                    pinlists[n].GetComponentsInChildren<Image>()[2].sprite = onpu_image[onpu_num].sprite;
                }
                else
                {
                    if (pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[2].text != playerlists[player_ids.IndexOf(id)].NickName)
                    {
                        if (pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[2].text == "")
                        {
                            pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[2].text = playerlists[player_ids.IndexOf(id)].NickName;
                            pinlists[n].GetComponentsInChildren<Image>()[3].sprite = onpu_image[onpu_num].sprite;
                        }
                    }
                }
            }
        }

        
    }

    [PunRPC]
    public void PunRPC_ReceiveUseOnpuImage(int id, string write_portnum, int onpu_num, string nickname)
    {
        //全員の名前を入れる
        var playerlists = PhotonNetwork.playerList;

        int index = player_ids.IndexOf(id);
        var n = int.Parse(write_portnum) - pin_startindex;
        //playerlistpanels[index].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text = write_portnum;

        foreach(var p in pinlists)
        {
            if(p.GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text != "")
            {
                if (p.GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text == nickname)
                {
                    pinlists[n].GetComponentsInChildren<Image>()[2].sprite = onpu_image[onpu_num].sprite;
                }
                else
                {
                    if (p.GetComponentsInChildren<TMPro.TextMeshProUGUI>()[2].text != "")
                    {
                        if (p.GetComponentsInChildren<TMPro.TextMeshProUGUI>()[2].text == nickname)
                        {
                            pinlists[n].GetComponentsInChildren<Image>()[3].sprite = onpu_image[onpu_num].sprite;
                        }
                    }
                }
            }
        }

        //選択するピンの種類
        if (pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text != playerlists[player_ids.IndexOf(id)].NickName)
        {
            if (pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text == "")
            {
                pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[1].text = playerlists[player_ids.IndexOf(id)].NickName;
                pinlists[n].GetComponentsInChildren<Image>()[2].sprite = onpu_image[onpu_num].sprite;
            }
            else
            {
                if (pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[2].text != playerlists[player_ids.IndexOf(id)].NickName)
                {
                    if (pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[2].text == "")
                    {
                        pinlists[n].GetComponentsInChildren<TMPro.TextMeshProUGUI>()[2].text = playerlists[player_ids.IndexOf(id)].NickName;
                        pinlists[n].GetComponentsInChildren<Image>()[3].sprite = onpu_image[onpu_num].sprite;
                    }
                }
            }
        }

    }

    private const string brank = ":";
    private const string next = "\n";
    /// <summary>
    /// マスターのバイブマンへ書き込む処理
    /// </summary>
    /// <param name="number">第１引数</param>
    /// <param name="time">第2引数[ms]</param>
    [PunRPC]
    public void PunRPC_WriteMessages(string number, string time, string name, string pin)
    {
        Debug.Log(pin);
        //ラッチの指定が0秒の時は、"9"を出力する。一方、ラッチの指定時間がある場合は、"8,時間"を出力する。
        if (time == "0")
        {
            write_num = "9";
            number = "9";
            WriteMessage = number + brank + pin + next;
            //WriteMessage = number + brank + "(pin:" + pin + ")";
        }
        else
        {
            write_num = "8";
            number = "8";
            WriteMessage = number + brank + pin + brank + time + next;
            //WriteMessage = number + brank + time + brank + pin;
            //WriteMessage = number + brank + time + "(pin:" + pin + ")";
        }
        if (PhotonNetwork.isMasterClient)
        {
            #if !UNITY_WEBGL
            SerialManager.Write(WriteMessage);
            #endif
            LampImage_Btn.color = colors[int.Parse(pin)-pin_startindex];
            StartCoroutine(Delay_Button(float.Parse(time)));
        }
        //ログに表示
        WhoIsSendMessage(name,pin,time);
        //StartCoroutine(Delay_PinButton(float.Parse(time), pin));
        SaveCorutine(float.Parse(time), pin);
    }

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
    /// <summary>
    ///     //誰が送ったかを表示する
    /// </summary>
    /// <param name="name"></param>
    /// <param name="pin"></param>
    /// <param name="time"></param>
    private void WhoIsSendMessage(string name,string pin,string time)
    {
        if(loglists == null)
        {
            loglists = new List<GameObject>();
        }

        var obj = Instantiate(loglist_prefab);
        var format = string.Format("{0,-8}", name);
        var format2 = string.Format("{0,-2}", labelset[int.Parse(pin) - pin_startindex]);
        var format3 = string.Format("{0,-4}", time);
        obj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = format + "  " + format2 + "  " + format3;
        //obj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = name + "  " + labelset[int.Parse(pin) - pin_startindex] + "  " + time;
        obj.GetComponent<Image>().color = colors[int.Parse(pin)-pin_startindex];
        obj.transform.SetParent(loglist_content.transform, false);
        loglists.Add(obj);

        //常に最新のものを表示
        contentsizefitter.SetLayoutVertical();
        scrollrect.verticalNormalizedPosition = 0;
        //常に最新のものを表示
        //loglist_scrollbar.value = 0;

        Debug.Log("SendPersonName : " + name);
        Debug.Log("SendMessage : " + WriteMessage);
    }

    /// <summary>
    /// //ログのリストを作る
    /// </summary>
    public void ResetLogList()
    {
        if(loglists != null)
        {
            foreach(var l in loglists)
            {
                Destroy(l);
            }
            loglists = new List<GameObject>();
        }
    }


    #endregion

    #region<主にクライアントの処理>



    /// <summary>
    /// //使用するポートの名前を返す
    /// </summary>
    [PunRPC]
    public void PunRPC_ReturnUsePortName()
    {
        //m_photonView.RPC("PunRPC_ReceiveUsePortName", PhotonTargets.MasterClient, PhotonNetwork.player.ID, write_pin);

        m_photonView.RPC("PunRPC_ReceiveUsePortName", PhotonTargets.All, PhotonNetwork.player.ID,write_pin, select_onpu);
    }

    string write_num = "9";
    string write_time = "200";
    string write_pin = "";

    
    [SerializeField]
    private TMPro.TextMeshProUGUI tenpo_tmp;
    float tenpo = 30;
    /// <summary>
    /// //テンポの設定
    /// </summary>
    /// <param name="num"></param>
    public void SetTimes(int num)
    {
        try
        {
            tenpo += num;
            tenpo_tmp.text = tenpo.ToString("F0");
            ExitGames.Client.Photon.Hashtable customRoomProperties = PhotonNetwork.room.CustomProperties;
            customRoomProperties["Tenpo_Value"] = (int)tenpo;
            PhotonNetwork.room.SetCustomProperties(customRoomProperties);
        }
        finally
        {
            float haku = (60 / tenpo);
            float basetime_onpu_0 = haku * 4 * 1000;
            //float basetime_onpu_0 = (120 + (2 * (120-tenpo))) * (2000f/120f);
            for (int i = 0; i < onpu_tmp.Length; i++)
            {
                onpu_tmp[i].text = (basetime_onpu_0 / Mathf.Pow(2, i)).ToString("F0");
            }

            write_time = (basetime_onpu_0 / Mathf.Pow(2, select_onpu)).ToString("F0");

            m_photonView.RPC("PunRPC_ReturnSetTime", PhotonTargets.All, tenpo, PhotonNetwork.ServerTimestamp);


        }
    }


    /// <summary>
    /// //値の切り替え
    /// </summary>
    /// <param name="set_tenpo"></param>
    [PunRPC]
    public void PunRPC_ReturnSetTime(float set_tenpo, int server_timestanp, PhotonMessageInfo info)
    {
        try
        {
            tenpo = set_tenpo;
            tenpo_tmp.text = set_tenpo.ToString("F0");
        }
        finally
        {
            float haku = (60 / tenpo);
            float basetime_onpu_0 = haku * 4 * 1000;
            //float basetime_onpu_0 = (120 + (2 * (120-tenpo))) * (2000f/120f);
            for (int i = 0; i < onpu_tmp.Length; i++)
            {
                onpu_tmp[i].text = (basetime_onpu_0 / Mathf.Pow(2, i)).ToString("F0");
            }

            write_time = (basetime_onpu_0 / Mathf.Pow(2, select_onpu)).ToString("F0");

            //StartMetronome();
            StartCoroutine(MetronomeManager(server_timestanp, info));
        }
    }


    [SerializeField]
    private Image[] onpu_image;
    [SerializeField]
    private TMPro.TextMeshProUGUI[] onpu_tmp;
    [SerializeField]
    private Image button_image_onpu;
    private int select_onpu = 2;
    /// <summary>
    /// //音符の切り替え
    /// </summary>
    /// <param name="num"></param>
    public void ChangeOnpuButton(int num)
    {
        for (int i = 0; i < onpu_image.Length; i++)
        {
            if (i != num)
            {
                onpu_image[i].color = new Color(1f,1f,1f);
                onpu_tmp[i].color = new Color(1f, 1f, 1f);
            }
            else
            {
                onpu_image[i].color = new Color(1f,1f,0f);
                onpu_tmp[i].color = new Color(1f, 1f, 0f);
            }
        }

        button_image_onpu.sprite = onpu_image[num].sprite;

        float haku = (60 / tenpo);
        float basetime_onpu_0 = haku * 4 * 1000;
        //float basetime_onpu_0 = (120 + (2 * (120 - tenpo))) * (2000f / 120f);
        onpu_tmp[num].text = (basetime_onpu_0 / Mathf.Pow(2, num)).ToString("F0");
        select_onpu = num;
        write_time = (basetime_onpu_0 / Mathf.Pow(2, select_onpu)).ToString("F0");


        m_photonView.RPC("PunRPC_ReceiveUseOnpuImage", PhotonTargets.All, PhotonNetwork.player.ID, write_pin, select_onpu, PhotonNetwork.player.NickName);

    }

    private Color ONCOLOR = new Color(1, 1, 1);
    private Color OFFCOLOR = new Color(0.3f, 0.3f, 0.3f);

    private Color Mask_OnColor = new Color(0,0,0,0.4f);
    private Color Mask_OffColor = new Color(0f, 0f, 0f,0f);
    private Color Mask_AllOnColor = new Color(192f/255f,213f/255f,253f/255f);//背景色と同化

    [SerializeField]
    private Image LampImage;
    [SerializeField]
    private Image LampImage_Btn;
    [SerializeField]
    private Image LampImage_Mask_1;
    [SerializeField]
    private Image LampImage_Mask_2;
    [SerializeField]
    private AudioSource vibeSE;
    private bool vibe;
    /// <summary>
    ///     //ボタンを押したとき（クライアント）
    /// </summary>
    public void Click_Button()
    {
        //無効時間
        vibe_on = true;

        time = 0f;
        button_cover.fillAmount = time / dwell_time;

        //m_photonView.RPC("PunRPC_WriteMessages", PhotonTargets.MasterClient, write_num , write_time, PhotonNetwork.player.NickName, write_pin);
        m_photonView.RPC("PunRPC_WriteMessages", PhotonTargets.All, write_num, write_time, PhotonNetwork.player.NickName, write_pin);

        StartCoroutine(Delay_Button(float.Parse(write_time)));
    }

    /// <summary>
    ///     //ボタンを押した後のボタン点灯時間（クライアント）
    /// </summary>
    /// <param name="wait_times"></param>
    /// <returns></returns>
    private IEnumerator Delay_Button(float wait_times)
    {
        //vibeSE.Play();
        //vibeSE.PlayOneShot(vibeSE.clip);

        if (modeselect == 0)
        {
            //LampImage_Mask_1.color = Mask_AllOnColor;
            LampImage_Mask_1.color = Mask_OffColor;
            LampImage_Mask_2.color = Mask_OffColor;
        }
        else
        {
            LampImage_Mask_1.color = Mask_OffColor;
            LampImage_Mask_2.color = Mask_OffColor;
        }
        //LampImage_Btn.color = ONCOLOR;

        //yield return new WaitForSeconds(1.0f);
        yield return new WaitForSeconds((wait_times/1000f));
        ChangeLampColor();
        //LampImage_Btn.color = OFFCOLOR;
        //yield return new WaitForSeconds(0.5f);
        //LampImage_Btn.color = ONCOLOR;

        //無効時間
        vibe_on = false;
    }


    private void ChangeLampColor()
    {

        if(modeselect == 0)
        {
            //LampImage_Mask_1.color = Mask_AllOnColor;
            LampImage_Mask_1.color = Mask_OnColor;
            LampImage_Mask_2.color = Mask_OnColor;
        }
        else
        {
            LampImage_Mask_1.color = Mask_OnColor;
            LampImage_Mask_2.color = Mask_OnColor;
        }
    }

    bool on = false;
    /// <summary>
    /// //ボタンを押した後のPinボタン点灯時間（クライアント）
    /// </summary>
    /// <param name="wait_times"></param>
    /// <param name="pin"></param>
    /// <returns></returns>
    private IEnumerator Delay_PinButton(float wait_times, string pin)
    {
        Debug.Log("PinButton_HighLight : " + (int.Parse(pin) - pin_startindex).ToString());

        if (!on)
        {

            float time = 0f;
            //on = true;
            var index = int.Parse(pin) - pin_startindex;


            //logから得たデータでハイライトする
            /*
            var co = pinlists[index].GetComponentsInChildren<Image>()[0].color;
            var col = pinlists[index].GetComponentsInChildren<Image>()[1].color;
            pinlists[index].GetComponentsInChildren<Image>()[0].color = new Color(233f / 255f, 190f / 255f, 0f);
            pinlists[index].GetComponentsInChildren<Image>()[1].color = new Color(233f / 255f, 190f / 255f, 0f);
            */
            var highlight_color = new Color(233f / 255f, 190f / 255f, 0f);
            var fade_image_0 = pinlists[index].GetComponentsInChildren<Image>()[0];
            //var before_fade_0 = fade_image_0.color;
            var before_fade_0 = colors[index];
            var fade_image_1 = pinlists[index].GetComponentsInChildren<Image>()[1];
            //var before_fade_1 = fade_image_1.color;
            var before_fade_1 = new Color(0.3f, 0.3f, 0.3f);
            var fade_image_2 = pinlists[index].GetComponentsInChildren<Image>()[2+2];
            //var before_fade_2 = fade_image_2.color;
            var before_fade_2 = new Color(50f / 255f, 50f / 255f, 50f / 255f, 200f / 255f);

            fade_image_0.color = highlight_color;
            fade_image_1.color = highlight_color;
            fade_image_2.color = new Color(before_fade_2.r, before_fade_2.g, before_fade_2.b, 0f);
            //pinlists[index].GetComponentsInChildren<Image>()[2].enabled = false;
            yield return new WaitForSeconds((wait_times / 1000f));
            var limit = 0.3f;
            AnimationCurve ani_0_r = new AnimationCurve(new Keyframe(0, highlight_color.r), new Keyframe(limit, before_fade_0.r));
            AnimationCurve ani_0_g = new AnimationCurve(new Keyframe(0, highlight_color.g), new Keyframe(limit, before_fade_0.g));
            AnimationCurve ani_0_b = new AnimationCurve(new Keyframe(0, highlight_color.b), new Keyframe(limit, before_fade_0.b));
            AnimationCurve ani_1_r = new AnimationCurve(new Keyframe(0, highlight_color.r), new Keyframe(limit, before_fade_1.r));
            AnimationCurve ani_1_g = new AnimationCurve(new Keyframe(0, highlight_color.g), new Keyframe(limit, before_fade_1.g));
            AnimationCurve ani_1_b = new AnimationCurve(new Keyframe(0, highlight_color.b), new Keyframe(limit, before_fade_1.b));
            AnimationCurve ani_2_a = new AnimationCurve(new Keyframe(0, 0f), new Keyframe(limit, before_fade_2.a));


            while (true)
            {
                time += Time.deltaTime;
                fade_image_0.color = new Color(ani_0_r.Evaluate(time), ani_0_g.Evaluate(time), ani_0_b.Evaluate(time));
                fade_image_1.color = new Color(ani_1_r.Evaluate(time), ani_1_g.Evaluate(time), ani_1_b.Evaluate(time));
                fade_image_2.color = new Color(before_fade_2.r, before_fade_2.g, before_fade_2.b , ani_2_a.Evaluate(time));

                if (time >= limit)
                {
                    break;
                }

                yield return null;
            }
            fade_image_0.color = before_fade_0;
            fade_image_1.color = before_fade_1;
            fade_image_2.color = before_fade_2;
            //pinlists[index].GetComponentsInChildren<Image>()[0].color = co;
            //pinlists[index].GetComponentsInChildren<Image>()[1].color = col;
            //pinlists[index].GetComponentsInChildren<Image>()[2].enabled = true;
            on = false;
        }
    }

    private IEnumerator[] Delay_PinButton_Corutine = new IEnumerator[8];
    /// <summary>
    /// //コルーチンを保管しておくメソッド
    /// </summary>
    /// <param name="wait_time"></param>
    /// <param name="pin"></param>
    private void SaveCorutine(float wait_time, string pin)
    {
        /*
        if(Delay_PinButton_Corutine == null)
        {
            Delay_PinButton_Corutine = new IEnumerator[8];
            for (int i = 0; i < Delay_PinButton_Corutine.Length; i++)
            {
                Delay_PinButton_Corutine[i] = Delay_PinButton(0,"");
            }
        }
        */
        int index = int.Parse(pin) - pin_startindex;

        if (Delay_PinButton_Corutine[index] == null)
        {
            Delay_PinButton_Corutine[index] = Delay_PinButton(wait_time,pin);
        }
        else
        {
            StopCoroutine(Delay_PinButton_Corutine[index]);
            Delay_PinButton_Corutine[index] = Delay_PinButton(wait_time, pin);
        }

        StartCoroutine(Delay_PinButton_Corutine[index]);
    }
    #endregion


    #region<メトロノームの処理等々>

    [SerializeField]
    private Image metroimage;
    private IEnumerator metronome_corutine;
    private IEnumerator metronome_manager;
    /// <summary>
    /// メトロノームを管理するメソッド
    /// </summary>
    IEnumerator MetronomeManager(int time_stanp, PhotonMessageInfo info)
    {
        /*
        if (metronome_corutine == null)
        {
            //初回
            metronome_corutine = MetronomeCorutine();
        }
        else
        {
            //テンポ変わったとき
            if (metronome_corutine == null)
                StopCoroutine(metronome_corutine);
            //サーバーから送られてきた命令の時間を補正して、全てのプレイヤーで開始時刻の同期を図る
            //yield return new WaitForSeconds(1f - ((PhotonNetwork.ServerTimestamp - time_stanp) / 1000f));
            yield return new WaitForSeconds(1f - (Mathf.Abs((float)(PhotonNetwork.time - info.timestamp)) / 1000f));
            metronome_corutine = MetronomeCorutine();
        }
        */

        //テンポ変わったとき
        if (metronome_corutine != null)
            StopCoroutine(metronome_corutine);
        //サーバーから送られてきた命令の時間を補正して、全てのプレイヤーで開始時刻の同期を図る
        //yield return new WaitForSeconds(1f - ((PhotonNetwork.ServerTimestamp - time_stanp) / 1000f));
        yield return new WaitForSeconds(1f - (Mathf.Abs((float)(PhotonNetwork.time - info.timestamp)) / 1000f));
        metronome_corutine = MetronomeCorutine();


        yield return StartCoroutine(metronome_corutine);
    }
    /// <summary>
    /// メトロノームの動作部分
    /// </summary>
    IEnumerator MetronomeCorutine()
    {
        float haku = (60 / tenpo);
        float limit = haku;
        float half_limit = limit / 2;
        var highlight_color = new Color(233f / 255f, 190f / 255f, 0f);
        var before_fade_0 = new Color(0f,0f,0f);
        /*Sin波形
        AnimationCurve ani_0_r = new AnimationCurve(new Keyframe(0, before_fade_0.r), new Keyframe(half_limit, highlight_color.r), new Keyframe(limit, before_fade_0.r));
        AnimationCurve ani_0_g = new AnimationCurve(new Keyframe(0, before_fade_0.g), new Keyframe(half_limit, highlight_color.g), new Keyframe(limit, before_fade_0.g));
        AnimationCurve ani_0_b = new AnimationCurve(new Keyframe(0, before_fade_0.b),new Keyframe(half_limit, highlight_color.b), new Keyframe(limit, before_fade_0.b));
        //初回のみ少し待たせる
        yield return new WaitForSeconds(half_limit);
        */
        //のこぎり波形
        AnimationCurve ani_0_r = new AnimationCurve(new Keyframe(0, highlight_color.r), new Keyframe(limit, before_fade_0.r));
        AnimationCurve ani_0_g = new AnimationCurve(new Keyframe(0, highlight_color.g), new Keyframe(limit, before_fade_0.g));
        AnimationCurve ani_0_b = new AnimationCurve(new Keyframe(0, highlight_color.b), new Keyframe(limit, before_fade_0.b));

        bool roop_ok = true;
        while (true)
        {
            if (roop_ok)
            {
                roop_ok = false;
                float time = 0f;
                while (true)
                {
                    time += Time.deltaTime;
                    metroimage.color = new Color(ani_0_r.Evaluate(time), ani_0_g.Evaluate(time), ani_0_b.Evaluate(time));
                    if (time >= limit)
                    {
                        time = 0f;
                        roop_ok = true;
                        break;
                    }

                    yield return null;

                }
            }
            
        }
    }

    #endregion


}