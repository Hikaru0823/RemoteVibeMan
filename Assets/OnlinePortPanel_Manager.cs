using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using System.IO;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.PlayerLoop;


public class OnlinePortPanel_Manager : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GraphicRaycaster raycaster;
    [SerializeField] private EventSystem eventSystem;
    private const int pin_startindex = 1;
    //[SerializeField]
    //private RectTransform parent_rt;
    [SerializeField]
    private GameObject parent_obj;
    [SerializeField]
    public GameObject setting_buttons;
    [SerializeField]
    public GameObject movesetting_buttons;
    [SerializeField]
    public GameObject dragmove_buttons;
    [SerializeField]
    public GameObject movereset_button;
    [SerializeField]
    private RectTransform setting_rt;
    [SerializeField]
    private GameObject setting_obj;
    private Vector3 firstpos_settingobj = new Vector3(0f, 0f, 0f);

    [SerializeField]
    private TMPro.TMP_Dropdown image_dropdown;
    [SerializeField]
    private GameObject parentimage_obj;
    private Vector3 firstscale_parentimage_obj;
    [SerializeField]
    private TextMeshProUGUI name_tmp;
    [SerializeField]
    private TextMeshProUGUI work_tmp;
    [SerializeField]
    private TMP_InputField work_custom_inputfield;
    private string pin_number;
    public int Pin_Number { get { return int.Parse(pin_number); } }

    [SerializeField]
    private TMPro.TMP_Dropdown work_dropdown;
    [SerializeField]
    private TMPro.TMP_Dropdown scale_dropdown;
    [SerializeField]
    private TMPro.TMP_Dropdown rotate_dropdown;
    [SerializeField]
    private TMPro.TMP_Dropdown opacity_dropdown;
    [SerializeField]
    private TMPro.TMP_Dropdown intraction_dropdown;

    //実行中のイメージ
    [SerializeField]
    private Image waku_under;
    [SerializeField]
    private Image waku_top;
    [SerializeField]
    private Image waku_left;
    [SerializeField]
    private Image waku_right;
    [SerializeField]
    private GameObject waku_select_obj;

    private bool rach_on_flag;

    //private GroupSessionLocal GSL;
    private OnlinePortPanelStates OPPS;
    private VibeManStates VMS;
    ParticleManager PM;

    private const float movelength = 10f;
    private Vector3 firstlocalscale;
    private Vector3 firstlocalposition;
    //private Vector3 old_scale;
    [SerializeField]
    private Transform[] movebutton_tr;

    public static int modeselect_flag;
    private bool enter_flag;
    private float time;
    [SerializeField]
    private Image dwell_image;

    //触れないことを表示する画像
    public Image lockImage;

    private const string pin_sprit = "on_pin_sprit_";//オンラインのパネルイメージはデフォが存在する
    private const string work_select = "on_work_select_";
    private const string scale_select = "on_scale_select_";
    private const string rotate_select = "on_rotate_select_";
    private const string move_select_x = "on_move_select_x_";
    private const string move_select_y = "on_move_select_y_";
    private string createnum_select;


    public int work_select_prop { get; private set; }//動作方法のプロパティ

    private List<string> name_list;
    //private bool firstload_flag;
    private string tex_name;

    [SerializeField]
    private TMPro.TextMeshProUGUI workingstate_tmp;

    [SerializeField]
    private RawImage user_rawimage;
    [SerializeField]
    private Sprite webcam_sprite;
    private PhotonVideoChatManager PVCM;

    //ちょい厄介な奴(ラッチ起動中でもタイマーも使えるようになれば用済み)
    private Image t_image;
    public Button this_btn;

    public bool RatchButtonIS_Playing { get; private set; } = false;

    private int select_webcam_device_number = 0;

    private Vector3 drag_button_pos;
    private Vector3 movereset_button_pos;

    public static bool GeneralButtonIS_Playing = false;

    /// <summary>
    /// 最大化したときの枠を表示する
    /// </summary>
    [SerializeField]
    private GameObject button_max_waku;

    //受信側なら押せなくする
    public bool online_state_receve_flag { get; set; } = false;

    private bool isEnter = false;

    private void Awake()
    {
        NTPTime.TryGet(out DateTime utcNow);
        //設定ボタンが有効になったときに、同時に有効にするオブジェクト
        movereset_button.GetComponent<Button>().onClick.AddListener(() => DefaultPosition_Button());
        movereset_button.SetActive(false);
        setting_buttons.GetComponent<PanelSetting_OnEnableCheck>().setting_set_obj_list = new List<GameObject>(2) { movereset_button };
        //-----------------------------------------------------------
        StartCoroutine(SetOptionSEtoButton());
    }

    /// <summary>
    /// プリセットパネル以下のすべてのボタンに効果音を付ける
    /// </summary>
    /// <returns></returns>
    IEnumerator SetOptionSEtoButton()
    {
        var aud = GameObject.FindGameObjectWithTag("Button_SE").GetComponent<AudioSource>();
        var btn = setting_buttons.GetComponentsInChildren<UnityEngine.UI.Button>();
        foreach (var _b in btn)
        {
            _b.onClick.AddListener(() => aud.PlayOneShot(aud.clip));
        }
        movereset_button.GetComponent<Button>().onClick.AddListener(() => aud.PlayOneShot(aud.clip));

        //delete_buttons
        yield return null;
    }

    // Start is called before the first frame update
    void Start()
    {
        eventSystem = GameObject.Find("EventSystem").GetComponent<EventSystem>();
        raycaster = GameObject.Find("Canvas").GetComponent<GraphicRaycaster>();
        t_image = GetComponentInChildren<Image>();
        rach_on_flag = false;
        createnum_select = TitleManager.createnumber.ToString() + "_";
        firstlocalposition = parent_obj.transform.localPosition;
        firstscale_parentimage_obj = parentimage_obj.transform.localScale;
        firstlocalscale = parent_obj.transform.localScale;
        var old_scale = movesetting_buttons.transform.localScale;
        //var old_scale = movesetting_buttons.transform.localScale;
        setting_buttons.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        float pow = setting_buttons.transform.localScale.x / parent_obj.transform.localScale.x;
        setting_buttons.transform.localScale = new Vector3(setting_buttons.transform.localScale.x / parent_obj.transform.localScale.x, setting_buttons.transform.localScale.y / parent_obj.transform.localScale.y, setting_buttons.transform.localScale.z / parent_obj.transform.localScale.z);
        drag_button_pos = dragmove_buttons.transform.localPosition;
        dragmove_buttons.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        dragmove_buttons.transform.localScale = new Vector3(dragmove_buttons.transform.localScale.x / parent_obj.transform.localScale.x, dragmove_buttons.transform.localScale.y / parent_obj.transform.localScale.y, dragmove_buttons.transform.localScale.z / parent_obj.transform.localScale.z);
        dragmove_buttons.transform.localPosition = drag_button_pos * pow;
        movereset_button_pos = movereset_button.transform.localPosition;
        movereset_button.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        movereset_button.transform.localScale = new Vector3(movereset_button.transform.localScale.x / parent_obj.transform.localScale.x, movereset_button.transform.localScale.y / parent_obj.transform.localScale.y, movereset_button.transform.localScale.z / parent_obj.transform.localScale.z);
        movereset_button.transform.localPosition = movereset_button_pos * pow;

        //movesetting_buttons.transform.localScale = old_scale / setting_buttons.transform.localScale.x;
        name_tmp.gameObject.transform.localScale = new Vector3(2.1f * 1f, 2.1f * 1f, 2.1f * 1f);
        name_tmp.gameObject.transform.localScale = new Vector3(name_tmp.gameObject.transform.localScale.x / parent_obj.transform.localScale.x, name_tmp.gameObject.transform.localScale.y / parent_obj.transform.localScale.y, name_tmp.gameObject.transform.localScale.z / parent_obj.transform.localScale.z);
        work_tmp.gameObject.transform.localScale = new Vector3(2.1f * 1f, 2.1f * 1f, 2.1f * 1f);
        work_tmp.gameObject.transform.localScale = new Vector3(work_tmp.gameObject.transform.localScale.x / parent_obj.transform.localScale.x, work_tmp.gameObject.transform.localScale.y / parent_obj.transform.localScale.y, work_tmp.gameObject.transform.localScale.z / parent_obj.transform.localScale.z);
        //GSL = FindObjectOfType<GroupSessionLocal>();
        OPPS = FindObjectOfType<OnlinePortPanelStates>();
        VMS = FindObjectOfType<VibeManStates>();
        PVCM = FindObjectOfType<PhotonVideoChatManager>();
        PM = FindObjectOfType<ParticleManager>();
        this_btn = GetComponent<Button>();
        name_list = new List<string>();
        pin_number = (OPPS.pins + pin_startindex).ToString();
        OPPS.pins++;
        //RawImageをセット
        FindObjectOfType<PhotonVideoChatManager>().RawImageSet(int.Parse(pin_number), user_rawimage);
        user_rawimage.enabled = false;
        //image_dropdown.enabled = false;
        //parentimage_obj.GetComponent<Image>().enabled = false;
        //name_tmp.text = "No." + pin_number;
        ChangeImage_DropDown_First();
        ChangeWriteVibeMan_DropDown_First();
        ChangeScale_DropDown_First();
        ChangeRotate_DropDown_First();
        ChangeOpacity_DropDown_First();
        ChangeIntraction_DropDown_First();
        ChangeMovePositionSet();

        //ラインを引く用20210122
        OPPS.CardNumber_CardObject_Dic.Add("No." + pin_number, gameObject);
        //
    }

    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        isEnter = true;
        /*
        if (modeselect_flag == 0)
        {
            if (!OPPS.panelsetting_flag)
                enter_flag = true;
            time = 0f;
            dwell_image.fillAmount = 0f;
            //GetComponent<Image>().raycastTarget = true;
        }
        else if (modeselect_flag == 2)
        {
            //GetComponent<Image>().raycastTarget = false;
        }
        else if (modeselect_flag == 3)
        {
            //enter_flag = false;
            //GetComponent<Image>().raycastTarget = false;
        }
        */
    }

    //Detect when Cursor leaves the GameObject
    public void OnPointerExit(PointerEventData pointerEventData)
    {
        isEnter = false;
        /*
        if (modeselect_flag == 0)
        {
            enter_flag = false;
            time = 0f;
            dwell_image.fillAmount = 0f;
        }
        else if (modeselect_flag == 2)
        {

        }
        else if (modeselect_flag == 3)
        {

        }
        */
    }

    private void Update()
    {
        // キーボード対応
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            if(isEnter)
                ClickPinButton();
        }
        
        // Joypad対応
        if (Input.GetKeyDown(KeyCode.JoystickButton0) || // Aボタン (Xbox) / ×ボタン (PlayStation)
            Input.GetKeyDown(KeyCode.JoystickButton1) || // Bボタン (Xbox) / ○ボタン (PlayStation)
            Input.GetKeyDown(KeyCode.JoystickButton2) || // Xボタン (Xbox) / □ボタン (PlayStation)
            Input.GetKeyDown(KeyCode.JoystickButton3))   // Yボタン (Xbox) / △ボタン (PlayStation)
        {
            if(isEnter)
                ClickPinButton();
        }
    
    }

    private void FixedUpdate()
    {
        if (online_state_receve_flag)
        {

            if (!GeneralButtonIS_Playing)
            {
                if (VMS.RatchButtonIS_Playing)
                {
                    if (work_dropdown.value != 1 && work_dropdown.value != 2 && work_dropdown.value != 3)
                    {
                        //ラッチが起動中は、タイマー動作のボタンを押せないようにする
                        if (this_btn.interactable)
                            this_btn.interactable = false;
                    }
                }
            }
        }

        /*
        if (RatchButtonIS_Playing)
        {
            if (LocalPortPanel_Manager.modeselect_flag != 1)
            {
                if (work_dropdown.value != 1)
                {
                    if (t_image.raycastTarget)
                        t_image.raycastTarget = false;
                }
                else
                {
                    if (t_image.raycastTarget)
                        t_image.raycastTarget = true;
                }
            }
            else
            {
                if (t_image.raycastTarget)
                    t_image.raycastTarget = true;
            }
        }
        */
        /*
        if (enter_flag)
        {
            if (modeselect_flag == 0)
            {
                time += Time.deltaTime;
                dwell_image.fillAmount = time / OPPS.dwell_time;
                if (time >= OPPS.dwell_time)
                {
                    GetComponent<Button>().onClick.Invoke();
                    time = 0f;
                    dwell_image.fillAmount = 0f;
                }
            }
        }
        */
    }

    public void ChangeImage_DropDown_First()
    {

        //ドロップダウン
        image_dropdown.ClearOptions();
        //WebCam
        for (int i = 0; i < PVCM.webcam_length; i++)
        {
            image_dropdown.options.Add(new TMPro.TMP_Dropdown.OptionData(PVCM.webcamdevice_list[i], webcam_sprite));
        }
        image_dropdown.AddOptions(OPPS.op_data);

        int defalt_sprite_number = PVCM.webcam_length;
        var ops = image_dropdown.options;
        foreach (var op in ops)
        {
            name_list.Add(op.text);
            if (op.text == "ボタン")
            {
                defalt_sprite_number = ops.IndexOf(op);
            }
        }

        if (/*BayatGames.SaveGameFree.SaveGame.Load<string>(pin_sprit + createnum_select + pin_number.ToString())*/ OPPS.PSI.ImageName[int.Parse(pin_number) - pin_startindex] == null)
        {
            image_dropdown.value = defalt_sprite_number;
            /*
            foreach (var op in ops)
            {
                if(op.text == "ボタン")
                {
                    image_dropdown.value = ops.IndexOf(op);
                    break;
                }
            }
            */
            //image_dropdown.value = Random.Range(0, GSL.op_data.Count) + PVCM.webcam_length;
        }
        else
        {
            var name = OPPS.PSI.ImageName[int.Parse(pin_number) - pin_startindex];//BayatGames.SaveGameFree.Save<string>(pin_sprit+ createnum_select + pin_number.ToString());
            Debug.Log("LoadImageName" + name + ", PinNumber" + pin_number + ", StartValue" + (int.Parse(pin_number) - pin_startindex) + ", RResult" + OPPS.PSI.CreatePanelNumber);
            if (name_list.Contains(name))
            {
                var num = name_list.IndexOf(name);
                image_dropdown.value = num;
                //image_dropdown.value = defalt_sprite_number;
            }
            else
            {
                //image_dropdown.value = Random.Range(0, GSL.op_data.Count) + PVCM.webcam_length;
                image_dropdown.value = defalt_sprite_number;
            }
        }

        //ボタンのテクスチャを設定する
        ChangeImage_DropDown(image_dropdown);

        //ドロップダウンのコンポーネントにメソッドを定義
        image_dropdown.onValueChanged.AddListener(delegate
        {
            ChangeImage_DropDown(image_dropdown);
        });
    }

    private int save_webcamchoice = 100;
    //ドロップダウンの処理
    public void ChangeImage_DropDown(TMP_Dropdown drp)
    {
        PVCM.PlayerID_Remove(0, save_webcamchoice);

        if (PVCM.webcamdevice_list.Contains(drp.captionText.text))
        {
            //ローカルウェブカメラ
            //ボタンのテクスチャを設定する
            parentimage_obj.GetComponent<Image>().enabled = false;
            //ビデオチャット
            user_rawimage.enabled = true;
            PVCM.LocalWebCamera(select_webcam_device_number, false, int.Parse(pin_number));
            select_webcam_device_number = 404;
            select_webcam_device_number = PVCM.webcamdevice_list.IndexOf(drp.captionText.text);
            var tex = PVCM.LocalWebCamera(select_webcam_device_number, true, int.Parse(pin_number));
            var w = tex.width;
            var h = tex.height;
            //リサイズ
            firstscale_parentimage_obj = new Vector3(0.8f, 0.8f, 1.0f);
            if (w < h)
            {
                var s = (float)w / h;
                user_rawimage.gameObject.transform.localScale = new Vector3(firstscale_parentimage_obj.x * s, firstscale_parentimage_obj.y, 1f);
            }
            else
            {
                var s = (float)h / w;
                user_rawimage.gameObject.transform.localScale = new Vector3(firstscale_parentimage_obj.x, firstscale_parentimage_obj.y * s, 1f);
            }
            user_rawimage.texture = tex;
            //user_rawimage.material.mainTexture = tex;

            tex_name = drp.captionText.text;
            name_tmp.text = "No." + pin_number + ":" + tex_name;

            OPPS.PSI.ImageName[int.Parse(pin_number) - pin_startindex] = PVCM.webcamdevice_list[select_webcam_device_number];

        }
        else if (PVCM.rawimagename_list.Contains(drp.captionText.text))
        {

            var true_text = drp.captionText.text.Split('_')[0];
            var true_number = drp.captionText.text.Split('_')[1];
            //ボタンのテクスチャを設定する
            parentimage_obj.GetComponent<Image>().enabled = false;
            //ビデオチャット
            user_rawimage.enabled = true;
            PVCM.LocalWebCamera(select_webcam_device_number, false, int.Parse(pin_number));
            select_webcam_device_number = 404;

            var pl = PhotonNetwork.playerList;
            int player_id=0;
            foreach (var p in pl)
            {
                if(p.NickName == true_text)
                {
                    player_id = p.ID;
                    break;
                }
            }
            int pinnumber_devicenumber = (int.Parse(pin_number) * 10) + int.Parse(true_number);
            int playerid_devicenumber = player_id * 10 + int.Parse(true_number);
            PVCM.PlayerID_Set(playerid_devicenumber, pinnumber_devicenumber);
            save_webcamchoice = pinnumber_devicenumber;

            tex_name = drp.captionText.text;
            name_tmp.text = "No." + pin_number + ":" + tex_name;

            Debug.Log("Raw_Online" + true_text);
            Debug.Log("PVCM.webcamdevice_list.IndexOf(true_text)" + PVCM.webcamdevice_list.IndexOf(true_text));
            Debug.Log("pinnumber_devicenumber" + pinnumber_devicenumber);
            Debug.Log("PVCM.webcamdevice_list.IndexOf(true_text)" + PVCM.webcamdevice_list.IndexOf(true_text));
            Debug.Log("drp.captionText.text.Split('_')[1]" + drp.captionText.text.Split('_')[1]);

            OPPS.PSI.ImageName[int.Parse(pin_number) - pin_startindex] = PVCM.webcamdevice_list[select_webcam_device_number];
        }
        else
        {
            //ビデオチャット
            //PVCM.PlayerID_Remove(0, (int.Parse(pin_number) * 10 + save_webcamchoice));

            user_rawimage.enabled = false;
            PVCM.LocalWebCamera(select_webcam_device_number, false, int.Parse(pin_number));
            select_webcam_device_number = 404;

            var true_value = drp.value;

            //ボタンのテクスチャを設定する
            parentimage_obj.GetComponent<Image>().enabled = true;
            parentimage_obj.GetComponent<Image>().sprite = OPPS.texture_dic[name_list[true_value]];

            tex_name = drp.captionText.text;
            name_tmp.text = "No." + pin_number + ":" + tex_name;

            //リサイズ
            Debug.Log("GSL.texture_list[true_value]" + OPPS.texture_dic[name_list[true_value]].texture.width + ":" + OPPS.texture_dic[name_list[true_value]].texture.height);
            firstscale_parentimage_obj = new Vector3(0.8f, 0.8f, 1.0f);
            if (OPPS.texture_dic[name_list[true_value]].texture.width < OPPS.texture_dic[name_list[true_value]].texture.height)
            {
                var s = (float)OPPS.texture_dic[name_list[true_value]].texture.width / OPPS.texture_dic[name_list[true_value]].texture.height;
                parentimage_obj.transform.localScale = new Vector3(firstscale_parentimage_obj.x * s, firstscale_parentimage_obj.y, 1f);
            }
            else
            {
                var s = (float)OPPS.texture_dic[name_list[true_value]].texture.height / OPPS.texture_dic[name_list[true_value]].texture.width;
                parentimage_obj.transform.localScale = new Vector3(firstscale_parentimage_obj.x, firstscale_parentimage_obj.y * s, 1f);
            }

            OPPS.PSI.ImageName[int.Parse(pin_number) - pin_startindex] = name_list[true_value];//BayatGames.SaveGameFree.SaveGame.Save(pin_sprit + createnum_select + pin_number.ToString(), name_list[true_value]);

            Debug.Log("ImageDropdown" + drp.value + ", Name : " + name_list[true_value]);
        }


        //name_tmp.text = pin_number;

    }

    /// <summary>
    /// ビデオチャットを追加する(今はコメントアウト)
    /// </summary>
    public void AddImage_DropdownIsVideoChat(string name, Sprite sp)
    {
        image_dropdown.options.Add(new TMP_Dropdown.OptionData(name,sp));
    }

    public void ChangeWriteVibeMan_DropDown_First()
    {
        //ドロップダウン
        work_dropdown.ClearOptions();
        work_dropdown.AddOptions(OPPS.vibework_list);
        work_dropdown.value = int.Parse(OPPS.PSI.WorkNumber[int.Parse(pin_number) - pin_startindex]);//BayatGames.SaveGameFree.SaveGame.Load<int>(work_select + createnum_select + pin_number.ToString(), 0);
        //ボタンのコンポーネントにメソッドを定義
        parent_obj.GetComponent<Button>().onClick.AddListener(() =>
        {
            ClickPinButton();
        });
        //ドロップダウンのコンポーネントにメソッドを定義
        work_dropdown.onValueChanged.AddListener(delegate
        {
            ChangeWriteVibeMan_DropDown(work_dropdown);
        });
        work_tmp.text = work_arry[work_dropdown.value];
        if (work_dropdown.value == 5)//カスタムタイマーの時
        {
            var shotTime = XMLManager.XML_ShotTime_Read(99);
            work_dropdown.captionText.text = "sec(カスタム)";
            work_dropdown.captionText.alignment = TMPro.TextAlignmentOptions.Right;
            work_custom_inputfield.gameObject.SetActive(true);
            work_tmp.text = "タイマー " + shotTime + " s";
            work_custom_inputfield.text = shotTime.ToString();
        }
        work_select_prop = work_dropdown.value;
    }

    private string[] work_arry = new string[10]{ "ワンショット 0.1s", "ラッチ", "ラッチ(点滅)", "ロールオーバー" ,"タイマー カスタム", "タイマー 1s", "タイマー 5s", "タイマー 10s", "タイマー 30s", "タイマー 1min" };
    //ドロップダウンの処理
    public void ChangeWriteVibeMan_DropDown(TMP_Dropdown drp)
    {
        OPPS.PSI.WorkNumber[int.Parse(pin_number) - pin_startindex] = drp.value.ToString();//BayatGames.SaveGameFree.SaveGame.Save(work_select + createnum_select + pin_number.ToString(), drp.value);
        work_tmp.text = work_arry[drp.value];
        work_select_prop = work_dropdown.value;
        if (work_arry[drp.value] == "タイマー カスタム")//ユーザーが指定出来るようにする
        {
            work_dropdown.captionText.text = "sec(カスタム)";
            work_dropdown.captionText.alignment = TMPro.TextAlignmentOptions.Right;
            work_custom_inputfield.gameObject.SetActive(true);
            var shotTime = XMLManager.XML_ShotTime_Read(99);
            work_tmp.text = "タイマー " + shotTime + " s";
            work_custom_inputfield.text = shotTime.ToString();
        }
        else
        {
            work_dropdown.captionText.alignment = TMPro.TextAlignmentOptions.Left;
            work_custom_inputfield.gameObject.SetActive(false);
        }

        if (OnlinePortPanel_Manager.modeselect_flag == 1)
        {
            MouseOver_WorkingText(true);
        }
    }

    //カスタムタイマーの入力フィールドの値の保存
    public void CustomShotSaveToXML(string value)
    {
        if (float.TryParse(value, out float shotTime))
        {
            //XMLに保存
            XMLManager.XML_ShotTime_Write(99, value);
            work_dropdown.options[4].text = "" + " " + value + " sec(カスタム)";
            work_tmp.text = "タイマー " + value + " s";
        }
        else
        {
            var pastshotTime = XMLManager.XML_ShotTime_Read(99);
            work_custom_inputfield.text = pastshotTime.ToString();
        }
    }

    //マウスオーバーになったときの動き方のテキスト表示
    public void MouseOver_WorkingText(bool which)
    {
        work_tmp.text = work_arry[work_dropdown.value];

        /*
        if (which)
        {
            //マウスオーバーが有効となるとき
            work_tmp.text = "マウスオーバー";
        }
        else
        {
            //マウスオーバーが無効となるとき
            work_tmp.text = work_arry[work_dropdown.value];
        }
        */
    }

    /// <summary>
    /// 動作のTMPを表示するか
    /// </summary>
    /// <param name="which"></param>
    public void WorkTMP_Change(bool which)
    {
        work_tmp.enabled = which;
    }

    //ボタンを押したときの処理の定義
    public void ClickPinButton()
    {
        
        Debug.Log("ButtonPush" + OPPS.panelsetting_flag);
        if (!OPPS.panelsetting_flag)
        {
            if(!VMS.master_is_me)
                return;
            string brank = ":";
            string next = "\n";
            // 現在の時間を取得
            //DateTime utc;
            //NTPTime.TryGet(out utc);
            // var jpTime = TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZoneInfo.Local);
            //  string formattedTime = string.Format("{0:hh\\:mm\\:ss}", jpTime.ToString("HH:mm:ss"));
            TimeSpan nowTime = DateTime.Now.TimeOfDay;
            string formattedTime = DateTime.Now.ToString("HH:mm:ss");
            /*
            if (OnlinePortPanel_Manager.modeselect_flag == 1)
            {

            }
            else
            {
                */
            if (work_dropdown.value == 0)
            {

                //OneShot
                //string pin = (GSL.panel_objs.IndexOf(obj) + pin_startindex).ToString();
                string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                string number = "8";
                string time = "100";
                string WriteMessage = number + brank + pin + brank + time + next;
                Debug.Log("WriteMessage" + WriteMessage);
                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "ワンショット", time, pin, formattedTime);
                StartCoroutine(VibeOn_So_Wait(0.5f, 0.5f));
                //StartCoroutine(VMS.Timer_WaitCorutine(float.Parse(time) / 1000f));
            }
            else if (work_dropdown.value == 1)
            {
                //ラッチ
                string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                string number = "7";
                string time = "0";
                string WriteMessage = number + brank + pin + next;
                Debug.Log("WriteMessage" + WriteMessage);
                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "ラッチ", time, pin, formattedTime);
                StartCoroutine(RachOn_So_Wait(1.0f, 1.0f));
            }
            else if (work_dropdown.value == 2)
            {
                //点滅
                string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                string number = "7";
                string time = "0";
                string WriteMessage = number + brank + pin + next;
                //Debug.Log("WriteMessage" + WriteMessage);
                //SerialManager.Write(WriteMessage);
                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "ラッチ(点滅)", time, pin, formattedTime);
                StartCoroutine(BlinkingOn_So_Wait(0.5f, 0.5f, false));
                //StartCoroutine(BlinkingOn_So_Wait(1.0f, 1.0f));
            }
            else if (work_dropdown.value == 3)
            {
                //マウスオーバーの時
                //ラッチ
                string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                string number = "7";
                string time = "0";
                string WriteMessage = number + brank + pin + next;
                Debug.Log("WriteMessage" + WriteMessage);
                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "ロールオーバー", time, pin, formattedTime);
                StartCoroutine(RachOn_So_Wait(1.0f, 1.0f));
            }
            else if (work_dropdown.value == 4)
            {
                //タイマー Custom
                //string pin = (GSL.panel_objs.IndexOf(obj) + pin_startindex).ToString();
                string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                string number = "8";
                var shotTime = float.Parse(XMLManager.XML_ShotTime_Read(99));
                string time = (shotTime * 1000).ToString("f0");
                string WriteMessage = number + brank + pin + brank + time + next;
                Debug.Log("WriteMessage" + WriteMessage);
                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "タイマー", time, pin, formattedTime);
                StartCoroutine(VibeOn_So_Wait(float.Parse(time) / 1000, 1f));
                //StartCoroutine(VMS.Timer_WaitCorutine(float.Parse(time) / 1000f));
            }
            else if (work_dropdown.value == 5)
            {
                //タイマー
                //string pin = (GSL.panel_objs.IndexOf(obj) + pin_startindex).ToString();
                string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                string number = "8";
                string time = "1000";
                string WriteMessage = number + brank + pin + brank + time + next;
                Debug.Log("WriteMessage" + WriteMessage);
                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "タイマー", time, pin, formattedTime);
                StartCoroutine(VibeOn_So_Wait(float.Parse(time) / 1000, 1.0f));
                // StartCoroutine(VMS.Timer_WaitCorutine(float.Parse(time) / 1000f));
            }
            else if (work_dropdown.value == 6)
            {
                //タイマー
                //string pin = (GSL.panel_objs.IndexOf(obj) + pin_startindex).ToString();
                string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                string number = "8";
                string time = "5000";
                string WriteMessage = number + brank + pin + brank + time + next;
                Debug.Log("WriteMessage" + WriteMessage);
                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "タイマー", time, pin, formattedTime);
                StartCoroutine(VibeOn_So_Wait(float.Parse(time) / 1000, 1.0f));
                //StartCoroutine(VMS.Timer_WaitCorutine(float.Parse(time) / 1000f));
            }
            else if (work_dropdown.value == 7)
            {
                //タイマー
                //string pin = (GSL.panel_objs.IndexOf(obj) + pin_startindex).ToString();
                string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                string number = "8";
                string time = "10000";
                string WriteMessage = number + brank + pin + brank + time + next;
                Debug.Log("WriteMessage" + WriteMessage);
                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "タイマー", time, pin, formattedTime);
                StartCoroutine(VibeOn_So_Wait(float.Parse(time) / 1000, 1.0f));
                //StartCoroutine(VMS.Timer_WaitCorutine(float.Parse(time) / 1000f));
            }
            else if (work_dropdown.value == 8)
            {
                //タイマー
                //string pin = (GSL.panel_objs.IndexOf(obj) + pin_startindex).ToString();
                string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                string number = "8";
                string time = "30000";
                string WriteMessage = number + brank + pin + brank + time + next;
                Debug.Log("WriteMessage" + WriteMessage);
                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "タイマー", time, pin, formattedTime);
                StartCoroutine(VibeOn_So_Wait(float.Parse(time) / 1000, 1.0f));
                //StartCoroutine(VMS.Timer_WaitCorutine(float.Parse(time) / 1000f));
            }
            else if (work_dropdown.value == 9)
            {
                //タイマー
                //string pin = (GSL.panel_objs.IndexOf(obj) + pin_startindex).ToString();
                string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                string number = "8";
                string time = "60000";
                string WriteMessage = number + brank + pin + brank + time + next;
                Debug.Log("WriteMessage" + WriteMessage);
                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "タイマー", time, pin, formattedTime);
                StartCoroutine(VibeOn_So_Wait(float.Parse(time) / 1000, 1.0f));
                //StartCoroutine(VMS.Timer_WaitCorutine(float.Parse(time) / 1000f));
            }
            //}
            //音声が保存されているか確認する
            //OPPS.RecordChack(tex_name);
            /*
            //パーティクル再生
            StartCoroutine(PM.InstanceParticleObjectAndPlay(this.gameObject.transform.localPosition, scale_dropdown.value, gameObject, intraction_dropdown.value, false));
            */
        }
        else
        {
            //LinkLine
            Panel_LinkLine_Manager.Reset_LinkLineObject();
            StartCoroutine(Panel_LinkLine_Manager.CretateLinkLine());
        }
    }

    //無効時間的な
    public IEnumerator VibeOn_So_Wait(float wait_time, float maxtime)
    {
        //float maxtime = 1f;
        //GetComponent<Image>().raycastTarget = false;
        //GetComponent<Image>().raycastTarget = false;
        /*
        bool waku = waku_select_obj.GetComponent<Image>().enabled;
        //waku_select_obj.SetActive(false);
        waku_select_obj.GetComponent<Image>().enabled = (false);
        */
        //パーティクル再生
        StartCoroutine(PM.InstanceParticleObjectAndPlay(this.gameObject.transform.localPosition, scale_dropdown.value, gameObject, intraction_dropdown.value, false));

        GeneralButtonIS_Playing = true;
        OPPS.RecordChack(tex_name);
        workingstate_tmp.enabled = true;
        float wt = wait_time;
        workingstate_tmp.text = wt.ToString("F0");
        IEnumerator cor = null;
        int roop = (int)(wait_time / maxtime);
        for (int i = 0; i < roop; i++)
        {
            if (cor != null)
            {
                StopCoroutine(cor);
            }
            cor = ClickOn_Image(maxtime);
            StartCoroutine(cor);
            yield return new WaitForSeconds(maxtime);
            wt -= 1f;
            if (wt < 0f)
                wt = 0f;
            workingstate_tmp.text = wt.ToString("F0");
        }

        //VibeManStateでtrueにするからいらんかも
        //GetComponent<Image>().raycastTarget = true;
        workingstate_tmp.enabled = false;
        GeneralButtonIS_Playing = false;
        //this_btn.interactable = true;

        /*
        if (waku_select_obj.GetComponent<Image>().enabled)
            waku_select_obj.SetActive(true);
        else
            waku_select_obj.SetActive(false);
        */
        /*
        if (waku)
        {
            waku_select_obj.GetComponent<Image>().enabled = (true);
        }
        else
        {
            waku_select_obj.GetComponent<Image>().enabled = (false);
        }
        */
    }


    private IEnumerator RachOn_So_Wait_cor;
    private Color color_rach = new Color(255f / 255f, 40f / 255f, 127f / 255f);
    private Color color_vibe = new Color(30f / 255f, 255f / 255f, 203f / 255f);
    /// <summary>
    /// ラッチ用のやつ
    /// </summary>
    /// <param name="wait_time"></param>
    /// <param name="maxtime"></param>
    /// <returns></returns>
    public IEnumerator RachOn_So_Wait(float wait_time, float maxtime)
    {
        if (!rach_on_flag)
        {
            //パーティクル再生
            StartCoroutine(PM.InstanceParticleObjectAndPlay(this.gameObject.transform.localPosition, scale_dropdown.value, gameObject, intraction_dropdown.value, false));

            OPPS.RecordChack(tex_name);
            RatchButtonIS_Playing = true;
            yield return null;
            StartCoroutine(VMS.CheckRachButtonIsPlaying(gameObject));

            workingstate_tmp.enabled = true;
            workingstate_tmp.text = "動作中";
            //カラーチェンジ
            waku_left.color = color_rach;
            waku_right.color = color_rach;
            waku_top.color = color_rach;
            waku_under.color = color_rach;

            rach_on_flag = true;
            RachOn_So_Wait_cor = ClickOn_Image(maxtime);
            while (rach_on_flag)
            {
                RachOn_So_Wait_cor = ClickOn_Image(maxtime);
                yield return StartCoroutine(RachOn_So_Wait_cor);
            }

            //カラーチェンジ
            waku_left.color = color_vibe;
            waku_right.color = color_vibe;
            waku_top.color = color_vibe;
            waku_under.color = color_vibe;
        }
        else
        {

            RatchButtonIS_Playing = false;

            rach_on_flag = false;
            workingstate_tmp.enabled = false;
            workingstate_tmp.text = "";
            //StopCoroutine(RachOn_So_Wait_cor);
            yield return null;
            StartCoroutine(VMS.CheckRachButtonIsPlaying(gameObject));

        }

    }

    private bool blinking_bool = false;
    /// <summary>
    /// 点滅用のやつ
    /// </summary>
    /// <param name="wait_time"></param>
    /// <param name="maxtime"></param>
    /// <returns></returns>
    public IEnumerator BlinkingOn_So_Wait(float wait_time, float maxtime, bool write_flag)
    {
        Debug.Log("Blinking");

        if (!blinking_bool)
        {
            //パーティクル再生
            StartCoroutine(PM.InstanceParticleObjectAndPlay(this.gameObject.transform.localPosition, scale_dropdown.value, gameObject, intraction_dropdown.value, false));

            OPPS.RecordChack(tex_name);
            blinking_bool = true;
            string brank = ":";
            string next = "\n";
            string pin = (int.Parse(pin_number) + pin_startindex).ToString();
            string number = "7";
            string WriteMessage = number + brank + pin + next;
            Debug.Log("WriteMessage" + WriteMessage);

            RatchButtonIS_Playing = true;
            //GeneralButtonIS_Playing = true;
            yield return null;
            StartCoroutine(VMS.CheckRachButtonIsPlaying(gameObject));

            rach_on_flag = true;

            workingstate_tmp.enabled = true;
            workingstate_tmp.text = "動作中";
            //カラーチェンジ
            waku_left.color = color_rach;
            waku_right.color = color_rach;
            waku_top.color = color_rach;
            waku_under.color = color_rach;

            RachOn_So_Wait_cor = ClickOn_Image(maxtime);
            #if !UNITY_WEBGL
            while (blinking_bool)
            {
                RachOn_So_Wait_cor = ClickOn_Image(maxtime);
                if (write_flag)
                    SerialManager.Write(WriteMessage);
                Debug.Log("WriteMessage" + WriteMessage);
                rach_on_flag = true;
                StartCoroutine(RachOn_So_Wait_cor);
                yield return new WaitForSeconds(maxtime);
                if (write_flag)
                    SerialManager.Write(WriteMessage);
                Debug.Log("WriteMessage" + WriteMessage);
                rach_on_flag = false;
                StartCoroutine(RachOn_So_Wait_cor);
                yield return new WaitForSeconds(maxtime);
            }
            #endif

            //カラーチェンジ
            waku_left.color = color_vibe;
            waku_right.color = color_vibe;
            waku_top.color = color_vibe;
            waku_under.color = color_vibe;

            //t_image.raycastTarget = true;
        }
        else
        {
            RatchButtonIS_Playing = false;

            blinking_bool = false;
            //rach_on_flag = false;
            workingstate_tmp.enabled = false;
            workingstate_tmp.text = "";

            yield return null;
            StartCoroutine(VMS.CheckRachButtonIsPlaying(gameObject));
        }

    }

    private IEnumerator ClickOn_Image(float maxtime)
    {


        //float maxtime = 1f;
        float maxtime_half = maxtime / 2;

        float time = 0f;
        while (true)
        {
            time += Time.deltaTime;

            if (time <= maxtime_half)
            {
                if (waku_left.fillOrigin != 0)
                {
                    waku_left.fillOrigin = 0;
                    waku_right.fillOrigin = 1;
                    waku_top.fillOrigin = 0;
                    waku_under.fillOrigin = 1;
                }

                waku_left.fillAmount = time / maxtime_half;
                waku_right.fillAmount = time / maxtime_half;
                waku_top.fillAmount = time / maxtime_half;
                waku_under.fillAmount = time / maxtime_half;
            }
            else
            {
                if (waku_left.fillOrigin != 1)
                {
                    waku_left.fillOrigin = 1;
                    waku_right.fillOrigin = 0;
                    waku_top.fillOrigin = 1;
                    waku_under.fillOrigin = 0;
                }

                waku_left.fillAmount = 1f - ((time - maxtime_half) / maxtime_half);
                waku_right.fillAmount = 1f - ((time - maxtime_half) / maxtime_half);
                waku_top.fillAmount = 1f - ((time - maxtime_half) / maxtime_half);
                waku_under.fillAmount = 1f - ((time - maxtime_half) / maxtime_half);
                if (time >= maxtime)
                {
                    break;
                }
            }
            yield return null;
        }

    }

    public void ChangeScale_DropDown_First()
    {
        //ドロップダウン
        scale_dropdown.ClearOptions();
        scale_dropdown.AddOptions(OPPS.panelscale_list);
        scale_dropdown.value = int.Parse(OPPS.PSI.ScaleNumber[int.Parse(pin_number) - pin_startindex]);
        if(int.Parse(OPPS.PSI.ScaleNumber[int.Parse(pin_number) - pin_startindex]) == 0) //「最小」の時はDropDownのValueに変更がないため、セーブデータが反映されない。
            ChangeScale();
    }

    public void ChangeRotate_DropDown_First()
    {
        //ドロップダウン
        rotate_dropdown.ClearOptions();
        rotate_dropdown.AddOptions(OPPS.panelrotate_list);
        rotate_dropdown.value = int.Parse(OPPS.PSI.RotateNumber[int.Parse(pin_number) - pin_startindex]);
    }

    public void ChangeOpacity_DropDown_First()
    {
        //ドロップダウン
        opacity_dropdown.ClearOptions();
        opacity_dropdown.AddOptions(OPPS.panelopacity_list);
        opacity_dropdown.value = int.Parse(OPPS.PSI.OpacityNumber[int.Parse(pin_number) - pin_startindex]);//BayatGames.SaveGameFree.SaveGame.Load<int>(rotate_select + createnum_select + pin_number.ToString(), 0);
    }

    public void ChangeIntraction_DropDown_First()
    {
        intraction_dropdown.ClearOptions();
        intraction_dropdown.AddOptions(PM.dropdown_list);
        intraction_dropdown.value = int.Parse(OPPS.PSI.ParticleNumber[int.Parse(pin_number) - pin_startindex]);
        intraction_dropdown.onValueChanged.AddListener(delegate
        {
            ChangeIntraction();
        });
        /*
        //トグル
        intraction_reject_toggle.isOn = System.Convert.ToBoolean(GSL.PSI.ParticleRejectFlag[int.Parse(pin_number) - pin_startindex]);
        intraction_reject_toggle.onValueChanged.AddListener(delegate
        {
            ChangeIntraction();
        });
        */
    }

    public void ChangeMovePositionSet()
    {
        /*
        //x軸移動
        int x_ = BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_x + createnum_select + pin_number.ToString(), 0);
        int y_ = BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_y + createnum_select + pin_number.ToString(), 0);
        parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x + (movelength * x_), parent_obj.transform.localPosition.y + (movelength * y_), parent_obj.transform.localPosition.z);
        */
        //x軸移動
        float x_ = float.Parse(OPPS.PSI.MoveNumber_X[int.Parse(pin_number) - pin_startindex]);//BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_x + createnum_select + pin_number.ToString(), 0);
        if (x_ == 0f)
            x_ = parent_obj.transform.localPosition.x;
        float y_ = float.Parse(OPPS.PSI.MoveNumber_Y[int.Parse(pin_number) - pin_startindex]);//BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_y + createnum_select + pin_number.ToString(), 0);
        if (y_ == 0f)
            y_ = parent_obj.transform.localPosition.y;
        //parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x + (movelength * x_), parent_obj.transform.localPosition.y + (movelength * y_), parent_obj.transform.localPosition.z);
        parent_obj.transform.localPosition = new Vector3(x_, y_, parent_obj.transform.localPosition.z);

    }

    public void MovePanel(int num)
    {
        switch (num)
        {
            /*
            case 0:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x + movelength, parent_obj.transform.localPosition.y, parent_obj.transform.localPosition.z);
                int x_ = BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_x + createnum_select + pin_number.ToString(), 0);
                BayatGames.SaveGameFree.SaveGame.Save(move_select_x + createnum_select + pin_number.ToString(), (x_ + 1));
                break;
            case 1:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x - movelength, parent_obj.transform.localPosition.y, parent_obj.transform.localPosition.z);
                x_ = BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_x + createnum_select + pin_number.ToString(), 0);
                BayatGames.SaveGameFree.SaveGame.Save(move_select_x + createnum_select + pin_number.ToString(), (x_ - 1));
                break;
            case 2:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x, parent_obj.transform.localPosition.y + movelength, parent_obj.transform.localPosition.z);
                int y_ = BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_y + createnum_select + pin_number.ToString(), 0);
                BayatGames.SaveGameFree.SaveGame.Save(move_select_y + createnum_select + pin_number.ToString(), (y_ + 1));
                break;
            case 3:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x, parent_obj.transform.localPosition.y - movelength, parent_obj.transform.localPosition.z);
                y_ = BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_y + createnum_select + pin_number.ToString(), 0);
                BayatGames.SaveGameFree.SaveGame.Save(move_select_y + createnum_select + pin_number.ToString(), (y_ - 1));
                break;
            */
            case 0:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x + movelength, parent_obj.transform.localPosition.y, parent_obj.transform.localPosition.z);
                //int x_ = int.Parse(GSL.PSI.MoveNumber_X[int.Parse(pin_number) - pin_startindex]); //BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_x + createnum_select + pin_number.ToString(), 0);
                OPPS.PSI.MoveNumber_X[int.Parse(pin_number) - pin_startindex] = parent_obj.transform.localPosition.x.ToString();//(x_ +1).ToString();
                //Debug.Log("x_" + x_);
                //BayatGames.SaveGameFree.SaveGame.Save(move_select_x + createnum_select + pin_number.ToString(), (x_ + 1));
                break;
            case 1:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x - movelength, parent_obj.transform.localPosition.y, parent_obj.transform.localPosition.z);
                //x_ = int.Parse(GSL.PSI.MoveNumber_X[int.Parse(pin_number) - pin_startindex]); //BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_x + createnum_select + pin_number.ToString(), 0);
                OPPS.PSI.MoveNumber_X[int.Parse(pin_number) - pin_startindex] = parent_obj.transform.localPosition.x.ToString();//(x_ -1).ToString();
                //Debug.Log("x_" + x_);
                //BayatGames.SaveGameFree.SaveGame.Save(move_select_x + createnum_select + pin_number.ToString(), (x_ - 1));
                break;
            case 2:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x, parent_obj.transform.localPosition.y + movelength, parent_obj.transform.localPosition.z);
                //int y_ = int.Parse(GSL.PSI.MoveNumber_Y[int.Parse(pin_number) - pin_startindex]); //BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_y + createnum_select + pin_number.ToString(), 0);
                OPPS.PSI.MoveNumber_Y[int.Parse(pin_number) - pin_startindex] = parent_obj.transform.localPosition.y.ToString();
                //Debug.Log("y_" + y_);
                //BayatGames.SaveGameFree.SaveGame.Save(move_select_y + createnum_select + pin_number.ToString(), (y_ + 1));
                break;
            case 3:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x, parent_obj.transform.localPosition.y - movelength, parent_obj.transform.localPosition.z);
                //y_ = int.Parse(GSL.PSI.MoveNumber_Y[int.Parse(pin_number) - pin_startindex]); //BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_y + createnum_select + pin_number.ToString(), 0);
                OPPS.PSI.MoveNumber_Y[int.Parse(pin_number) - pin_startindex] = parent_obj.transform.localPosition.y.ToString();
                //Debug.Log("y_" + y_);
                //BayatGames.SaveGameFree.SaveGame.Save(move_select_y + createnum_select + pin_number.ToString(), (y_ - 1));
                break;
            case 4:
                //自由移動のやつ
                OPPS.PSI.MoveNumber_X[int.Parse(pin_number) - pin_startindex] = parent_obj.transform.localPosition.x.ToString();//(x_ -1).ToString();
                OPPS.PSI.MoveNumber_Y[int.Parse(pin_number) - pin_startindex] = parent_obj.transform.localPosition.y.ToString();
                break;


        }
        //マウスオーバーの再計算
        GetComponent<ButtonMouseOver>().ScaleChanging();
        StartCoroutine(OPPS.EveryTime_SetPriset());
        //LinkLine
        Panel_LinkLine_Manager.Reset_LinkLineObject();
        StartCoroutine(Panel_LinkLine_Manager.CretateLinkLine());
    }

    /// <summary>
    /// ドラッグして動かすボタンが押されたとき
    /// MixPanelのDrag_MoveButtonにイベント張り付け済み
    /// </summary>
    /// <param name="layerIndex"></param>
    public void OnDragMove()
    {
        Panel_LinkLine_Manager.Reset_LinkLineObject();
    }

    public void ChangeScale()
    {
        var maxScale = 6; // 最大時の倍率をさらに上げる
        if(scale_dropdown.value == 4)
            parent_obj.transform.localScale = firstlocalscale * (0.5f + (0.25f * maxScale));
        else
            parent_obj.transform.localScale = firstlocalscale * (0.5f + (0.25f * scale_dropdown.value));
        //old_scale = movesetting_buttons.transform.localScale;
        //var old_scale = movesetting_buttons.transform.localScale;
        setting_buttons.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        float pow = setting_buttons.transform.localScale.x / parent_obj.transform.localScale.x;
        setting_buttons.transform.localScale = new Vector3(setting_buttons.transform.localScale.x / parent_obj.transform.localScale.x, setting_buttons.transform.localScale.y / parent_obj.transform.localScale.y, setting_buttons.transform.localScale.z / parent_obj.transform.localScale.z);
        //movesetting_buttons.transform.localScale = old_scale / setting_buttons.transform.localScale.x;
        dragmove_buttons.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        dragmove_buttons.transform.localScale = new Vector3(dragmove_buttons.transform.localScale.x / parent_obj.transform.localScale.x, dragmove_buttons.transform.localScale.y / parent_obj.transform.localScale.y, dragmove_buttons.transform.localScale.z / parent_obj.transform.localScale.z);
        dragmove_buttons.transform.localPosition = drag_button_pos * pow;
        movereset_button.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        movereset_button.transform.localScale = new Vector3(movereset_button.transform.localScale.x / parent_obj.transform.localScale.x, movereset_button.transform.localScale.y / parent_obj.transform.localScale.y, movereset_button.transform.localScale.z / parent_obj.transform.localScale.z);
        movereset_button.transform.localPosition = movereset_button_pos * pow;
        //最大化したときの枠を表示
        button_max_waku.transform.localScale = firstlocalscale * (0.5f + (0.25f * 4)) / (parent_obj.transform.localScale.x * setting_buttons.transform.localScale.x);

        name_tmp.gameObject.transform.localScale = new Vector3(2.1f * 1f, 2.1f * 1f, 2.1f * 1f);
        name_tmp.gameObject.transform.localScale = new Vector3(name_tmp.gameObject.transform.localScale.x / parent_obj.transform.localScale.x, name_tmp.gameObject.transform.localScale.y / parent_obj.transform.localScale.y, name_tmp.gameObject.transform.localScale.z / parent_obj.transform.localScale.z);
        work_tmp.gameObject.transform.localScale = new Vector3(2.1f * 1f, 2.1f * 1f, 2.1f * 1f);
        work_tmp.gameObject.transform.localScale = new Vector3(work_tmp.gameObject.transform.localScale.x / parent_obj.transform.localScale.x, work_tmp.gameObject.transform.localScale.y / parent_obj.transform.localScale.y, work_tmp.gameObject.transform.localScale.z / parent_obj.transform.localScale.z);

        if(scale_dropdown.value == 4)
            OPPS.PSI.ScaleNumber[int.Parse(pin_number) - pin_startindex] = maxScale.ToString();
        else
            OPPS.PSI.ScaleNumber[int.Parse(pin_number) - pin_startindex] = scale_dropdown.value.ToString();//BayatGames.SaveGameFree.SaveGame.Save(scale_select + createnum_select + pin_number.ToString(), scale_dropdown.value);
        Debug.Log("scaledrop" + scale_dropdown.value);

        //マウスオーバーの再計算
        GetComponent<ButtonMouseOver>().ScaleChanging();
        StartCoroutine(OPPS.EveryTime_SetPriset());
    }

    public void ChangeRotate()
    {
        /*
        panelrotate_list.Add("0度");
        panelrotate_list.Add("90度");
        panelrotate_list.Add("180度");
        panelrotate_list.Add("270度");
        panelrotate_list.Add("左右反転");
        panelrotate_list.Add("上下反転");
        */

        switch (rotate_dropdown.value)
        {
            case 0:
                parentimage_obj.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
                break;
            case 1:
                parentimage_obj.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                break;
            case 2:
                parentimage_obj.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
                break;
            case 3:
                parentimage_obj.transform.localRotation = Quaternion.Euler(0f, 0f, 270f);
                break;
            case 4:
                parentimage_obj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                break;
            case 5:
                parentimage_obj.transform.localRotation = Quaternion.Euler(180f, 0f, 0f);
                break;
        }

        OPPS.PSI.RotateNumber[int.Parse(pin_number) - pin_startindex] = rotate_dropdown.value.ToString();//BayatGames.SaveGameFree.SaveGame.Save(rotate_select + createnum_select + pin_number.ToString(), rotate_dropdown.value);
        StartCoroutine(OPPS.EveryTime_SetPriset());
    }

    public void DefaultButton()
    {
        scale_dropdown.value = 2;
        OPPS.PSI.MoveNumber_X[int.Parse(pin_number) - pin_startindex] = 0.ToString();//BayatGames.SaveGameFree.SaveGame.Save(move_select_x + createnum_select + pin_number.ToString(), 0);
        OPPS.PSI.MoveNumber_Y[int.Parse(pin_number) - pin_startindex] = 0.ToString();//BayatGames.SaveGameFree.SaveGame.Save(move_select_y + createnum_select + pin_number.ToString(), 0);
        parent_obj.transform.localPosition = firstlocalposition;
        //マウスオーバーの再計算
        GetComponent<ButtonMouseOver>().ScaleChanging();
        StartCoroutine(OPPS.EveryTime_SetPriset());
    }

    public void ChangeOpacity()
    {
        float opacity = 0f;
        switch (opacity_dropdown.value)
        {
            case 0:
                opacity = 1f;
                break;
            case 1:
                opacity = 0.5f;
                break;
            case 2:
                opacity = 0f;
                break;
        }

        var _image = this.gameObject.GetComponentInChildren<Image>();
        _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, opacity);
        var p_image = parentimage_obj.GetComponent<Image>();
        p_image.color = new Color(p_image.color.r, p_image.color.g, p_image.color.b, opacity);
        user_rawimage.color = new Color(user_rawimage.color.r, user_rawimage.color.g, user_rawimage.color.b, opacity);
        OPPS.PSI.OpacityNumber[int.Parse(pin_number) - pin_startindex] = opacity_dropdown.value.ToString();//BayatGames.SaveGameFree.SaveGame.Save(scale_select + createnum_select + pin_number.ToString(), scale_dropdown.value);
        StartCoroutine(OPPS.EveryTime_SetPriset());
    }

    public void ChangeIntraction()
    {
        OPPS.PSI.ParticleNumber[int.Parse(pin_number) - pin_startindex] = intraction_dropdown.value.ToString();
        //GSL.PSI.ParticleRejectFlag[int.Parse(pin_number) - pin_startindex] = intraction_reject_toggle.isOn.ToString();
        StartCoroutine(OPPS.EveryTime_SetPriset());
    }

    #region<視線PXと時間の計測>
    [SerializeField]
    private TMPro.TextMeshProUGUI px_time_tmp;
    /// <summary>
    /// 視線PXと時間の表示
    /// </summary>
    public void MyGazeData_Stop(Vector2 px_time)
    {
        px_time_tmp.enabled = true;
        px_time_tmp.text = px_time.x.ToString("F0") + " px" + "\n" + px_time.y.ToString("F1") + " s";
    }
    /// <summary>
    /// 視線PXと時間の非表示
    /// </summary>
    public void MyGazeData_Reset()
    {
        px_time_tmp.enabled = false;
        px_time_tmp.text = "";
    }
    #endregion

    #region<カードを重ねる際のデータ受け渡し用>

    public ButtonConbine.DataSet ReturnDataSet(ButtonConbine.DataSet ds)
    {
        if (!user_rawimage.enabled)
        {
            //画像
            ds.image_name = name_list[image_dropdown.value];//image_dropdown.captionText.text;
            ds.image_size = new Vector2(parentimage_obj.transform.localScale.x, parentimage_obj.transform.localScale.y);
        }
        else
        {
            //webcam
            //ds.image_name = select_webcam_device_number.ToString();
            ds.image_name = PVCM.webcamdevice_list[select_webcam_device_number];
            ds.image_size = new Vector2(user_rawimage.gameObject.transform.localScale.x, user_rawimage.gameObject.transform.localScale.y);
        }
        ds.image_rot = parentimage_obj.transform.localRotation;
        ds.image_webcam_flag = user_rawimage.enabled;
        ds.original_pin_number = int.Parse(pin_number);

        return ds;
    }

    #endregion

    #region<カードを移動させる際の非表示用>
    int opacity_num;
    public void UnExtend(bool which)
    {
        if (which)
        {
            //表示
            if(setting_buttons != null)
                setting_buttons.SetActive(true);
            if (opacity_num == 0)
                opacity_dropdown.value = 0;
        }
        else
        {
            //非表示
            if (setting_buttons != null)
                setting_buttons.SetActive(false);
            opacity_num = 0;
            opacity_num += opacity_dropdown.value;
            if (opacity_num == 0)
                opacity_dropdown.value = 1;
        }
    }
    #endregion

    #region<デフォルトに戻すボタン>
    public void DefaultPosition_Button()
    {
        //scale_dropdown.value = 2;
        OPPS.PSI.MoveNumber_X[int.Parse(pin_number) - pin_startindex] = 0.ToString();//BayatGames.SaveGameFree.SaveGame.Save(move_select_x + createnum_select + pin_number.ToString(), 0);
        OPPS.PSI.MoveNumber_Y[int.Parse(pin_number) - pin_startindex] = 0.ToString();//BayatGames.SaveGameFree.SaveGame.Save(move_select_y + createnum_select + pin_number.ToString(), 0);
        parent_obj.transform.localPosition = firstlocalposition;
        //マウスオーバーの再計算
        GetComponent<ButtonMouseOver>().ScaleChanging();
        StartCoroutine(OPPS.EveryTime_SetPriset());
    }
    public void DefaultScale_Button()
    {
        scale_dropdown.value = 2;
    }
    #endregion
}
