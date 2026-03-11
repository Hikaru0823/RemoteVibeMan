using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Linq;
using System;
using System.IO;

public class Mix_LocalPortPanel_Manager : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private const string cooltime_flag_string = "coolime_flag";
    const int online_key_num = 10;
    private const int pin_startindex = 1;
    private static string[] color_name_list = new string[12]{ "レッド", "ワイン", "イエロー", "オリーブ", "ライム", "グリーン", "アクア", "シアン", "ブルー", "ネイビー","マゼンタ" ,"パープル"};
    private static Color[] color_list = new Color[12] { Color.red, new Color(128f/255f,0f/255f,0f/255f), Color.yellow, new Color(128f / 255f, 128f / 255f, 0f / 255f), new Color(0f / 255f, 255f / 255f, 0f / 255f), new Color(0f / 255f, 128f / 255f, 0f / 255f), new Color(0f / 255f, 255f / 255f, 255f / 255f), new Color(0f / 255f, 128f / 255f, 128f / 255f), Color.blue, new Color(0f / 255f, 0f / 255f, 128f / 255f), new Color(255f / 255f, 0f / 255f, 255f / 255f), new Color(128f / 255f, 0f / 255f, 128f / 255f), };

    private static bool localscene_flag;

    [SerializeField]
    public GameObject parent_obj;
    [SerializeField]
    private GameObject whiteout_image;
    [SerializeField]
    public GameObject setting_buttons;
    [SerializeField]
    public GameObject dragmove_buttons;
    [SerializeField]
    private GameObject delete_buttons;
    [SerializeField]
    public GameObject movereset_button;
    [SerializeField]
    public GameObject movesetting_buttons;
    [SerializeField]
    private TMPro.TMP_Dropdown image_dropdown;
    [SerializeField]
    public TMPro.TMP_Dropdown work_dropdown;
    [SerializeField]
    private TMPro.TMP_Dropdown rotate_dropdown;
    [SerializeField]
    private TMPro.TMP_Dropdown scale_dropdown;
    [SerializeField]
    private TMPro.TMP_Dropdown opacity_dropdown;
    [SerializeField]
    private TMPro.TMP_Dropdown intraction_dropdown;
    [SerializeField]
    UnityEngine.UI.Toggle intraction_reject_toggle;

    [SerializeField]
    private TextMeshProUGUI name_tmp;
    [SerializeField]
    private TextMeshProUGUI work_tmp;
    [SerializeField]
    private GameObject user_image_obj;
    [SerializeField]
    private GameObject[] image_clone;
    /*
    [SerializeField]
    private Image[] user_image;
    [SerializeField]
    private RawImage[] user_rawimage;
    */
    [SerializeField]
    private TMPro.TextMeshProUGUI workingstate_tmp;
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
    private Image dwell_image;
    [SerializeField]
    private Sprite webcam_sprite;
    [SerializeField]
    private Sprite fourtex_sprite;

    //public int pin_number { get; private set; }
    public bool rach_on_flag { get; private set; }
    public bool RatchButtonIS_Playing { get; private set; } = false;
    public Dictionary<int,int> pin_number_list { get; set; }//四枚のイメージ番号,起動するラッチ番号
    public Dictionary<int,string> image_name_list { get; set; }//四枚のイメージ番号,イメージの名前
    public Color this_image_color { get; private set; }//このイメージカラー

    GroupSessionLocal GSL;
    OnlinePortPanelStates OPPS;
    VibeManStates VMS;
    PhotonVideoChatManager PVCM;
    ParticleManager PM;
    ButtonMouseOver BMO;
    private const float movelength = 10f;
    private Vector3 firstlocalscale;
    private Vector3 firstlocalposition;
    private List<string> name_list;
    int select_webcam_device_number = 0;
    int random_num;
    private bool enter_flag;
    private float time;
    private Image t_image;
    private Button this_btn;
    private Vector3 drag_button_pos;
    private Vector3 delete_button_pos;
    private Vector3 movereset_button_pos;

    /// <summary>
    /// 最大化したときの枠を表示する
    /// </summary>
    [SerializeField]
    private GameObject button_max_waku;

    //受信側なら押せなくする(Online)
    public bool online_state_receve_flag { get; set; } = false;

    //public static Mix_LocalPortPanel_Manager linkline_parent_card_script;

    private void Awake()
    {
        //設定ボタンが有効になったときに、同時に有効にするオブジェクト
        movereset_button.GetComponent<Button>().onClick.AddListener(() =>
        {
            DefaultPosition_Button();
            DrawLinkLine();
        });
        delete_buttons.SetActive(false);
        movereset_button.SetActive(false);
        setting_buttons.GetComponent<PanelSetting_OnEnableCheck>().setting_set_obj_list = new List<GameObject>(2) { delete_buttons, movereset_button };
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
        delete_buttons.GetComponent<Button>().onClick.AddListener(() => aud.PlayOneShot(aud.clip));

        yield return null;
    }

    // Start is called before the first frame update
    public void Start_Method()
    {
        pin_number_list = new Dictionary<int, int>();
        image_name_list = new Dictionary<int, string>();

        t_image = GetComponentInChildren<Image>();//GetComponent<Image>();

        rach_on_flag = false;
        firstlocalposition = parent_obj.transform.localPosition;
        firstlocalscale = parent_obj.transform.localScale;
        setting_buttons.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        float pow = setting_buttons.transform.localScale.x / parent_obj.transform.localScale.x;
        Debug.Log("s:"+setting_buttons.transform.localScale);
        Debug.Log("p:"+parent_obj.transform.localScale);
        setting_buttons.transform.localScale = new Vector3(setting_buttons.transform.localScale.x / parent_obj.transform.localScale.x, setting_buttons.transform.localScale.y / parent_obj.transform.localScale.y, setting_buttons.transform.localScale.z / parent_obj.transform.localScale.z);
        delete_button_pos = delete_buttons.transform.localPosition;
        delete_buttons.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        delete_buttons.transform.localScale = new Vector3(delete_buttons.transform.localScale.x / parent_obj.transform.localScale.x, delete_buttons.transform.localScale.y / parent_obj.transform.localScale.y, delete_buttons.transform.localScale.z / parent_obj.transform.localScale.z);
        delete_buttons.transform.localPosition = delete_button_pos * pow;
        drag_button_pos = dragmove_buttons.transform.localPosition;
        dragmove_buttons.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        dragmove_buttons.transform.localScale = new Vector3(dragmove_buttons.transform.localScale.x / parent_obj.transform.localScale.x, dragmove_buttons.transform.localScale.y / parent_obj.transform.localScale.y, dragmove_buttons.transform.localScale.z / parent_obj.transform.localScale.z);
        dragmove_buttons.transform.localPosition = drag_button_pos * pow;
        movereset_button_pos = movereset_button.transform.localPosition;
        movereset_button.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        movereset_button.transform.localScale = new Vector3(movereset_button.transform.localScale.x / parent_obj.transform.localScale.x, movereset_button.transform.localScale.y / parent_obj.transform.localScale.y, movereset_button.transform.localScale.z / parent_obj.transform.localScale.z);
        movereset_button.transform.localPosition = movereset_button_pos * pow;
        //最大化したときの枠を表示
        button_max_waku.transform.localScale = firstlocalscale * (0.5f + (0.25f * 4)) / (parent_obj.transform.localScale.x * setting_buttons.transform.localScale.x);

        //movesetting_buttons.transform.localScale = old_scale / setting_buttons.transform.localScale.x;
        name_tmp.gameObject.transform.localScale = new Vector3(2.1f * 1f, 2.1f * 1f, 2.1f * 1f);
        name_tmp.gameObject.transform.localScale = new Vector3(name_tmp.gameObject.transform.localScale.x / parent_obj.transform.localScale.x, name_tmp.gameObject.transform.localScale.y / parent_obj.transform.localScale.y, name_tmp.gameObject.transform.localScale.z / parent_obj.transform.localScale.z);
        work_tmp.gameObject.transform.localScale = new Vector3(2.1f * 1f, 2.1f * 1f, 2.1f * 1f);
        work_tmp.gameObject.transform.localScale = new Vector3(work_tmp.gameObject.transform.localScale.x / parent_obj.transform.localScale.x, work_tmp.gameObject.transform.localScale.y / parent_obj.transform.localScale.y, work_tmp.gameObject.transform.localScale.z / parent_obj.transform.localScale.z);
        if (!PhotonNetwork.connected)
        {
            GSL = FindObjectOfType<GroupSessionLocal>();
            localscene_flag = true;
        }
        else
        {
            OPPS = FindObjectOfType<OnlinePortPanelStates>();
            VMS = FindObjectOfType<VibeManStates>();
            localscene_flag = false;
        }
        PVCM = FindObjectOfType<PhotonVideoChatManager>();
        PM = FindObjectOfType<ParticleManager>();
        BMO = GetComponent<ButtonMouseOver>();
        this_btn = GetComponent<Button>();
        StartCoroutine(MixingImageRect_Set());
        StartCoroutine(MixingImageCollider_Set());

        random_num = UnityEngine.Random.Range(0, color_name_list.Length);
        name_tmp.text = "Mix " + color_name_list[random_num];
        whiteout_image.GetComponent<Image>().color = color_list[random_num];
        this_image_color = color_list[random_num];
        foreach (var i_c in image_clone)
        {
            i_c.GetComponentsInChildren<Image>()[1].color = color_list[random_num];
        }

        rotate_dropdown.captionText.text = "";
        //ボタンのコンポーネントにメソッドを定義
        parent_obj.GetComponent<Button>().onClick.AddListener(() =>
        {
            ClickPinButton(parent_obj);
        });
        ChangeImage_DropDown_First();
        ChangeWriteVibeMan_DropDown_First();
        ChangeScale_DropDown_First();
        ChangeOpacity_DropDown_First();
        ChangeIntraction_DropDown_First();
        ChangeMovePositionSet_First();

        //LinkLine
        Panel_LinkLine_Manager.Add_MixPanelScript(this);
    }

    /// <summary>
    /// 各combineのTargetにセットする
    /// </summary>
    private IEnumerator MixingImageRect_Set()
    {
        //var rt = this.gameObject.GetComponent<RectTransform>();
        var rt_list = new List<RectTransform>();
        foreach (var i in image_clone)
        {
            rt_list.Add(i.GetComponentInParent<RectTransform>());
        }
        yield return null;
        if (localscene_flag)
        {
            foreach (var obj in GSL.panel_objs)
            {
                if (!GSL.mixing_obj_list.Contains(obj))
                {
                    //obj.GetComponent<ButtonConbine>().OverlapParentTarget_Set(rt);
                    obj.GetComponent<ButtonConbine>().OverlapTarget_Set(mcs.Pin_Number, rt_list);
                }
            }
        }
        else
        {
            foreach (var obj in OPPS.panel_objs)
            {
                if (!OPPS.mixing_obj_list.Contains(obj))
                {
                    //obj.GetComponent<ButtonConbine>().OverlapParentTarget_Set(rt);
                    obj.GetComponent<ButtonConbine>().OverlapTarget_Set(mcs.Pin_Number, rt_list);
                }
            }
        }
    }

    /// <summary>
    /// 各combineのTargetにセットする
    /// </summary>
    private IEnumerator MixingImageCollider_Set()
    {
        //var rt = this.gameObject.GetComponent<RectTransform>();
        var c2d_list = new List<Collider2D>();
        foreach (var i in image_clone)
        {
           c2d_list.Add(i.GetComponentInChildren<Collider2D>());
        }
        yield return null;
        if (localscene_flag)
        {
            foreach (var obj in GSL.panel_objs)
            {
                if (!GSL.mixing_obj_list.Contains(obj))
                {
                    //obj.GetComponent<ButtonConbine>().OverlapParentTarget_Set(rt);
                    obj.GetComponent<ButtonConbine>().OverlapTargetCollider_Set(mcs.Pin_Number, c2d_list);
                }
            }
        }
        else
        {
            foreach (var obj in OPPS.panel_objs)
            {
                if (!OPPS.mixing_obj_list.Contains(obj))
                {
                    //obj.GetComponent<ButtonConbine>().OverlapParentTarget_Set(rt);
                    obj.GetComponent<ButtonConbine>().OverlapTargetCollider_Set(mcs.Pin_Number, c2d_list);
                }
            }
        }

    }

    #region<dropdownの関連>
    public void ChangeImage_DropDown_First()
    {
        name_list = new List<string>();

        //ドロップダウン
        image_dropdown.ClearOptions();
        //4分割のやつ
        image_dropdown.options.Add(new TMPro.TMP_Dropdown.OptionData("ミックスカード"/*"Mix"*/, fourtex_sprite));
        //name_list.Add("Mix");
        //WebCam
        for (int i = 0; i < PVCM.webcam_length; i++)
        {
            image_dropdown.options.Add(new TMPro.TMP_Dropdown.OptionData(PVCM.webcamdevice_list[i], webcam_sprite));
        }
        //画像
        if (localscene_flag)
            image_dropdown.AddOptions(GSL.op_data);
        else
            image_dropdown.AddOptions(OPPS.op_data);

        int defalt_sprite_number = 0;
        var ops = image_dropdown.options;
        foreach (var op in ops)
        {
            name_list.Add(op.text);
            if (op.text == "ボタン")
            {
                defalt_sprite_number = ops.IndexOf(op);
            }
        }

        //XML_Test
        if (name_list.Contains(mcs.ImageName))
            image_dropdown.value = name_list.IndexOf(mcs.ImageName);
        else if (mcs.ImageName == "ミックスカード"/*"Mix"*/)
            image_dropdown.value = 0;
        else
            image_dropdown.value = 0;
        //ボタンのテクスチャを設定する
        ChangeImage_DropDown(image_dropdown);

        //ドロップダウンのコンポーネントにメソッドを定義
        image_dropdown.onValueChanged.AddListener(delegate
        {
            ChangeImage_DropDown(image_dropdown);
        });
    }
    public void ChangeImage_DropDown(TMP_Dropdown drp)
    {
        foreach(string name in name_list)
        {
            Debug.Log("リスト: " + name);
        }

        if (drp.captionText.text == "ミックスカード"/*"Mix"*/)
        {
            foreach (var obj in image_clone)
                obj.SetActive(true);
            user_image_obj.SetActive(false);

            for(int i = 0; i < image_clone.Length; i++)
            {
                image_clone[i].GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "No." + mcs.FourNumber[i];
                var filename = Path.GetFileNameWithoutExtension(ToAbsolute_Path(mcs.FourImageName[i]));
                string file_path = ToAbsolute_Path(mcs.FourImageName[i]);
                if (filename == "null")
                {
                    //何もしない
                    image_clone[i].GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "";

                }
                else if (PVCM.webcamdevice_list.Contains(filename))
                {
                    //ビデオを使う処理

                    //画像
                    var sp = image_clone[i].GetComponentsInChildren<UnityEngine.UI.Image>()[0];
                    sp.enabled = false;
                    //ビデオカメラ
                    var raw = image_clone[i].GetComponentInChildren<UnityEngine.UI.RawImage>();
                    raw.enabled = true;
                    int num = (mcs.Pin_Number * 10) + i;
                    PVCM.LocalWebCamera(select_webcam_device_number, false, num);
                    select_webcam_device_number = 404;
                    select_webcam_device_number = PVCM.webcamdevice_list.IndexOf(filename);
                    var tex = PVCM.LocalWebCamera(select_webcam_device_number, true, num);
                    Debug.Log("select_webcam_device_number:" + select_webcam_device_number);
                    var w = tex.width;
                    var h = tex.height;
                    //リサイズ
                    var firstscale_parentimage_obj = new Vector3(0.8f, 0.8f, 1.0f);
                    if (w < h)
                    {
                        var s = (float)w / h;
                        raw.gameObject.transform.localScale = new Vector3(firstscale_parentimage_obj.x * s, firstscale_parentimage_obj.y, 1f);
                    }
                    else
                    {
                        var s = (float)h / w;
                        raw.gameObject.transform.localScale = new Vector3(firstscale_parentimage_obj.x, firstscale_parentimage_obj.y * s, 1f);
                    }
                    raw.texture = tex;
                }
                else
                {
                //画像を使う処理
                //try
                //{
                    //ビデオカメラ
                    var raw = image_clone[i].GetComponentInChildren<UnityEngine.UI.RawImage>();
                    raw.enabled = false;
                    PVCM.LocalWebCamera(select_webcam_device_number, false, mcs.Pin_Number);
                    select_webcam_device_number = 404;
                    //画像
                    var sp = image_clone[i].GetComponentsInChildren<UnityEngine.UI.Image>()[0];
                    var true_value = name_list.IndexOf(filename);
                    Debug.Log("true_value" + true_value + " , " + filename + " , " + name_list[true_value] +  " , " + GSL.texture_dic[name_list[true_value]]);
                    foreach(var value in GSL.texture_dic)
                    {
                        Debug.Log("中身: " + value);
                    }
                        
                    if (localscene_flag)
                    {
                        if (name_list.Contains(filename))
                        {
                            sp.sprite = GSL.texture_dic[file_path];
                            //リサイズ
                            var firstscale_parentimage_obj = new Vector3(0.8f, 0.8f, 1.0f);
                            if (GSL.texture_dic[name_list[true_value]].texture.width < GSL.texture_dic[name_list[true_value]].texture.height)
                            {
                                var s = (float)GSL.texture_dic[name_list[true_value]].texture.width / GSL.texture_dic[name_list[true_value]].texture.height;
                                sp.gameObject.transform.localScale = new Vector3(firstscale_parentimage_obj.x * s, firstscale_parentimage_obj.y, 1f);
                            }
                            else
                            {
                                var s = (float)GSL.texture_dic[name_list[true_value]].texture.height / GSL.texture_dic[name_list[true_value]].texture.width;
                                sp.gameObject.transform.localScale = new Vector3(firstscale_parentimage_obj.x, firstscale_parentimage_obj.y * s, 1f);
                            }
                        }
                        else
                        {
                            //対応する画像がないときは表示しない
                            //何もしない
                            image_clone[i].GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "";
                        }
                    }
                    else
                    {
                        if (name_list.Contains(filename))
                        {
                            sp.sprite = OPPS.texture_dic[file_path];
                            //リサイズ
                            var firstscale_parentimage_obj = new Vector3(0.8f, 0.8f, 1.0f);
                            if (OPPS.texture_dic[name_list[true_value]].texture.width < OPPS.texture_dic[name_list[true_value]].texture.height)
                            {
                                var s = (float)OPPS.texture_dic[name_list[true_value]].texture.width / OPPS.texture_dic[name_list[true_value]].texture.height;
                                sp.gameObject.transform.localScale = new Vector3(firstscale_parentimage_obj.x * s, firstscale_parentimage_obj.y, 1f);
                            }
                            else
                            {
                                //image_clone[i].GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "";
                                var s = (float)OPPS.texture_dic[name_list[true_value]].texture.height / OPPS.texture_dic[name_list[true_value]].texture.width;
                                sp.gameObject.transform.localScale = new Vector3(firstscale_parentimage_obj.x, firstscale_parentimage_obj.y * s, 1f);
                            }
                        }
                        else
                        {
                            //対応する画像がないときは表示しない
                            //何もしない
                            image_clone[i].GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "";
                        }
                    }
                //}
                //catch(System.Exception e)
                //{
                //    Debug.Log(e);
                //}
                }


                Debug.Log("mcs.FourNumber[i]:" + mcs.FourNumber[i]);
                Debug.Log("int.Parse(mcs.FourNumber[i]):" + int.Parse(mcs.FourNumber[i]));
                if (!pin_number_list.ContainsKey(i))
                {
                    pin_number_list.Add(i, int.Parse(mcs.FourNumber[i]));
                    image_name_list.Add(i, Path.GetFileNameWithoutExtension(ToAbsolute_Path(mcs.FourImageName[i])));
                }
                else
                {
                    pin_number_list[i] = int.Parse(mcs.FourNumber[i]);
                    image_name_list[i] = (ToAbsolute_Path(Path.GetFileNameWithoutExtension(mcs.FourImageName[i])));
                }

            }


            name_tmp.text = "Mix:" + color_name_list[random_num];
        }
        else if (PVCM.webcamdevice_list.Contains(drp.captionText.text))
        {
            foreach (var obj in image_clone)
                obj.SetActive(false);
            user_image_obj.SetActive(true);
            //ボタンのテクスチャを設定する
            user_image_obj.GetComponentInChildren<Image>().enabled = false;
            var user_rawimage = user_image_obj.GetComponentInChildren<RawImage>();
            //ビデオチャット
            user_rawimage.enabled = true;
            PVCM.LocalWebCamera(select_webcam_device_number, false, mcs.Pin_Number);
            select_webcam_device_number = 404;
            select_webcam_device_number = PVCM.webcamdevice_list.IndexOf(drp.captionText.text);
            var tex = PVCM.LocalWebCamera(select_webcam_device_number, true, mcs.Pin_Number);
            var w = tex.width;
            var h = tex.height;
            //リサイズ
            var firstscale_parentimage_obj = new Vector3(0.8f, 0.8f, 1.0f);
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

            var tex_name = Path.GetFileNameWithoutExtension(drp.captionText.text);
            name_tmp.text = "Mix" + ":" +  tex_name;

        }
        else
        {
            foreach (var obj in image_clone)
                obj.SetActive(false);
            user_image_obj.SetActive(true);
            //var true_value = drp.value - PVCM.webcam_length;
            var true_value = drp.value;
            //ビデオチャット
            user_image_obj.GetComponentInChildren<RawImage>().enabled = false;
            PVCM.LocalWebCamera(select_webcam_device_number, false, mcs.Pin_Number);
            select_webcam_device_number = 404;
            //ボタンのテクスチャを設定する
            var user_image = user_image_obj.GetComponentInChildren<Image>();
            user_image.enabled = true;
            foreach(var key in GSL.texture_dic.Keys)
            {
                Debug.Log(key + "：" + GSL.texture_dic[key].name);
            }
            foreach(string s in name_list)
            {
                Debug.Log(s);
            }
            user_image.sprite = GSL.texture_dic[name_list[true_value]];
            var tex_name = Path.GetFileNameWithoutExtension(drp.captionText.text);
            name_tmp.text = "Mix" + ":" + tex_name;
            //リサイズ
            Debug.Log("GSL.texture_list[true_value]" + GSL.texture_dic[name_list[true_value]].texture.width + ":" + GSL.texture_dic[name_list[true_value]].texture.height);
            var firstscale_parentimage_obj = new Vector3(0.8f, 0.8f, 1.0f);
            if (GSL.texture_dic[name_list[true_value]].texture.width < GSL.texture_dic[name_list[true_value]].texture.height)
            {
                var s = (float)GSL.texture_dic[name_list[true_value]].texture.width / GSL.texture_dic[name_list[true_value]].texture.height;
                user_image.gameObject.transform.localScale = new Vector3(firstscale_parentimage_obj.x * s, firstscale_parentimage_obj.y, 1f);
            }
            else
            {
                var s = (float)GSL.texture_dic[name_list[true_value]].texture.height / GSL.texture_dic[name_list[true_value]].texture.width;
                user_image.gameObject.transform.localScale = new Vector3(firstscale_parentimage_obj.x, firstscale_parentimage_obj.y * s, 1f);
            }
        }
        //XML_Test
        mcs.ImageName = drp.captionText.text;
        //mcs.ImageName = ToRelativePath(drp.captionText.text);
        XML_Write();
    }

    private string ToAbsolute_Path(string relative_path)
    {

        if (relative_path.Length < 18) return relative_path;
        if (relative_path.Substring(0, 18) != "..\\YOUR_RESOURCES\\") return relative_path;

        Uri base_uri = new Uri(Application.dataPath + "\\");
        Uri absolute_uri = new Uri(base_uri, relative_path);

        return absolute_uri.LocalPath;
    }

    public void ChangeWriteVibeMan_DropDown_First()
    {
        var vibe_work_list = new List<string>(3) {"ラッチ", "ラッチ(点滅)" , "ロールオーバー"};
        //ドロップダウン
        work_dropdown.ClearOptions();
        if (localscene_flag)
            work_dropdown.AddOptions(vibe_work_list/*GSL.vibework_list*/);
        else
            work_dropdown.AddOptions(vibe_work_list/*OPPS.vibework_list*/);
        work_dropdown.value = 0;
        //image_dropdown.captionText.text = "";
        //work_dropdown.captionText.text = "ラッチ";
        work_tmp.text = work_dropdown.captionText.text;

        work_dropdown.onValueChanged.AddListener(delegate
        {
            ChangeWriteVibeMan_DropDown();
        });
    }
    public void ChangeWriteVibeMan_DropDown()
    {
        work_tmp.text = work_dropdown.captionText.text;
    }
    public void ChangeScale_DropDown_First()
    {
        //ドロップダウン
        scale_dropdown.ClearOptions();
        if (localscene_flag)
            scale_dropdown.AddOptions(GSL.panelscale_list);
        else
            scale_dropdown.AddOptions(OPPS.panelscale_list);
        scale_dropdown.value = mcs.ScaleNumber;
        //scale_dropdown.value = int.Parse(GSL.PSI.ScaleNumber[int.Parse(pin_number) - pin_startindex]);//BayatGames.SaveGameFree.SaveGame.Load<int>(scale_select + createnum_select + pin_number.ToString(), 2);
        ChangeScale();
        scale_dropdown.onValueChanged.AddListener(delegate
        {
            ChangeScale();
        });
    }
    public void ChangeScale()
    {
        parent_obj.transform.localScale = firstlocalscale * (0.5f + (0.25f * scale_dropdown.value));
        //old_scale = movesetting_buttons.transform.localScale;
        //var old_scale = movesetting_buttons.transform.localScale;
        setting_buttons.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        float pow = setting_buttons.transform.localScale.x / parent_obj.transform.localScale.x;
        setting_buttons.transform.localScale = new Vector3(setting_buttons.transform.localScale.x / parent_obj.transform.localScale.x, setting_buttons.transform.localScale.y / parent_obj.transform.localScale.y, setting_buttons.transform.localScale.z / parent_obj.transform.localScale.z);
        delete_buttons.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        delete_buttons.transform.localScale = new Vector3(delete_buttons.transform.localScale.x / parent_obj.transform.localScale.x, delete_buttons.transform.localScale.y / parent_obj.transform.localScale.y, delete_buttons.transform.localScale.z / parent_obj.transform.localScale.z);
        delete_buttons.transform.localPosition = delete_button_pos * pow;
        dragmove_buttons.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        dragmove_buttons.transform.localScale = new Vector3(dragmove_buttons.transform.localScale.x / parent_obj.transform.localScale.x, dragmove_buttons.transform.localScale.y / parent_obj.transform.localScale.y, dragmove_buttons.transform.localScale.z / parent_obj.transform.localScale.z);
        dragmove_buttons.transform.localPosition = drag_button_pos * pow;
        movereset_button.transform.localScale = new Vector3(2.1f * 0.95f, 2.1f * 0.95f, 2.1f);
        movereset_button.transform.localScale = new Vector3(movereset_button.transform.localScale.x / parent_obj.transform.localScale.x, movereset_button.transform.localScale.y / parent_obj.transform.localScale.y, movereset_button.transform.localScale.z / parent_obj.transform.localScale.z);
        movereset_button.transform.localPosition = movereset_button_pos * pow;

        //movesetting_buttons.transform.localScale = old_scale / setting_buttons.transform.localScale.x;

        name_tmp.gameObject.transform.localScale = new Vector3(2.1f * 1f, 2.1f * 1f, 2.1f * 1f);
        name_tmp.gameObject.transform.localScale = new Vector3(name_tmp.gameObject.transform.localScale.x / parent_obj.transform.localScale.x, name_tmp.gameObject.transform.localScale.y / parent_obj.transform.localScale.y, name_tmp.gameObject.transform.localScale.z / parent_obj.transform.localScale.z);
        work_tmp.gameObject.transform.localScale = new Vector3(2.1f * 1f, 2.1f * 1f, 2.1f * 1f);
        work_tmp.gameObject.transform.localScale = new Vector3(work_tmp.gameObject.transform.localScale.x / parent_obj.transform.localScale.x, work_tmp.gameObject.transform.localScale.y / parent_obj.transform.localScale.y, work_tmp.gameObject.transform.localScale.z / parent_obj.transform.localScale.z);

        //GSL.PSI.ScaleNumber[int.Parse(pin_number) - pin_startindex] = scale_dropdown.value.ToString();//BayatGames.SaveGameFree.SaveGame.Save(scale_select + createnum_select + pin_number.ToString(), scale_dropdown.value);
        Debug.Log("scaledrop" + scale_dropdown.value);
        //マウスオーバーの再計算
        GetComponent<ButtonMouseOver>().ScaleChanging();
        //StartCoroutine(GSL.EveryTime_SetPriset());
        
        //XML_Test
        mcs.ScaleNumber = scale_dropdown.value;
        XML_Write();
        //意地
        foreach (var i in image_clone)
        {
            i.GetComponentInChildren<BoxCollider2D>().edgeRadius = 20 * parent_obj.transform.localScale.x;
        }

    }
    public void ChangeOpacity_DropDown_First()
    {
        //ドロップダウン
        opacity_dropdown.ClearOptions();
        if (localscene_flag)
            opacity_dropdown.AddOptions(GSL.panelopacity_list);
        else
            opacity_dropdown.AddOptions(OPPS.panelopacity_list);
        opacity_dropdown.value = mcs.OpacityNumber;//int.Parse(GSL.PSI.OpacityNumber[int.Parse(pin_number) - pin_startindex]);//BayatGames.SaveGameFree.SaveGame.Load<int>(rotate_select + createnum_select + pin_number.ToString(), 0);
        ChangeOpacity();
        opacity_dropdown.onValueChanged.AddListener(delegate
        {
            ChangeOpacity();
        });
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

        var _image = this.gameObject.GetComponentInChildren<Image>();//this.gameObject.GetComponent<Image>();
        _image.color = new Color(_image.color.r, _image.color.g, _image.color.b, opacity);
        for(int i = 0; i < image_clone.Length; i++)
        {
            var user_image = image_clone[i].GetComponentsInChildren<Image>()[0];
            var user_rawimage = image_clone[i].GetComponentInChildren<RawImage>();
            user_image.color = new Color(user_image.color.r, user_image.color.g, user_image.color.b, opacity);
            user_rawimage.color = new Color(user_rawimage.color.r, user_rawimage.color.g, user_rawimage.color.b, opacity);
        }

        //XML_Test
        mcs.OpacityNumber = opacity_dropdown.value;
        XML_Write();
    }
    public void ChangeIntraction_DropDown_First()
    {
        intraction_dropdown.ClearOptions();
        intraction_dropdown.AddOptions(PM.dropdown_list);
        foreach(var d in PM.dropdown_list)
        {
            Debug.Log("d:"+d);
        }

        intraction_dropdown.value = mcs.IntractionNumber;
        intraction_dropdown.onValueChanged.AddListener(delegate
        {
            ChangeIntraction();
        });
        //トグル
        intraction_reject_toggle.isOn = mcs.IntractionReject_Flag;
        intraction_reject_toggle.onValueChanged.AddListener(delegate
        {
            ChangeIntraction();
        });
    }
    public void ChangeIntraction()
    {
        mcs.IntractionNumber = intraction_dropdown.value;
        mcs.IntractionReject_Flag = intraction_reject_toggle.isOn;
        XML_Write();
    }

    #endregion

    #region<//ボタンを押したときの処理の定義>
    public void ClickPinButton(GameObject obj)
    {
        if (localscene_flag)
        {
            if (!GSL.panelsetting_flag)
            {

                string brank = ":";
                string next = "\n";

                if (work_dropdown.value == 0)
                {
                    //ラッチ
                    string number = "7";
                    foreach (var p in pin_number_list.Values)
                    {
                        string pin = (p + pin_startindex).ToString();
                        string WriteMessage = number + brank + pin + next;
                        Debug.Log("WriteMessage" + WriteMessage);
                        #if !UNITY_WEBGL
                        SerialManager.Write(WriteMessage);
                        #endif
                    }
                    StartCoroutine(RachOn_So_Wait(1.0f, 1.0f));
                    StartCoroutine(GSL.Ratch_WaitCorutine(this.gameObject));
                }
                else if (work_dropdown.value == 1)
                {
                    //点滅
                    //string pin = (GSL.panel_objs.IndexOf(obj) + pin_startindex).ToString();
                    //string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                    //string number = "7";
                    //string WriteMessage = number + brank + pin + next;
                    //Debug.Log("WriteMessage" + WriteMessage);
                    //SerialManager.Write(WriteMessage);
                    StartCoroutine(BlinkingOn_So_Wait(0.5f, 0.5f));
                    StartCoroutine(GSL.Ratch_WaitCorutine(this.gameObject));
                }
                else if (work_dropdown.value == 2)
                {
                    //マウスオーバーの時
                    //ラッチ
                    string number = "7";
                    foreach (var p in pin_number_list.Values)
                    {
                        string pin = (p + pin_startindex).ToString();
                        string WriteMessage = number + brank + pin + next;
                        Debug.Log("WriteMessage" + WriteMessage);
                        #if !UNITY_WEBGL
                        SerialManager.Write(WriteMessage);
                        #endif
                    }
                    StartCoroutine(RachOn_So_Wait(1.0f, 1.0f));
                    StartCoroutine(GSL.Ratch_WaitCorutine(this.gameObject));
                }
            }
            else
            {
                DrawLinkLine();
            }
        }
        else
        {
            if (!OPPS.panelsetting_flag)
            {

                string brank = ":";
                string next = "\n";
                // 現在の時間を取得
                TimeSpan nowTime = DateTime.Now.TimeOfDay;
                string formattedTime = string.Format("{0:hh\\:mm\\:ss}", nowTime);

                if (OnlinePortPanel_Manager.modeselect_flag == 1)
                {
                    //マウスオーバーの時
                    //ラッチ
                    string number = "7";
                    foreach (var p in pin_number_list.Values)
                    {
                        if (p != 9)
                        {
                            string time = "0";
                            string pin = (p + pin_startindex).ToString();
                            string WriteMessage = number + brank + pin + next;
                            Debug.Log("WriteMessage" + WriteMessage);
                            //SerialManager.Write(WriteMessage);
                            VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "ラッチ", time, pin, formattedTime);
                        }
                    }
                    StartCoroutine(RachOn_So_Wait(1.0f, 1.0f));
                    //StartCoroutine(VMS.Ratch_WaitCorutine(this.gameObject));
                }
                else
                {
                    if (work_dropdown.value == 0)
                    {
                        //ラッチ
                        string number = "7";
                        foreach (var p in pin_number_list.Values)
                        {
                            if (p != 9)
                            {
                                string time = "0";
                                string pin = (p + pin_startindex).ToString();
                                string WriteMessage = number + brank + pin + next;
                                Debug.Log("WriteMessage" + WriteMessage);
                                //SerialManager.Write(WriteMessage);
                                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "ラッチ", time, pin, formattedTime);
                            }
                        }
                        StartCoroutine(RachOn_So_Wait(1.0f, 1.0f));
                        //StartCoroutine(VMS.Ratch_WaitCorutine(this.gameObject));
                    }
                    else if (work_dropdown.value == 1)
                    {
                        //点滅
                        //string pin = (GSL.panel_objs.IndexOf(obj) + pin_startindex).ToString();
                        //string pin = (int.Parse(pin_number) + pin_startindex).ToString();
                        //string number = "7";
                        //string WriteMessage = number + brank + pin + next;
                        //Debug.Log("WriteMessage" + WriteMessage);
                        //SerialManager.Write(WriteMessage);
                        string number = "7";
                        foreach (var p in pin_number_list.Values)
                        {
                            if (p != 9)
                            {
                                string time = "0";
                                string pin = (p + pin_startindex).ToString();
                                string WriteMessage = number + brank + pin + next;
                                Debug.Log("WriteMessage" + WriteMessage);
                                VMS.PunRPC_VibeWrite_Send(WriteMessage, PhotonNetwork.player.NickName, "ラッチ(点滅)", time, pin, formattedTime);
                            }
                        }
                        StartCoroutine(BlinkingOn_So_Wait(0.5f, 0.5f));
                    }
                }

                /*
                StartCoroutine(PM.InstanceParticleObjectAndPlay(this.gameObject.transform.localPosition, scale_dropdown.value, gameObject, intraction_dropdown.value, intraction_reject_toggle.isOn));
                //音声が保存されているか確認する
                foreach (var n in image_name_list.Values)
                {
                    OPPS.RecordChack(n);
                }
                */
            }
        }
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
    private IEnumerator RachOn_So_Wait(float wait_time, float maxtime)
    {

        if (!rach_on_flag)
        {
            StartCoroutine(PM.InstanceParticleObjectAndPlay(this.gameObject.transform.localPosition, scale_dropdown.value, gameObject, intraction_dropdown.value, intraction_reject_toggle.isOn));
            //音声が保存されているか確認する
            foreach (var n in image_name_list.Values)
            {
                if (localscene_flag)
                    GSL.RecordChack(n);
                else
                    OPPS.RecordChack(n);
            }

            RatchButtonIS_Playing = true;
            //GeneralButtonIS_Playing = true;
            yield return null;
            if (localscene_flag)
                StartCoroutine(GSL.CheckRachButtonIsPlaying(gameObject));
            else
                StartCoroutine(VMS.CheckRachButtonIsPlaying(gameObject));

            workingstate_tmp.enabled = true;
            workingstate_tmp.text = "動作中";//"ラッチ\n動作中";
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

            //t_image.raycastTarget = true;
        }
        else
        {
            RatchButtonIS_Playing = false;
            //GeneralButtonIS_Playing = false;

            //t_image.raycastTarget = true;

            rach_on_flag = false;
            workingstate_tmp.enabled = false;
            workingstate_tmp.text = "";
            //StopCoroutine(RachOn_So_Wait_cor);

            yield return null;
            if (localscene_flag)
                StartCoroutine(GSL.CheckRachButtonIsPlaying(gameObject));
            else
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
    private IEnumerator BlinkingOn_So_Wait(float wait_time, float maxtime)
    {
        Debug.Log("Blinking");

        if (!blinking_bool)
        {
            //パーティクル再生
            StartCoroutine(PM.InstanceParticleObjectAndPlay(this.gameObject.transform.localPosition, scale_dropdown.value, gameObject, intraction_dropdown.value, intraction_reject_toggle.isOn));
            //音声が保存されているか確認する
            foreach (var n in image_name_list.Values)
            {
                if (localscene_flag)
                    GSL.RecordChack(n);
                else
                    OPPS.RecordChack(n);

            }
            //GSL.RecordChack(tex_name);

            blinking_bool = true;
            List<string> WriteMessages = new List<string>();
            foreach (var p in pin_number_list.Values)
            {
                string brank = ":";
                string next = "\n";
                string pin = (p + pin_startindex).ToString();
                string number = "7";
                string WriteMessage = number + brank + pin + next;
                Debug.Log("WriteMessage" + WriteMessage);
                WriteMessages.Add(WriteMessage);
            }

            RatchButtonIS_Playing = true;
            //GeneralButtonIS_Playing = true;
            yield return null;
            if (localscene_flag)
                StartCoroutine(GSL.CheckRachButtonIsPlaying(gameObject));
            else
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
            while (blinking_bool)
            {
                RachOn_So_Wait_cor = ClickOn_Image(maxtime);
                foreach (var WriteMessage in WriteMessages)
                {
                    #if !UNITY_WEBGL
                    SerialManager.Write(WriteMessage);
                    #endif
                    Debug.Log("WriteMessage" + WriteMessage);
                }
                rach_on_flag = true;
                StartCoroutine(RachOn_So_Wait_cor);
                yield return new WaitForSeconds(maxtime);
                foreach (var WriteMessage in WriteMessages)
                {
                    #if !UNITY_WEBGL
                    SerialManager.Write(WriteMessage);
                    #endif
                    Debug.Log("WriteMessage" + WriteMessage);
                }
                rach_on_flag = false;
                StartCoroutine(RachOn_So_Wait_cor);
                yield return new WaitForSeconds(maxtime);
            }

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
            if (localscene_flag)
                StartCoroutine(GSL.CheckRachButtonIsPlaying(gameObject));
            else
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
    #endregion

    public void ChangeMovePositionSet_First()
    {
        //x軸移動
        float x_ = mcs.MoveNumber_X;//BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_x + createnum_select + pin_number.ToString(), 0);
        if (x_ == 0f)
            x_ = parent_obj.transform.localPosition.x;
        float y_ = mcs.MoveNumber_Y;//BayatGames.SaveGameFree.SaveGame.Load<int>(move_select_y + createnum_select + pin_number.ToString(), 0);
        if (y_ == 0f)
            y_ = parent_obj.transform.localPosition.y;
        //parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x + (movelength * x_), parent_obj.transform.localPosition.y + (movelength * y_), parent_obj.transform.localPosition.z);
        parent_obj.transform.localPosition = new Vector3(x_, y_, parent_obj.transform.localPosition.z);

        Debug.Log("x_ :" + x_ + " y_ :" + y_);
    }
    public void MovePanel(int num)
    {
        switch (num)
        {
            case 0:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x + movelength, parent_obj.transform.localPosition.y, parent_obj.transform.localPosition.z);
                mcs.MoveNumber_X = parent_obj.transform.localPosition.x;//(x_ +1).ToString();
                break;
            case 1:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x - movelength, parent_obj.transform.localPosition.y, parent_obj.transform.localPosition.z);
                mcs.MoveNumber_X = parent_obj.transform.localPosition.x;
                break;
            case 2:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x, parent_obj.transform.localPosition.y + movelength, parent_obj.transform.localPosition.z);
                mcs.MoveNumber_Y = parent_obj.transform.localPosition.y;
                break;
            case 3:
                parent_obj.transform.localPosition = new Vector3(parent_obj.transform.localPosition.x, parent_obj.transform.localPosition.y - movelength, parent_obj.transform.localPosition.z);
                mcs.MoveNumber_Y = parent_obj.transform.localPosition.y;
                break;
            case 4:
                //自由移動のやつ
                mcs.MoveNumber_X = parent_obj.transform.localPosition.x;
                mcs.MoveNumber_Y = parent_obj.transform.localPosition.y;
                break;
        }
        //マウスオーバーの再計算
        GetComponent<ButtonMouseOver>().ScaleChanging();
        XML_Write();

        DrawLinkLine();
    }

    /// <summary>
    /// ドラッグして動かすボタンが押されたとき
    /// MixPanelのDrag_MoveButtonにイベント張り付け済み
    /// </summary>
    /// <param name="layerIndex"></param>
    public void OnDragMove()
    {
        ClearLinkLine();
    }

    //マウスオーバーになったときの動き方のテキスト表示
    public void MouseOver_WorkingText(bool which)
    {
        work_tmp.text = work_dropdown.captionText.text; //work_arry[work_dropdown.value];
        /*
        if (which)
        {
            //マウスオーバーが有効となるとき
            work_tmp.text = "マウスオーバー";
        }
        else
        {
            //マウスオーバーが無効となるとき
            //work_tmp.text = work_arry[work_dropdown.value];
            work_tmp.text = "ラッチ";
        }
        */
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


    #region<パネルを削除する>
    public void DeleteObject()
    {
        if (localscene_flag)
        {
            GSL.panelsettings_list.Remove(setting_buttons);
            GSL.dragsettings_list.Remove(dragmove_buttons);
            GSL.panel_objs.Remove(this.gameObject);
            GSL.mixing_obj_list.Remove(this.gameObject);
            XMLManager.XML_MixCard_Remove((GSL.preset_dropdown.value + 1), int.Parse(GSL.panelSettingInfo.CreatePanelNumber), mcs.Pin_Number);
        }
        else
        {
            OPPS.panelsettings_list.Remove(setting_buttons);
            OPPS.dragsettings_list.Remove(dragmove_buttons);
            OPPS.panel_objs.Remove(this.gameObject);
            OPPS.mixing_obj_list.Remove(this.gameObject);
            XMLManager.XML_MixCard_Remove(online_key_num + (OPPS.preset_dropdown.value + 1), int.Parse(OPPS.PSI.CreatePanelNumber), mcs.Pin_Number);

        }
        //LinkLine
        Panel_LinkLine_Manager.Reject_MixPanelScript(this);
        ClearLinkLine();
        StartCoroutine(Panel_LinkLine_Manager.CretateLinkLine());

        Destroy(this.gameObject);
    }

    public void ExtendCoverObject(bool which)
    {
        var imgs = GetComponentsInChildren<Image>();
        foreach (var i in imgs)
        {
            if (i.tag == "hidepanel")
            {
                i.enabled = which;
            }
        }

    }
    #endregion

    #region<注視選択>

    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        if (localscene_flag)
        {
            /*
            if (LocalPortPanel_Manager.modeselect_flag == 0)
            {
                if (!GSL.panelsetting_flag)
                    enter_flag = true;
                time = 0f;
                dwell_image.fillAmount = 0f;
                //GetComponent<Image>().raycastTarget = true;
            }
            else if (LocalPortPanel_Manager.modeselect_flag == 1)
            {
                //GetComponent<Image>().raycastTarget = false;
            }
            else if (LocalPortPanel_Manager.modeselect_flag == 2)
            {
                //enter_flag = false;
                //GetComponent<Image>().raycastTarget = false;
            }
            */
        }
        else
        {
            /*
            if (OnlinePortPanel_Manager.modeselect_flag == 0)
            {
                if (!OPPS.panelsetting_flag)
                    enter_flag = true;
                time = 0f;
                dwell_image.fillAmount = 0f;
                //GetComponent<Image>().raycastTarget = true;
            }
            else if (OnlinePortPanel_Manager.modeselect_flag == 1)
            {
                //GetComponent<Image>().raycastTarget = false;
            }
            else if (OnlinePortPanel_Manager.modeselect_flag == 2)
            {
                //enter_flag = false;
                //GetComponent<Image>().raycastTarget = false;
            }
            */
        }
    }

    //Detect when Cursor leaves the GameObject
    public void OnPointerExit(PointerEventData pointerEventData)
    {
        if (localscene_flag)
        {
            /*
            if (LocalPortPanel_Manager.modeselect_flag == 0)
            {
                enter_flag = false;
                time = 0f;
                dwell_image.fillAmount = 0f;
            }
            else if (LocalPortPanel_Manager.modeselect_flag == 1)
            {

            }
            else if (LocalPortPanel_Manager.modeselect_flag == 2)
            {

            }
            */
        }
        else
        {
            /*
            if (OnlinePortPanel_Manager.modeselect_flag == 0)
            {
                //if (!OPPS.panelsetting_flag)
                enter_flag = false;
                time = 0f;
                dwell_image.fillAmount = 0f;
            }
            else if (OnlinePortPanel_Manager.modeselect_flag == 1)
            {

            }
            else if (OnlinePortPanel_Manager.modeselect_flag == 2)
            {

            }
            */
        }
    }

    private void FixedUpdate()
    {
        if (localscene_flag)
        {
            if (!LocalPortPanel_Manager.GeneralButtonIS_Playing)
            {
                if (GSL.RatchButtonIS_Playing)
                {

                    if (work_dropdown.value != 0 && work_dropdown.value != 1 && work_dropdown.value != 2)
                    {
                        //ラッチが起動中は、タイマー動作のボタンを押せないようにする
                        if (this_btn.interactable)
                            this_btn.interactable = false;
                    }
                    else
                    {
                        /*
                        if (!t_image.raycastTarget)
                            t_image.raycastTarget = true;
                        */
                    }
                }
                else
                {
                    //Debug.Log("Ratch & VIbe false");
                    //Debug.Log("t_raycast:" + t_image.raycastTarget + " num:" + pin_number);
                }
            }

            /*
            if (enter_flag)
            {
                if (LocalPortPanel_Manager.modeselect_flag == 0)
                {
                    time += Time.deltaTime;
                    dwell_image.fillAmount = time / GSL.dwell_time;
                    if (time >= GSL.dwell_time)
                    {
                        GetComponent<Button>().onClick.Invoke();
                        time = 0f;
                        dwell_image.fillAmount = 0f;
                    }
                }
            }
            */
        }
        else
        {
            if (online_state_receve_flag)
            {
                //if (this_btn.interactable)
                //    this_btn.interactable = false;
                /*
                if (t_image.raycastTarget)
                {
                    try
                    {
                        t_image.raycastTarget = false;
                    }
                    catch (System.Exception e)
                    {
                        Debug.Log(e);
                    }
                }
                */
            }
            else
            {
                if (!OnlinePortPanel_Manager.GeneralButtonIS_Playing)
                {
                    if (VMS.RatchButtonIS_Playing)
                    {
                        /*
                        if (work_dropdown.value != 1 && work_dropdown.value != 2 && work_dropdown.value != 3)
                        {
                            if (this_btn.interactable)
                                this_btn.interactable = false;
                        }
                        */
                        /*
                        if (OnlinePortPanel_Manager.modeselect_flag != 1)
                        {
                            Debug.Log("work_dropdown.value:"+work_dropdown.value);
                            if (work_dropdown.value != 1 && work_dropdown.value != 2 && work_dropdown.value != 3)
                            {
                                if (this_btn.interactable)
                                    this_btn.interactable = false;
                            }
                            else
                            {
                            }
                        }
                        else
                        {
                        }
                        */
                    }
                    else
                    {
                        //Debug.Log("Ratch & VIbe false");
                        //Debug.Log("t_raycast:" + t_image.raycastTarget + " num:" + pin_number);
                    }
                }

                /*
                if (enter_flag)
                {
                    if (OnlinePortPanel_Manager.modeselect_flag == 0)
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
        }
    }

    #endregion

    #region<XMLに書き込んだりする>

    public XMLManager.MixCardSetting mcs { get; set; }

    public void XML_Write()
    {
        if (localscene_flag)
            XMLManager.XML_MixCard_Write((GSL.preset_dropdown.value + 1), int.Parse(GSL.panelSettingInfo.CreatePanelNumber), mcs.Pin_Number, mcs);
        else
            XMLManager.XML_MixCard_Write(online_key_num + (OPPS.preset_dropdown.value + 1), int.Parse(OPPS.PSI.CreatePanelNumber), mcs.Pin_Number, mcs);
    }

    #endregion

    #region<カードの動作をリセットするメソッド>
    public void CardPlaying_Reset()
    {
        if (rach_on_flag)
        {
            StartCoroutine(RachOn_So_Wait(1.0f, 1.0f));
            if (localscene_flag)
                StartCoroutine(GSL.Ratch_WaitCorutine(this.gameObject));
            //else
                //StartCoroutine(VMS.Ratch_WaitCorutine(this.gameObject));
        }
        /*
        else if (blinking_bool)
        {
            StartCoroutine(BlinkingOn_So_Wait(0.5f, 0.5f));
            StartCoroutine(GSL.Ratch_WaitCorutine(this.gameObject));
        }
        else if (timer_on_flag)
        {
        }
        */
    }
    #endregion

    #region<デフォルトに戻すボタン>
    public void DefaultPosition_Button()
    {
        //scale_dropdown.value = 2;
        //自由移動のやつ
        mcs.MoveNumber_X = 0;
        mcs.MoveNumber_Y = 0;
        parent_obj.transform.localPosition = firstlocalposition;
        //マウスオーバーの再計算
        GetComponent<ButtonMouseOver>().ScaleChanging();
        XML_Write();
    }
    public void DefaultScale_Button()
    {
        scale_dropdown.value = 2;
    }
    #endregion

    #region<<MixPanelに格納されているカードとのリンクを表示する>>
    public void DrawLinkLine()
    {
        ClearLinkLine();
        StartCoroutine(Panel_LinkLine_Manager.CretateLinkLine());
        //linkline_parent_card_script = this;
    }

    void ClearLinkLine()
    {
        //linkline_parent_card_script = null;
        Panel_LinkLine_Manager.Reset_LinkLineObject();
    }
    #endregion
}
