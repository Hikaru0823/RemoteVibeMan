using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Preset_Setting_Manager : MonoBehaviour
{
    const string PRESET_NUMBER = "preset_number";
    const string PRESET_NUMBER_ONLINE = "preset_number_online";
    const string PRESET_MOVE_ENABLE = "preset_move_enable";
    //生成枚数
    //private static int x_ = 4;
    //private static int y_ = 2;
    private static int[] cre_x = new int[6] { 1, 2, 3, 2, 3, 4 };
    private static int[] cre_y = new int[6] { 1, 1, 1, 2, 2, 2 };
    [SerializeField]
    bool Local_Preset_Flag;
    [SerializeField]
    AudioSource Option_SE_audiosource;

    [SerializeField]
    GameObject Preset_Setting_Panel;
    [SerializeField]
    GameObject preset_number_panel;
    [SerializeField]
    GameObject preset_change_dialog_panel;
    [SerializeField]
    GameObject preset_dispose_dialog_panel;
    [SerializeField]
    GameObject preset_name_panel;
    [SerializeField]
    GameObject Preset_panels_parent;
    [SerializeField]
    GameObject preset_panel_obj;
    [SerializeField]
    UnityEngine.UI.Button upper_button;
    [SerializeField]
    UnityEngine.UI.Button downer_button;
    [SerializeField]
    UnityEngine.UI.Button[] escape_buttons;
    [SerializeField]
    UnityEngine.UI.Button excahange_complete_button;
    [SerializeField]
    UnityEngine.UI.Button excahange_cancel_button;
    [SerializeField]
    GameObject movemanagement_panel;
    [SerializeField]
    UnityEngine.UI.Image preset_movechange_left_image;
    [SerializeField]
    UnityEngine.UI.Image preset_movechange_right_image;
    [SerializeField]
    GameObject DontTouchPanel;

    [SerializeField]
    GameObject preset_rename_obj;

    [SerializeField]
    UnityEngine.UI.Toggle preset_toggle;
    [SerializeField]
    GameObject presetmoveleft_cover_panel;
    [SerializeField]
    GameObject presetmoveright_cover_panel;

    private static List<string> preset_number_list;
    private static List<string> preset_name_list;
    /// <summary>
    /// プリセットのパネルを収納しておく
    /// </summary>
    //private static Dictionary<string, GameObject> obj_list;
    private static Dictionary<string, Original_Dim> obj_list;
    /// <summary>
    /// 入れ替える順番を記録しておく
    /// </summary>
    private static List<Copy_Process> copy_process_list;

    static string copy_base_name;
    static string cory_target_name;
    static int copy_base_num;
    static int copy_target_num;
    static int create_panel_num;
    static UnityEngine.UI.Button copy_base_btn;
    static UnityEngine.UI.Button copy_target_btn;

    TMPro.TextMeshProUGUI preset_number_panel_tmp;
    TMPro.TextMeshProUGUI preset_name_panel_tmp;
    GameObject preset_rename_inputfield_panel_obj;
    TMPro.TMP_InputField preset_rename_inputfield;
    UnityEngine.UI.Button old_select_btn;
    TMPro.TextMeshProUGUI preset_movechange_left_text;
    TMPro.TextMeshProUGUI preset_movechange_right_text;
    UnityEngine.UI.Button preset_move_left_btn;
    UnityEngine.UI.Button preset_move_right_btn;


    /// <summary>
    /// 外部から参照
    /// </summary>
    public void PresetSettingPanel_Open()
    {
        Preset_Setting_Panel.SetActive(true);
        if(preset_rename_inputfield != null)
            preset_rename_inputfield.text = "";
    }

    void EscapeButton()
    {
        if (copy_process_list.Count != 0)
            preset_dispose_dialog_panel.SetActive(true);
        else
            Preset_Setting_Panel.SetActive(false);
    }



    /// <summary>
    /// プリセットパネル以下のすべてのボタンに効果音を付ける
    /// </summary>
    /// <returns></returns>
    IEnumerator SetOptionSEtoButton()
    {
        var btn = Preset_Setting_Panel.GetComponentsInChildren<UnityEngine.UI.Button>();
        foreach(var _b in btn)
        {
            _b.onClick.AddListener(() => Option_SE_audiosource.PlayOneShot(Option_SE_audiosource.clip));
        }
        yield return null;
    }


    // Start is called before the first frame update
    IEnumerator Start()
    {
        yield return StartCoroutine(SetOptionSEtoButton());
        yield return StartCoroutine(FirstLoad_Coroutine());
        Init_PresetComponet();
        Init_Preset_Position();
        Init_PresetRename();
        if (Local_Preset_Flag)
        {
            if (!PhotonNetwork.connected)
            {
                preset_movechange_left_image.gameObject.SetActive(true);
                preset_movechange_right_image.gameObject.SetActive(true);
                Init_Preset_MoveChange();
            }
        }
    }

    IEnumerator FirstLoad_Coroutine()
    {
        IEnumerator coroutine = null;
        if (Local_Preset_Flag)
        {
            preset_number_list = new List<string>(6) { "01", "02", "03", "04", "06", "08" };
            coroutine = XMLManager.NextXML_PreSetNameRead_First(TitleManager.createnumber.ToString(), Local_Preset_Flag);
        }
        else
        {
            preset_number_list = new List<string>(2) { "04", "08" };
            coroutine = XMLManager.NextXML_PreSetNameRead_First(TitleManager.createnumber_online.ToString(), Local_Preset_Flag);
        }
        yield return StartCoroutine(coroutine);
        yield return preset_name_list = (List<string>)coroutine.Current;
        foreach (var p in preset_name_list)
        {
            Debug.Log("p:" + p);
        }
    }

    #region<<パネルのプリセット番号を変更>>

    void Init_PresetComponet()
    {
        //反映
        var start_preset = BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER, "1");
        if(!Local_Preset_Flag)
            start_preset = BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER_ONLINE, "1");
        preset_number_panel_tmp = preset_number_panel.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        preset_name_panel_tmp = preset_name_panel.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        if(Local_Preset_Flag)
            preset_number_panel_tmp.text = preset_number_list[TitleManager.createnumber];
        else
            preset_number_panel_tmp.text = preset_number_list[TitleManager.createnumber_online];
        preset_name_panel_tmp.text = preset_name_list[(int.Parse(start_preset) - 1)];
        //データ変更ボタン
        var num_btn = preset_number_panel.GetComponentsInChildren<UnityEngine.UI.Button>();
        num_btn[0].onClick.AddListener(() => PresetNumberChange(-1));
        num_btn[1].onClick.AddListener(() => PresetNumberChange(+1));
        var name_btn = preset_name_panel.GetComponentsInChildren<UnityEngine.UI.Button>();
        name_btn[0].onClick.AddListener(() => PresetNameChange(-1));
        name_btn[1].onClick.AddListener(() => PresetNameChange(+1));
        //作成するパネルの枚数を変更する
        var btn = preset_change_dialog_panel.GetComponentsInChildren<UnityEngine.UI.Button>();
        btn[0].onClick.AddListener(() =>
        {
            preset_change_dialog_panel.SetActive(false);
            PresetNumberChange_Manage(create_panel_num, false);
        });
        btn[1].onClick.AddListener(() =>
        {
            preset_change_dialog_panel.SetActive(false);
            PresetNumberChange_Manage(create_panel_num, true);
        });
        //設定結果を破棄する
        var btn2 = preset_dispose_dialog_panel.GetComponentsInChildren<UnityEngine.UI.Button>();
        btn2[0].onClick.AddListener(() =>
        {
            preset_dispose_dialog_panel.SetActive(false);
        });
        btn2[1].onClick.AddListener(() =>
        {
            //excahange_cancel_button.onClick.Invoke();
            StartCoroutine(Exchange_Cancel_Button());
            preset_dispose_dialog_panel.SetActive(false);
            Preset_Setting_Panel.SetActive(false);
        });
    }

    /// <summary>
    /// 作成するパネル枚数を変更する
    /// </summary>
    void PresetNumberChange(int add_value)
    {

        var num = TitleManager.createnumber;
        if (!Local_Preset_Flag)
            num = TitleManager.createnumber_online;

        num += add_value;
        if (num == -1)
        {
            return;
        }
        else if (num == 6)
        {
            return;
        }
        create_panel_num = num;
        preset_change_dialog_panel.SetActive(true);
    }

    void PresetNumberChange_Manage(int num, bool which)
    {
        if (Local_Preset_Flag)
        {
            var gsl = FindObjectOfType<GroupSessionLocal>();
            if (which)
            {
                gsl.CreatePanelDropDown_Change(num, which);
                StartCoroutine(PresetNumberChange_Manage_Coroutine(gsl));
            }
            else
            {
                gsl.CreatePanelDropDown_Change(false);
            }
        }
        else
        {
            var opps = FindObjectOfType<OnlinePortPanelStates>();
            if (which)
            {
                opps.CreatePanelDropDown_Change(num, which);
                StartCoroutine(PresetNumberChange_Manage_Coroutine(opps));
            }
            else
            {
                opps.CreatePanelDropDown_Change(false);
            }
        }
    }

    IEnumerator PresetNumberChange_Manage_Coroutine(GroupSessionLocal gsl) 
    {
        if(Local_Preset_Flag)
            BayatGames.SaveGameFree.SaveGame.Save(PRESET_NUMBER, 1);
        else
            BayatGames.SaveGameFree.SaveGame.Save(PRESET_NUMBER_ONLINE, 1);
        yield return null;
        yield return FirstLoad_Coroutine();
        yield return StartCoroutine(CreatePresetPanel_Objects(preset_name_list));
        preset_number_panel_tmp.text = preset_number_list[TitleManager.createnumber];
        if (!Local_Preset_Flag)
            preset_number_panel_tmp.text = preset_number_list[TitleManager.createnumber_online];
        preset_name_panel_tmp.text = preset_name_list[0];
    }

    IEnumerator PresetNumberChange_Manage_Coroutine(OnlinePortPanelStates opps)
    {
        //$$
        if (Local_Preset_Flag)
            BayatGames.SaveGameFree.SaveGame.Save(PRESET_NUMBER, 1);
        else
            BayatGames.SaveGameFree.SaveGame.Save(PRESET_NUMBER_ONLINE, 1);
        yield return null;
        yield return FirstLoad_Coroutine();
        yield return StartCoroutine(CreatePresetPanel_Objects(preset_name_list));
        preset_number_panel_tmp.text = preset_number_list[TitleManager.createnumber];
        if (!Local_Preset_Flag)
            preset_number_panel_tmp.text = preset_number_list[TitleManager.createnumber_online];
        preset_name_panel_tmp.text = preset_name_list[0];
    }

    /// <summary>
    /// プリセットの番号を変更する
    /// </summary>
    void PresetNameChange(int add_value)
    {
        var num = int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER, "1"));
        if (!Local_Preset_Flag)
            num = int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER_ONLINE, "1"));

        num += add_value;
        if(num == 0)
        {
            return;
        }
        else if(num == 11)
        {
            return;
        }
        //$$
        if (Local_Preset_Flag)
            BayatGames.SaveGameFree.SaveGame.Save(PRESET_NUMBER, 1);
        else
            BayatGames.SaveGameFree.SaveGame.Save(PRESET_NUMBER_ONLINE, 1);

        StartCoroutine(preset_dropdown_name_change_cor(num-1));
    }
    private IEnumerator preset_dropdown_name_change_cor(int num)
    {
        if (Local_Preset_Flag)
        {
            //XMLを読み込み
            FindObjectOfType<GroupSessionLocal>().PresetDropdownChange();
        }
        else
        {
            FindObjectOfType<OnlinePortPanelStates>().PresetDropdownChange();
        }
        yield return null;
        //preset_number_panel_tmp.text = preset_number_list[TitleManager.createnumber];
        preset_name_panel_tmp.text = preset_name_list[num];
    }


    #endregion

    #region<<パネル位置の変更>>

    void Init_Preset_Position()
    {
        copy_process_list = new List<Copy_Process>();
        //obj_list = new Dictionary<string, GameObject>();
        obj_list = new Dictionary<string, Original_Dim>();
        upper_button.onClick.AddListener(() => { UpperButton(); });
        downer_button.onClick.AddListener(() => { DownerButton(); });
        excahange_complete_button.onClick.AddListener(() => { StartCoroutine(Exchange_Play_Button()); });
        excahange_cancel_button.onClick.AddListener(() => { StartCoroutine(Exchange_Cancel_Button()); });
        foreach (var btn in escape_buttons)
        {
            btn.onClick.AddListener(() => { EscapeButton(); });
        }
        excahange_complete_button.gameObject.SetActive(false);
        excahange_cancel_button.gameObject.SetActive(false);
        StartCoroutine(CreatePresetPanel_Objects(preset_name_list));
    }

    /// <summary>
    /// プリセットの順番を入れ替える(1つ上に)
    /// </summary>
    void UpperButton()
    {
        var btn_list = Preset_panels_parent.GetComponentsInChildren<UnityEngine.UI.Button>().ToList();
        int c_b_n = btn_list.IndexOf(old_select_btn);
        Debug.Log(c_b_n);
        if (c_b_n == 0)
        {
            return;
        }
        copy_target_num = copy_base_num - 1;
        //StartCoroutine(WaitCopyExchange());
        StartCoroutine(Looking_Exchange(-1));
    }

    /// <summary>
    /// プリセットの順番を入れ替える（1つ下に）
    /// </summary>
    void DownerButton()
    {
        var btn_list = Preset_panels_parent.GetComponentsInChildren<UnityEngine.UI.Button>().ToList();
        int c_b_n = btn_list.IndexOf(old_select_btn);
        Debug.Log(c_b_n);
        if (c_b_n == 9)
        {
            return;
        }
        copy_target_num = copy_base_num + 1;
        StartCoroutine(Looking_Exchange(+1));
    }

    /// <summary>
    /// 見た目だけ交換する
    /// </summary>
    /// <returns></returns>
    IEnumerator Looking_Exchange(int add_value)
    {
        excahange_complete_button.gameObject.SetActive(true);
        excahange_cancel_button.gameObject.SetActive(true);
        upper_button.interactable = false;
        downer_button.interactable = false;

        var btn_list = Preset_panels_parent.GetComponentsInChildren<UnityEngine.UI.Button>().ToList();
        int c_b_n = btn_list.IndexOf(old_select_btn);
        int c_t_n = c_b_n + add_value;
        var target_btn = btn_list[c_t_n];
        btn_list[c_b_n].gameObject.transform.SetSiblingIndex(c_t_n);
        //yield return btn_list = Preset_panels_parent.GetComponentsInChildren<UnityEngine.UI.Button>().ToList();
        //c_t_n = btn_list.IndexOf(target_btn);
        target_btn.gameObject.transform.SetSiblingIndex(c_b_n);
        Debug.Log("exchange:" + c_b_n + "_" + c_t_n);
        yield return null;
        upper_button.interactable = true;
        downer_button.interactable = true;
        copy_process_list.Add(new Copy_Process(c_b_n, c_t_n));
        yield return btn_list = Preset_panels_parent.GetComponentsInChildren<UnityEngine.UI.Button>().ToList();
        //c_b_n = btn_list.IndexOf(old_select_btn);
        //c_t_n = btn_list.IndexOf(target_btn);
        Repeat_Button_Focus(old_select_btn);
    }

    /// <summary>
    /// 見た目だけ交換するものを記録したデータを再度実行させる
    /// </summary>
    /// <returns></returns>
    IEnumerator Looking_Exchange_ReName()
    {
        excahange_complete_button.gameObject.SetActive(false);
        excahange_cancel_button.gameObject.SetActive(false);
        upper_button.interactable = false;
        downer_button.interactable = false;

        List<UnityEngine.UI.Button> btn_list = Preset_panels_parent.GetComponentsInChildren<UnityEngine.UI.Button>().ToList();
        var c_b_b = btn_list[copy_base_num];
        foreach (var take in copy_process_list)
        {
            yield return btn_list = Preset_panels_parent.GetComponentsInChildren<UnityEngine.UI.Button>().ToList();
            var target_btn = btn_list[take.copy_target];
            btn_list[take.copy_base].gameObject.transform.SetSiblingIndex(take.copy_target);
            target_btn.gameObject.transform.SetSiblingIndex(take.copy_base);
        }
        yield return null;

        Repeat_Button_Focus(c_b_b);
        upper_button.interactable = true;
        downer_button.interactable = true;
        if(copy_process_list.Count > 0)
        {
            excahange_complete_button.gameObject.SetActive(true);
            excahange_cancel_button.gameObject.SetActive(true);
        }
    }

    IEnumerator Exchange_Cancel_Button()
    {
        copy_process_list = new List<Copy_Process>();
        upper_button.interactable = false;
        downer_button.interactable = false;
        excahange_complete_button.gameObject.SetActive(false);
        excahange_cancel_button.gameObject.SetActive(false);
        preset_rename_inputfield.text = "";
        yield return StartCoroutine(FirstLoad_Coroutine());
        yield return StartCoroutine(CreatePresetPanel_Objects(preset_name_list));
        //upper_button.interactable = true;
        //downer_button.interactable = true;
    }

    IEnumerator Exchange_Play_Button()
    {
        upper_button.interactable = false;
        downer_button.interactable = false;
        excahange_complete_button.gameObject.SetActive(false);
        excahange_cancel_button.gameObject.SetActive(false);
        preset_rename_inputfield.text = "";
        yield return StartCoroutine(WaitCopyExchange());
    }

    IEnumerator WaitCopyExchange()
    {
        //upper_button.interactable = false;
        //downer_button.interactable = false;
        yield return StartCoroutine(Preset_Setting_Panel_Exchange());
        yield return StartCoroutine(FirstLoad_Coroutine());
        yield return StartCoroutine(CreatePresetPanel_Objects(preset_name_list));

        if (Local_Preset_Flag)
        {
            var gsl = FindObjectOfType<GroupSessionLocal>();
            yield return StartCoroutine(gsl.PresetSample_Reload());
        }
        else
        {
            var opps = FindObjectOfType<OnlinePortPanelStates>();
            yield return StartCoroutine(opps.PresetSample_Reload());
        }

        //upper_button.interactable = true;
        //downer_button.interactable = true;
        //Repeat_Button_Focus(copy_target_num);
        copy_process_list = new List<Copy_Process>();
    }

    /// <summary>
    /// もう一回選択する
    /// </summary>
    void Repeat_Button_Focus(UnityEngine.UI.Button btn /*int btn_num*/)
    {
        var repeat_btn = btn;//obj_list[btn_num.ToString()].obj.GetComponent<UnityEngine.UI.Button>();
        repeat_btn.onClick.Invoke();
        repeat_btn.gameObject.GetComponent<UnityEngine.UI.Image>().color = new Color(1f, 109f / 255f, 151f / 255f);
        //repeat_btn.transition = UnityEngine.UI.Selectable.Transition.ColorTint;
    }


    /// <summary>
    /// プリセットのパネルをクリックしたときのイベント
    /// </summary>
    /// <param name="name"></param>
    void panel_onclick(string number, string name , UnityEngine.UI.Button btn)
    {
        copy_base_name = name;
        copy_base_num = obj_list.Keys.ToList().IndexOf(number);
        preset_rename_inputfield.text = copy_base_name;
        Debug.Log(copy_base_num);

        if(old_select_btn != null)
            old_select_btn.gameObject.GetComponent<UnityEngine.UI.Image>().color = new Color(1f, 1f, 1f);
        old_select_btn = btn;
        btn.gameObject.GetComponent<UnityEngine.UI.Image>().color = new Color(1f, 109f/255f, 151f/255f);

        if (!upper_button.interactable)
        {
            upper_button.interactable = true;
            downer_button.interactable = true;
        }
    }

    /// <summary>
    /// パネルを作成する
    /// </summary>
    /// <returns></returns>
    IEnumerator CreatePresetPanel_Objects(List<string> preset_name_string)
    {
        if(preset_name_string == null)
        {
            preset_name_string = new List<string>();
            IEnumerator coroutine = null;
            if(Local_Preset_Flag)
                coroutine = XMLManager.NextXML_PreSetNameRead_First(TitleManager.createnumber.ToString(), Local_Preset_Flag);
            else
                coroutine = XMLManager.NextXML_PreSetNameRead_First(TitleManager.createnumber_online.ToString(), Local_Preset_Flag);
            yield return StartCoroutine(coroutine);
            yield return preset_name_string = (List<string>)coroutine.Current;
            yield return null;
        }

        int length = preset_name_string.Count();
        string split_Datas = "$SPLIT$";
        for(int j = 0; j < length; j++)
        {
            preset_name_string[j] = j + split_Datas + preset_name_string[j];
        }
        //リセット
        foreach(var obj in obj_list.Values)
        {
            Destroy(obj.obj);
            yield return null;
        }
        yield return null;
        //yield return obj_list = new Dictionary<string, GameObject>();
        yield return obj_list = new Dictionary<string, Original_Dim>();
        Debug.Log("obj_list.Keys.Count() : " + obj_list.Keys.Count());

        int i = 0;
        foreach (var p in preset_name_string)
        {
            var obj = Instantiate(preset_panel_obj);
            obj.transform.SetParent(Preset_panels_parent.transform, false);
            //obj.transform.SetAsLastSibling();
            //obj.transform.SetSiblingIndex(0);
            var num = preset_name_string.IndexOf(p).ToString();
            int sub_length = p.Length - (1 + split_Datas.Length);
            var name = p.Substring((1 + split_Datas.Length), sub_length);
            var btn = obj.GetComponent<UnityEngine.UI.Button>();
            btn.onClick.AddListener(() => 
            {
                panel_onclick(num , name , btn);
            });
            obj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = name;
            obj_list.Add(num , new Original_Dim(p ,obj));
            Debug.Log("ps:" + p);
            yield return null;
            i++;
        }

        upper_button.interactable = false;
        downer_button.interactable = false;
    }

    /// <summary>
    /// プリセットの位置を交換する
    /// </summary>
    /// <returns></returns>
    IEnumerator Preset_Setting_Panel_Exchange()
    {
        foreach(var c_pro in copy_process_list)
        {
            Debug.Log("data: " + c_pro.copy_base + ":" + c_pro.copy_target);
            string result;
            var coroutine = XMLManager.XML_Copy_Exchange((c_pro.copy_base + 1).ToString(), (c_pro.copy_target + 1).ToString(), Local_Preset_Flag);
            yield return StartCoroutine(coroutine);
            yield return result = (string)coroutine.Current;
            Debug.Log("result:" + result);
        }
        yield return null;
        /*
            Debug.Log("data: " + copy_base_num + ":" + copy_target_num);
            string result;
            var coroutine = XMLManager.XML_Copy_Exchange((copy_base_num + 1).ToString(), (copy_target_num + 1).ToString());
            yield return StartCoroutine(coroutine);
            yield return result = (string)coroutine.Current;
            Debug.Log("result:" + result);
        */
    }

    #endregion

    #region<<プリセットの名前を変更する>>

    void Init_PresetRename()
    {
        //preset_rename_obj.GetComponentInChildren<UnityEngine.UI.Button>().onClick.AddListener(() => PreSetReNamePanel());
        preset_rename_inputfield_panel_obj = preset_rename_obj.GetComponentInChildren<UnityEngine.UI.Image>().gameObject;
        preset_rename_inputfield = preset_rename_inputfield_panel_obj.GetComponentInChildren<TMPro.TMP_InputField>();
        //preset_rename_obj.GetComponentsInChildren<UnityEngine.UI.Button>()[1]
        preset_rename_inputfield_panel_obj.GetComponentInChildren<UnityEngine.UI.Button>().onClick.AddListener(() => 
        {
            PreSetReNameChange();
            //preset_rename_inputfield_panel_obj.SetActive(false);
        });
    }

    public void PreSetReNamePanel()
    {
        preset_rename_inputfield_panel_obj.SetActive(true);
        //preset_rename_inputfield.text = preset_name_panel_tmp.text;
        preset_rename_inputfield.text = copy_base_name;
    }

    public void PreSetReNameChange()
    {
        if (preset_rename_inputfield.text == "")
            return;

        StartCoroutine(preset_dropdownname_cor());
    }

    private IEnumerator preset_dropdownname_cor()
    {
        if (Local_Preset_Flag)
        {
            var gsl = FindObjectOfType<GroupSessionLocal>();
            Debug.Log("copy_base_num" + copy_base_num);
            //yield return StartCoroutine(gsl.preset_dropdownname_cor(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER, "1") ,preset_rename_inputfield.text));
            yield return StartCoroutine(gsl.preset_dropdownname_cor((copy_base_num + 1).ToString(), preset_rename_inputfield.text));
            yield return FirstLoad_Coroutine();
            yield return StartCoroutine(CreatePresetPanel_Objects(preset_name_list));
            //var start_preset = BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER, "1");
            //preset_number_panel_tmp.text = preset_number_list[TitleManager.createnumber];
            //preset_name_panel_tmp.text = preset_name_list[(int.Parse(start_preset) - 1)];

            yield return StartCoroutine(gsl.PresetSample_Reload());
        }
        else
        {
            var opps = FindObjectOfType<OnlinePortPanelStates>();
            yield return StartCoroutine(opps.preset_dropdownname_cor((copy_base_num + 1).ToString(), preset_rename_inputfield.text));
            yield return FirstLoad_Coroutine();
            yield return StartCoroutine(CreatePresetPanel_Objects(preset_name_list));
            yield return StartCoroutine(opps.PresetSample_Reload());
        }

        yield return StartCoroutine(Looking_Exchange_ReName());
    }

    #endregion

    #region<<プリセットを移動させる>>

    void Init_Preset_MoveChange()
    {
        /*
        var gsl_drp = FindObjectOfType<GroupSessionLocal>().preset_dropdown;
        gsl_drp.onValueChanged.AddListener(delegate
        {
            StartCoroutine(InitNameDataCheck(gsl_drp));
        });
        */
        preset_move_left_btn = preset_movechange_left_image.GetComponent<UnityEngine.UI.Button>();
        preset_move_right_btn = preset_movechange_right_image.GetComponent<UnityEngine.UI.Button>();
        preset_move_left_btn.onClick.AddListener(() => { PresetMoveButton("left");  Option_SE_audiosource.PlayOneShot(Option_SE_audiosource.clip); });
        preset_move_right_btn.onClick.AddListener(() => { PresetMoveButton("right"); Option_SE_audiosource.PlayOneShot(Option_SE_audiosource.clip); });
        preset_movechange_left_text = preset_movechange_left_image.gameObject.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        preset_movechange_right_text = preset_movechange_right_image.gameObject.GetComponentInChildren<TMPro.TextMeshProUGUI>();

        preset_toggle.onValueChanged.AddListener(delegate
        {
            if (preset_toggle.isOn)
            {
                //preset_move_left_btn.interactable = true;
                //preset_move_right_btn.interactable = true;
                presetmoveleft_cover_panel.SetActive(false);
                presetmoveright_cover_panel.SetActive(false);
            }
            else
            {
                //preset_move_left_btn.interactable = false;
                //preset_move_right_btn.interactable = false;
                presetmoveleft_cover_panel.SetActive(true);
                presetmoveright_cover_panel.SetActive(true);
            }
            IwasakiClass.XML_Profile_Manager.Save(PRESET_MOVE_ENABLE, preset_toggle.isOn);
        });

        preset_toggle.isOn = IwasakiClass.XML_Profile_Manager.Load<bool>(PRESET_MOVE_ENABLE, true);

    }

    public IEnumerator InitNameDataCheck(TMPro.TMP_Dropdown drp)
    {

        yield return null;
        int v_max = drp.options.Count;
        int v = drp.value;
        int left = v - 1;
        int right = v + 1;
        if (v + 1 == v_max)
        {
            right = 0;
        }
        else if (v + (-1) == -1)
        {
            left = v_max - 1;
        }
        Debug.Log("l_" + left + "::" + "r_" + right);

        preset_movechange_left_text.text = /*"▼ " + */string.Format("{0,-12}", Check_Regular_Expressions(drp.options[left].text)) /* + " ▼"*/;//"←\n " + drp.options[left].text + "\n  ←";
        preset_movechange_right_text.text = /*"▲ " + */string.Format("{0,-12}", Check_Regular_Expressions(drp.options[right].text)) /*+ " ▲"*/;
    }

    string Check_Regular_Expressions(string word)
    {
        //string word_sp;
        string c_word = word;//"";
        var word_sp = System.Text.RegularExpressions.Regex.Split(word, @"[0-9]|_|-|＿|ー|\!|\?|\$|\%|\&|\#|\||\\");
        foreach(var _w in word_sp)
        {
            Debug.Log(_w);
            if(_w != "")
            {
                Debug.Log("c_word" + c_word);
                Debug.Log("_w" + _w);
                c_word = c_word.Replace(_w, "<rotate=90>" + _w + "</rotate>");
            }
        }
        return c_word;
    }

    void PresetMoveButton(string which)
    {
        switch (which)
        {
            case "left":
                StartCoroutine(PresetMove_Coroutine(-1));
                break;
            case "right":
                StartCoroutine(PresetMove_Coroutine(+1));
                break;
        }
    }

    IEnumerator PresetMove_Coroutine(int sign)
    {
        DontTouchPanel.SetActive(true);
        preset_move_right_btn.interactable = false;
        preset_move_left_btn.interactable = false;

        var base_pos = movemanagement_panel.transform.localPosition;
        var rt = movemanagement_panel.GetComponent<RectTransform>();
        float max_time = 1.0f;
        //パネル移動
        var anim = new AnimationCurve(new Keyframe(0,0), new Keyframe(max_time, sign * (-1) * rt.sizeDelta.x));
        float time = 0f;
        do
        {
            time += Time.deltaTime;
            movemanagement_panel.transform.localPosition = new Vector3(anim.Evaluate(time), movemanagement_panel.transform.localPosition.y, movemanagement_panel.transform.localPosition.z);
            yield return null;
        } while (time < max_time);
        //パネル再作成
        var gsl_drp = FindObjectOfType<GroupSessionLocal>().preset_dropdown;
        int v_max = gsl_drp.options.Count;
        int v = gsl_drp.value;
        int left = v + sign - 1;
        int right = v + sign + 1;

        Debug.Log("Value:" + v);
        if (v + sign == v_max)
        {
            gsl_drp.value = 0;
            right = 0;
        }
        else if (v + sign == -1)
        {
            gsl_drp.value = v_max - 1;
            left = v_max - 1;
        }
        else
        {
            gsl_drp.value = v + sign;
        }

        Debug.Log("l_" + left + "::" + "r_" + right);
        //yield return preset_movechange_left_text.text = "←\n " + gsl_drp.options[left].text + "\n  ←";
        //yield return preset_movechange_right_text.text = "→\n " + gsl_drp.options[right].text + "\n  →";

        //パネル移動
        anim = new AnimationCurve(new Keyframe(0, (sign * (+1)) * rt.sizeDelta.x), new Keyframe(max_time, 0));
        time = 0;
        do
        {
            time += Time.deltaTime;
            movemanagement_panel.transform.localPosition = new Vector3(anim.Evaluate(time), movemanagement_panel.transform.localPosition.y, movemanagement_panel.transform.localPosition.z);
            yield return null;
        } while (time < max_time);

        movemanagement_panel.transform.localPosition = base_pos;
        Debug.Log("Push");

        //PreSetLoadAndExtend_OK()を実行すると、再使用できる
    }

    public IEnumerator PreSetLoadAndExtend_OK()
    {
        yield return new WaitForSeconds(1.0f);

        //preset_move_right_btn.interactable = true;
        //preset_move_left_btn.interactable = true;
        yield return null;
        //MovePanel_ButtonClick.ButtonEnterTrue();
        MovePanel_ButtonClick.can_enter = true;

        DontTouchPanel.SetActive(false);
    }

    public void PresetMovePanel_Raycast(bool which)
    {
        if (which)
        {
            MovePanel_ButtonClick.can_enter = true;
            //preset_move_right_btn.interactable = true;
            //preset_move_left_btn.interactable = true;
            //MovePanel_ButtonClick.ButtonEnterTrue();
        }
        else
        {
            MovePanel_ButtonClick.can_enter = false;
            //preset_move_right_btn.interactable = false;
            //preset_move_left_btn.interactable = false;
        }
    }

    #endregion

    class Original_Dim
    {
        public string name { get; set; }
        public GameObject obj { get; set; }

        public Original_Dim(string name , GameObject obj)
        {
            this.name = name;
            this.obj = obj;
        }
    }

    class Copy_Process
    {
        public int copy_base { get; set; }
        public int copy_target { get; set; }

        public Copy_Process(int copy_base, int copy_target)
        {
            this.copy_base = copy_base;
            this.copy_target = copy_target;
        }
    }
}
