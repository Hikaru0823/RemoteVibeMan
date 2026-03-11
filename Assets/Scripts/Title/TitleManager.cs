using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TitleManager : Photon.MonoBehaviour
{
    public static bool JoinedLobby = false;

    private const int MAXPLAYERS = 20;

    [SerializeField]
    private GameObject dontDestroyObject;
    [SerializeField]
    private GameObject loginBtn;
    [SerializeField]
    private GameObject localBtn;
    [SerializeField]
    private GameObject logoutBtn;
    [SerializeField]
    private GameObject createBtn;
    [SerializeField]
    private GameObject joinBtn;
    [SerializeField]
    private GameObject[] roomBtnObjects;
    [SerializeField]
    private TMPro.TMP_Text errorText;
    [SerializeField]
    private LoadingScene loadingScene;

    private Button[] roomBtn;
    private Image[] roomBtnImages;
    private TMPro.TMP_Text[] roomBtnPlayerNumText;

    private Color emptyColor = Color.white;
    private Color waitColor = Color.yellow;
    private Color maxColor = Color.red;
    private string roomName;
    [SerializeField]
    private AudioSource selectSE;

    private int stage_num;
    //マスターかどうかを判定する
    public static bool masterclient_flag;
    [SerializeField]
    private GameObject[] role_select_obj;

    //EyeMoTBox購入ボタン
    [SerializeField]
    private Button EyeMoTBoxBtn;
    [SerializeField]
    private GameObject EyeMoTBoxDialog_Panel;

    [SerializeField]
    OptionManager _OM;

    // Start is called before the first frame update
    private void Awake()
    {
        SetDropDownOption(createnum_list_08);

        /*if (!GameObject.Find("DontDestroyObject(Clone)"))
        {
            Instantiate(dontDestroyObject, Vector3.zero, Quaternion.identity);
        }*/
        selectSE.volume = 0f;
    }
    void Start()
    {
        SerialStateManager.Instance.SetPosition(new Vector2(83, 84), new Vector2(0, 0), new Vector2(0, 0));
        JoinedLobby = PhotonNetwork.insideLobby;
        /*
        if (Screen.fullScreen)
        {
            //Screen.SetResolution(Screen.width, Screen.height, Screen.fullScreen);
            Screen.SetResolution(1280, 720, false);
            //Screen.fullScreen = true;
        }
        */
        //Screen.SetResolution(Screen.width, Screen.height, Screen.fullScreen);
        
        roomBtn = new Button[roomBtnObjects.Length];
        roomBtnImages = new Image[roomBtnObjects.Length];
        roomBtnPlayerNumText = new TMPro.TMP_Text[roomBtnObjects.Length];
        //selectSE = GameObject.Find("SoundObjects/SEObject").GetComponent<AudioSource>();

        for (int i = 0; i < roomBtnObjects.Length; i++)
        {
            roomBtn[i] = roomBtnObjects[i].GetComponent<Button>();
            roomBtnImages[i] = roomBtnObjects[i].GetComponent<Image>();
            roomBtnPlayerNumText[i] = roomBtnObjects[i].transform.Find("PlayerNumText").GetComponent<TMPro.TMP_Text>();
        }
        roomName = "";
        if (JoinedLobby)
        {
            for (int i = 0; i < roomBtnObjects.Length; i++)
            {
                roomBtnObjects[i].SetActive(true);
            }
            if(loginBtn.activeSelf)
            {
                loginBtn.SetActive(false);
                localBtn.SetActive(false);
                logoutBtn.SetActive(true);
            }
        }

        Buy_EyeMoTBoxButton_Init();

        StartCoroutine(selectSE_On());
    }

    IEnumerator selectSE_On()
    {
        yield return new WaitForSeconds(0.5f);
        selectSE.volume = 0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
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
            if (SceneManager.GetActiveScene().buildIndex == 0)
                _OM.GazeTraceEnbleSlider_Change();
            else if (SceneManager.GetActiveScene().buildIndex == 1)
                FindObjectOfType<GazeLinkLine_Create>().gazeLinkLineBoolReset();
        }
    }

    public void ClickedLoginBtn(int connect_number)
    {
        if (connect_number == 0)
        {
            //connect_number = 100;//マスターとクライアントを分ける用
            PhotonNetwork.ConnectUsingSettings("0.01"); // 前回 "0.02" 前々回 "0.1" なんで0.1にしたんや…
        }
        else if(connect_number == 1)
        {
            PhotonNetwork.ConnectUsingSettings("0.02"); // 前回 "0.02" 前々回 "0.1" なんで0.1にしたんや…
        }
        stage_num = connect_number;
        //createBtn.SetActive(true);
        //joinBtn.SetActive(true);
        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");
        loginBtn.SetActive(false);
        localBtn.SetActive(false);
        logoutBtn.SetActive(true);
    }

    public void ClickedLocalBtn()
    {
        loadingScene.LoadRatchAndTimerScene();
    }

    public void ClickedJoinBtn()
    {
        foreach (RoomInfo room in PhotonNetwork.GetRoomList())
        {
            Debug.Log("RoomName : " + room.name.ToString());
            Debug.Log("RoomPlayer : " + room.playerCount.ToString());
            Debug.Log("RoomMaxPlayer : " + room.maxPlayers.ToString());

        }
        PhotonNetwork.JoinRoom(roomName);
        Debug.Log("Click!!");
    }

    /*public void InputField()
    {
        roomName = inputField.text;
    }*/

    public void ClickedLogoutBtn()
    {
        if (PhotonNetwork.connected)
        {
            PhotonNetwork.Disconnect();
        }else
        {
            OnLeftLobby();
        }


        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");
    }

    public void ClickedCreateBtn()
    {
        RoomOptions roomOptions = new RoomOptions();
        roomOptions.IsVisible = true;
        roomOptions.IsOpen = true;
        roomOptions.MaxPlayers = MAXPLAYERS;
        PhotonNetwork.CreateRoom(roomName, roomOptions, null);

    }

    //役割のフラグを変更する
    public void RoleSelect(bool role)
    {
        stage_num = 0;
        masterclient_flag = role;
        ClickedRoomBtn(roomName);
    }

    //ルームを作成する処理
    public void ClickedRoomBtn(string BtnName)
    {
        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");

        if (stage_num == 100)
        {
            foreach(var obj in roomBtnObjects)
            {
                obj.SetActive(false);
            }
            foreach(var obj in role_select_obj)
            {
                obj.SetActive(true);
            }
            roomName = BtnName;
        }
        else
        {
            List<string> roomName = new List<string>();
            Dictionary<string, int> roomInfo = new Dictionary<string, int>();
            bool createdRoom = false;
            foreach (RoomInfo room in PhotonNetwork.GetRoomList())
            {
                roomInfo.Add(room.Name, room.PlayerCount);
                Debug.Log("RoomName : " + room.name.ToString());
                Debug.Log("RoomPlayer : " + room.playerCount.ToString());
                Debug.Log("RoomMaxPlayer : " + room.maxPlayers.ToString());

            }
            foreach (string key in roomInfo.Keys)
            {
                if (key == BtnName)
                {
                    createdRoom = true;
                }
            }
            if (createdRoom)
            {
                if (roomInfo[BtnName] != MAXPLAYERS)
                {
                    PhotonNetwork.JoinRoom(BtnName);
                }
                else
                {
                    return;
                }
            }
            else if (!createdRoom)
            {
                RoomOptions roomOptions = new RoomOptions();
                roomOptions.IsVisible = true;
                roomOptions.IsOpen = true;
                roomOptions.MaxPlayers = MAXPLAYERS;
                //カスタムプロパティ
                ExitGames.Client.Photon.Hashtable customProp = new ExitGames.Client.Photon.Hashtable();
                customProp.Add("Tenpo_Value", 30);
                roomOptions.customRoomProperties = customProp;
                PhotonNetwork.CreateRoom(BtnName, roomOptions, null);
            }
            /*switch (BtnName)
            {

                case "RoomBtn_Room01":
                    {

                        break;
                    }
            }*/
        }
    }

    void OnJoinedLobby()
    {
        Debug.Log("In?");
        for (int i = 0; i < roomBtnObjects.Length; i++)
        {
            roomBtnObjects[i].SetActive(true);
        }
        JoinedLobby = true;
    }

    void OnLeftLobby()
    {
        for (int i = 0; i < roomBtnObjects.Length; i++)
        {
            roomBtnObjects[i].SetActive(false);
        }
        JoinedLobby = false;
        loginBtn.SetActive(true);
        localBtn.SetActive(true);
        logoutBtn.SetActive(false);
        Debug.Log("LeftLobby");
    }

    void OnJoinedRoom() // Room参加時に呼び出し
    {
        Debug.Log("Join!!");
        PhotonNetwork.isMessageQueueRunning = false;
        if(stage_num == 0)
            loadingScene.LoadVibeManScene();
        else if(stage_num == 1)
            loadingScene.LoadSessionManScene();
        JoinedLobby = true;
    }

    //接続失敗処理
    #region
    void OnFailedToConnectToPhoton() // 接続失敗時
    {
        errorText.text = "This PC cannot connect to EyeMoT server.";
    }
    void OnConnectionFail()
    {
        errorText.text = "This PC cannot connect to EyeMoT server.";
    }
    #endregion

    void OnReceivedRoomListUpdate() // Lobby内のRoomが更新されたときに呼び出し
    {
        Dictionary<string, int> roomInfo = new Dictionary<string, int>();
        //Dictionary<string, int> roomInfo = new Dictionary<string, int>();

        List<Image> btnImages = new List<Image>(roomBtnImages);
        List<Button> btn = new List<Button>(roomBtn);
        List<int> playerNum = new List<int>();
        for (int i = 0; i < roomBtnObjects.Length; i++)
        {
            playerNum.Add(0);
        }
        foreach (RoomInfo room in PhotonNetwork.GetRoomList())
        {
            roomInfo.Add(room.Name, room.PlayerCount);
        }
        foreach (string key in roomInfo.Keys)
        {
            switch (key)
            {
                case "Room01":
                    {
                        if (roomInfo[key] == 1)
                        {
                            roomBtn[0].interactable = true;
                            roomBtnImages[0].color = waitColor;
                            playerNum[0] = roomInfo[key];
                        }
                        else if (roomInfo[key] > 1)
                        {
                            //roomBtn[0].interactable = false;
                            //roomBtnImages[0].color = maxColor;
                            roomBtnImages[0].color = waitColor;
                            playerNum[0] = roomInfo[key];
                        }

                        for (int i = 0; i < btn.Count; i++)
                        {
                            if (btn[i] == roomBtn[0])
                            {
                                btn.RemoveAt(i);
                                btnImages.RemoveAt(i);
                            }
                        }
                        break;
                    }
                case "Room02":
                    {
                        if (roomInfo[key] == 1)
                        {
                            roomBtn[1].interactable = true;
                            roomBtnImages[1].color = waitColor;
                            playerNum[1] = roomInfo[key];
                        }
                        else if (roomInfo[key] > 1)
                        {
                            //roomBtn[1].interactable = false;
                            roomBtnImages[1].color =  waitColor;
                            playerNum[1] = roomInfo[key];
                        }
                        for (int i = 0; i < btn.Count; i++)
                        {
                            if (btn[i] == roomBtn[1])
                            {
                                btn.RemoveAt(i);
                                btnImages.RemoveAt(i);
                            }
                        }
                        break;
                    }
                case "Room03":
                    {
                        if (roomInfo[key] == 1)
                        {
                            roomBtn[2].interactable = true;
                            roomBtnImages[2].color = waitColor;
                            playerNum[2] = roomInfo[key];
                        }
                        else if (roomInfo[key] > 1)
                        {
                            //roomBtn[2].interactable = false;
                            roomBtnImages[2].color =  waitColor;
                            playerNum[2] = roomInfo[key];
                        }
                        for (int i = 0; i < btn.Count; i++)
                        {
                            if (btn[i] == roomBtn[2])
                            {
                                btn.RemoveAt(i);
                                btnImages.RemoveAt(i);
                            }
                        }
                        break;
                    }
                case "Room04":
                    {
                        if (roomInfo[key] == 1)
                        {
                            roomBtn[3].interactable = true;
                            roomBtnImages[3].color = waitColor;
                            playerNum[3] = roomInfo[key];
                        }
                        else if (roomInfo[key] > 1)
                        {
                            //roomBtn[3].interactable = false;
                            roomBtnImages[3].color = waitColor;
                            playerNum[3] = roomInfo[key];
                        }
                        for (int i = 0; i < btn.Count; i++)
                        {
                            if (btn[i] == roomBtn[3])
                            {
                                btn.RemoveAt(i);
                                btnImages.RemoveAt(i);
                            }
                        }
                        break;
                    }
                case "Room05":
                    {
                        if (roomInfo[key] == 1)
                        {
                            roomBtn[4].interactable = true;
                            roomBtnImages[4].color = waitColor;
                            playerNum[4] = roomInfo[key];
                        }
                        else if (roomInfo[key] > 1)
                        {
                            //roomBtn[4].interactable = false;
                            roomBtnImages[4].color =  waitColor;
                            playerNum[4] = roomInfo[key];
                        }
                        for (int i = 0; i < btn.Count; i++)
                        {
                            if (btn[i] == roomBtn[4])
                            {
                                btn.RemoveAt(i);
                                btnImages.RemoveAt(i);
                            }
                        }
                        break;
                    }
                case "Room06":
                    {
                        if (roomInfo[key] == 1)
                        {
                            roomBtn[5].interactable = true;
                            roomBtnImages[5].color = waitColor;
                            playerNum[5] = roomInfo[key];
                        }
                        else if (roomInfo[key] > 1)
                        {
                            //roomBtn[5].interactable = false;
                            roomBtnImages[5].color =  waitColor;
                            playerNum[5] = roomInfo[key];
                        }
                        for (int i = 0; i < btn.Count; i++)
                        {
                            if (btn[i] == roomBtn[5])
                            {
                                btn.RemoveAt(i);
                                btnImages.RemoveAt(i);
                            }
                        }
                        break;
                    }

            }
        }

        for (int i = 0; i < btn.Count; i++)
        {
            btn[i].interactable = true;
            btnImages[i].color = emptyColor;
        }
        //ルームの現在人数/最大人数
        for (int i = 0; i < roomBtnPlayerNumText.Length; i++)
        {
            roomBtnPlayerNumText[i].text = playerNum[i].ToString() + "/" + MAXPLAYERS;
        }
    }


    #region// 作成するパネル枚数の選択

    [SerializeField]
    private TMPro.TMP_Dropdown createnum_dropdown;
    //private List<string> createnum_list = new List<string>() {"4","8"};
    private List<string> createnum_list_08 = new List<string>() {"1","2","3", "4", "6" ,"8" };
    private List<string> createnum_list_04 = new List<string>() { "1", "2", "3", "4"};
    private const string createnum_select = "createnum_select";
    public static int createnumber;
    [SerializeField]
    private TMPro.TMP_Dropdown createnum_online_dropdown;
    private const string createnum_online_select = "createnum_online_select";
    public static int createnumber_online;

    public void SetDropDownOption(List<string> createnum_list)
    {
        createnum_dropdown.ClearOptions();
        createnum_dropdown.AddOptions(createnum_list);
        //createnum_dropdown.value = BayatGames.SaveGameFree.SaveGame.Load<int>(createnum_select,3);
        createnum_dropdown.value = 3;
        createnum_online_dropdown.ClearOptions();
        createnum_online_dropdown.AddOptions(new List<string>() { "4", "8" });
        //createnum_online_dropdown.value = BayatGames.SaveGameFree.SaveGame.Load<int>(createnum_select, 3);
        createnum_online_dropdown.value = 0;
        ChangeDropDownValue();
    }

    public void ChangeDropDownValue()
    {
        createnumber = createnum_dropdown.value;
        BayatGames.SaveGameFree.SaveGame.Save(createnum_select, createnum_dropdown.value);
        //createnumber_online = createnum_online_dropdown.value;
        BayatGames.SaveGameFree.SaveGame.Save(createnum_online_select, createnum_online_dropdown.value);
        //createnumber = int.Parse(createnum_list[createnum_dropdown.value]);
    }

    public void ReChangeList(string panel_ver)
    {
        /*
        if(panel_ver == "04")
        {
            if (BayatGames.SaveGameFree.SaveGame.Load<int>(createnum_select, 3) > 3)
                BayatGames.SaveGameFree.SaveGame.Save(createnum_select, 3);
            SetDropDownOption(createnum_list_04);
        }
        else if(panel_ver == "08")
        {
            SetDropDownOption(createnum_list_08);
        }
        */

        SetDropDownOption(createnum_list_08);
    }

    #endregion

    public void ExitButton()
    {
        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");
        Application.Quit();
    }

    void Buy_EyeMoTBoxButton_Init()
    {
        EyeMoTBoxBtn.onClick.AddListener(() =>
        {
            EyeMoTBoxDialog_Panel.SetActive(true);         
        });

        var btn = EyeMoTBoxDialog_Panel.GetComponentsInChildren<Button>();
        btn[0].onClick.AddListener(() =>
        {
            EyeMoTBoxDialog_Panel.SetActive(false);
            selectSE.Play();
        });
        btn[1].onClick.AddListener(() =>
        {
            Application.OpenURL("https://www.poran.net/ito/eyemot/eyemot_box");
            EyeMoTBoxDialog_Panel.SetActive(false);
            selectSE.Play();
        });

    }


}
