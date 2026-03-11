using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class BackGroundChange : MonoBehaviour
{
    const string PANEL_CREATE = "titlemanager_createnumber";
    const string PANEL_CREATE_ONLINE = "titlemanager_createnumber_online";
    const string PRESET_NUMBER = "preset_number";
    const string PRESET_NUMBER_ONLINE = "preset_number_online";
    const int online_key_num = 10;
    //背景の画像を変更する
    private static List<string> color_string = new List<string>(3) { "デフォルト", "黒", "白" };
    private static List<Color> color_data = new List<Color>(3) { new Color(192f / 255f, 213f / 255f, 253f / 255f), Color.black, Color.white };
    [SerializeField]
    private Sprite[] color_sprites;

    [SerializeField]
    private Image background_image;
    [SerializeField]
    private RawImage rawimage;
    private WebCamTexture webcamtex;

    [SerializeField]
    TMPro.TMP_Dropdown image_dropdown;
    GroupSessionLocal GSL;
    private List<string> name_list;
    private const string pin_sprit = "pin_sprit_";
    private string pin_number = "9";
    private string createnum_select;
    [SerializeField]
    private GameObject parentimage_obj;
    private Vector3 firstscale_parentimage_obj;

    OnlinePortPanelStates OPPS;
    PhotonVideoChatManager PVCM;

    private bool whichimageused_flag;
    private bool backgroundimageenable_flag;
    [SerializeField]
    private Image[] backgroundenable_images;
    [SerializeField]
    private Sprite[] image_sprites;
    [SerializeField]
    private Sprite webcam_sprite;

    private int select_webcam_device_number = 0;

    int defalt_sprite_number=0;

    private void Start()
    {
        createnum_select = TitleManager.createnumber.ToString() + "_";
        firstscale_parentimage_obj = parentimage_obj.transform.localScale;
        name_list = new List<string>();

        StartCoroutine(StartManager());
    }

    private IEnumerator StartManager()
    {
        yield return new WaitForSeconds(1f);

        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        int num = scene.buildIndex;
        //UnityEngine.Debug.Log("SceneManager.ActiveScene " + num.ToString());

        switch (num)
        {
            case 0:
                //titlescene
                this.enabled = false;
                yield break;
            case 1:
                //vibemanstate
                break;
            case 2:
                //ratchandtimerscene
                break;
            case 3:
                //groupsessionscene
                if (!PhotonNetwork.connected)
                {
                    break;
                }
                else
                {
                    this.enabled = false;
                    yield break;
                }
        }

        TextureEnableChange_Method(true);

        PVCM = FindObjectOfType<PhotonVideoChatManager>();
        if (PhotonNetwork.connected)
        {
            OPPS = FindObjectOfType<OnlinePortPanelStates>();
            while (true)
            {
                yield return new WaitForSeconds(0.1f);
                if (OPPS.directory_download_complete_flag)
                    break;
            }

            StartCoroutine(ChangeImage_DropDown_First());
        }
        else
        {
            //NotHere
            GSL = FindObjectOfType<GroupSessionLocal>();
            while (true)
            {
                yield return new WaitForSeconds(0.1f);
                if (GSL.directory_download_complete_flag)
                    break;
            }
            StartCoroutine(ChangeImage_DropDown_First_Local());
        }

    }

    /// <summary>
    /// 背景画像を変更する要素を追加するオプション
    /// </summary>
    private List<TMPro.TMP_Dropdown.OptionData> BackGroundColorChangeAddOption()
    {
        //Sprite sp = null;
        var op_list = new List<TMPro.TMP_Dropdown.OptionData>();
        for(int i = 0;i < color_string.Count; i++)
        {
            op_list.Add(new TMPro.TMP_Dropdown.OptionData(color_string[i],color_sprites[i]));
        }
        return op_list;
    }

    #region<Online>
    private IEnumerator ChangeImage_DropDown_First()
    {
        Debug.Log("Online");
        //ドロップダウン
        image_dropdown.ClearOptions();
        /*
        for (int i = 0; i < PVCM.webcam_length; i++)
        {
            image_dropdown.options.Add(new TMPro.TMP_Dropdown.OptionData(PVCM.webcamdevice_list[i], webcam_sprite));
        }
        */
        image_dropdown.AddOptions(BackGroundColorChangeAddOption());

        image_dropdown.AddOptions(OPPS.op_data);

        //イメージをセット
        PVCM.RawImageSet(int.Parse(pin_number), rawimage);

        //接続しているプレイヤーのビデオチャット情報を要求
        FindObjectOfType<PhotonVideoChatManager>().CallOnlinePlayer_RawImage();

        var ops = image_dropdown.options;
        foreach (var op in ops)
        {
            name_list.Add(op.text);
            if (op.text == "デフォルト")
            {
                defalt_sprite_number = ops.IndexOf(op);
            }
        }

        string name;
        Debug.Log("DATA_" + online_key_num + BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER_ONLINE, "1") + "::" + BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE_ONLINE, 3));
        yield return name = XMLManager.XML_BackGround_Read(online_key_num + int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER_ONLINE, "1")), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE_ONLINE, 3));
        yield return null;

        Debug.Log(name);
        Debug.Log(defalt_sprite_number);
        if (name == "デフォルト")
        {
            image_dropdown.value = defalt_sprite_number;
        }
        else
        {
            //var name = BayatGames.SaveGameFree.SaveGame.Load<string>(pin_sprit + createnum_select + pin_number.ToString());
            if (name_list.Contains(name))
            {
                var num = name_list.IndexOf(name);
                image_dropdown.value = num;
            }
            else
            {
                image_dropdown.value = defalt_sprite_number;
            }
        }

        //ボタンのテクスチャを設定する
        ChangeImage_DropDown(image_dropdown,false);
        //parentimage_obj.GetComponent<Image>().sprite = GSL.texture_list[image_dropdown.value];
        //name_tmp.text = image_dropdown.captionText.text;

        //ドロップダウンのコンポーネントにメソッドを定義
        image_dropdown.onValueChanged.AddListener(delegate
        {
            Debug.Log("BackGround_Change");
            ChangeImage_DropDown(image_dropdown,true);
        });

        Debug.Log("defalt_sprite_number" + defalt_sprite_number);
    }

    private int save_webcamchoice = 100;
    //ドロップダウンの処理
    public void ChangeImage_DropDown(TMPro.TMP_Dropdown drp, bool save)
    {
        if (backgroundimageenable_flag)
        {
            PVCM.PlayerID_Remove(0, save_webcamchoice);

            if (PVCM.rawimagename_list.Contains(drp.captionText.text))
            {
                var true_text = drp.captionText.text.Split('_')[0];
                var true_number = drp.captionText.text.Split('_')[1];

                //ボタンのテクスチャを設定する
                background_image.enabled = false;
                //ビデオチャット
                rawimage.enabled = true;
                PVCM.LocalWebCamera(select_webcam_device_number, false, int.Parse(pin_number));
                select_webcam_device_number = 404;

                var pl = PhotonNetwork.playerList;
                int player_id = 0;
                foreach (var p in pl)
                {
                    if (p.NickName == true_text)
                    {
                        player_id = p.ID;
                        break;
                    }
                }
                int pinnumber_devicenumber = (int.Parse(pin_number) * 10) + int.Parse(true_number);
                int playerid_devicenumber = player_id * 10 + int.Parse(true_number);
                PVCM.PlayerID_Set(playerid_devicenumber, pinnumber_devicenumber);
                save_webcamchoice = pinnumber_devicenumber;

                whichimageused_flag = false;



            }
            else if (PVCM.webcamdevice_list.Contains(drp.captionText.text))
            {
                //ウェブカメラ
                whichimageused_flag = false;

                //ボタンのテクスチャを設定する
                background_image.enabled = false;
                //ビデオチャット
                rawimage.enabled = true;
                PVCM.LocalWebCamera(select_webcam_device_number, false, int.Parse(pin_number));
                select_webcam_device_number = 404;
                //rawimage.texture = PVCM.LocalWebCamera();
                select_webcam_device_number = PVCM.webcamdevice_list.IndexOf(drp.captionText.text);
                var tex = PVCM.LocalWebCamera(select_webcam_device_number, true, int.Parse(pin_number));
                var w = tex.width;
                var h = tex.height;

                var rawimage_rt = rawimage.gameObject.GetComponent<RectTransform>();
                var rawimage_vec = new Vector3(1.0f, 1.0f, 1.0f);
                //取得した画像の解像度に合うようにテクスチャサイズを変更
                var parent_obj_size = rawimage_rt.sizeDelta;
                float x = tex.width / parent_obj_size.x;
                float y = tex.height / parent_obj_size.y;
                rawimage_rt.localScale = new Vector3(rawimage_vec.x * x, rawimage_vec.y * y, 1f);
                rawimage_vec = rawimage_rt.localScale;
                //画面に合わせて拡大及び縮小
                float arc_x = parent_obj_size.x / tex.width;
                float arc_y = parent_obj_size.y / tex.height;
                float arc_s;
                if (arc_x < arc_y)
                    arc_s = arc_x;
                else
                    arc_s = arc_y;
                rawimage_rt.localScale = new Vector3(rawimage_vec.x * arc_s, rawimage_vec.y * arc_s, 1f);

                rawimage.texture = tex;
                //rawimage.material.mainTexture = tex;

                var true_value = drp.value;
                //BayatGames.SaveGameFree.SaveGame.Save(pin_sprit + createnum_select + pin_number.ToString(), name_list[true_value]);
                if (save)
                    XMLManager.XML_BackGround_Write(online_key_num + int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER_ONLINE, "1")), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE_ONLINE, 3), name_list[true_value]);

            }
            else if (color_string.Contains(drp.captionText.text))
            {
                //背景色
                whichimageused_flag = true;
                if (rawimage.texture != null)
                {
                    //Destroy(rawimage.texture);
                }

                //var true_value = drp.value;

                var txt = drp.captionText.text;
                //ビデオチャット
                rawimage.enabled = false;
                PVCM.LocalWebCamera(select_webcam_device_number, false, int.Parse(pin_number));
                select_webcam_device_number = 404;

                //ボタンのテクスチャを設定する
                background_image.enabled = true;
                background_image.sprite = null;

                background_image.color = color_data[color_string.IndexOf(txt)];

                firstscale_parentimage_obj = new Vector3(1.0f, 1.0f, 1.0f);
                parentimage_obj.transform.localScale = firstscale_parentimage_obj;

                var true_value = drp.value;
                //BayatGames.SaveGameFree.SaveGame.Save(pin_sprit + createnum_select + pin_number.ToString(), name_list[true_value]);
                if (save)
                    XMLManager.XML_BackGround_Write(online_key_num + int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER_ONLINE, "1")), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE_ONLINE, 3), name_list[true_value]);

            }
            else
            {
                whichimageused_flag = true;

                //ビデオチャットと背景色の分を引いた値
                //var true_value = drp.value - (color_string.Count + PVCM.webcam_length);
                var true_value = drp.value;

                //ビデオチャット
                rawimage.enabled = false;
                PVCM.LocalWebCamera(select_webcam_device_number, false, int.Parse(pin_number));
                select_webcam_device_number = 404;

                //ボタンのテクスチャを設定する
                background_image.enabled = true;
                background_image.sprite = OPPS.texture_dic[name_list[true_value]];
                background_image.color = Color.white;

                //リサイズ
                Debug.Log("OPPS.texture_list[true_value]" + OPPS.texture_dic[name_list[true_value]].texture.width + ":" + OPPS.texture_dic[name_list[true_value]].texture.height);
                firstscale_parentimage_obj = new Vector3(1.0f, 1.0f, 1.0f);
                //取得した画像の解像度に合うようにテクスチャサイズを変更
                var parent_obj_size = parentimage_obj.GetComponent<RectTransform>().sizeDelta;
                double x = OPPS.texture_dic[name_list[true_value]].texture.width / parent_obj_size.x;
                double y = OPPS.texture_dic[name_list[true_value]].texture.height / parent_obj_size.y;
                parentimage_obj.transform.localScale = new Vector3((float)(firstscale_parentimage_obj.x * x), (float)(firstscale_parentimage_obj.y * y), 1f);
                firstscale_parentimage_obj = parentimage_obj.transform.localScale;
                //画面に合わせて拡大及び縮小
                float arc_x = parent_obj_size.x / OPPS.texture_dic[name_list[true_value]].texture.width;
                float arc_y = parent_obj_size.y / OPPS.texture_dic[name_list[true_value]].texture.height;
                float arc_s;
                if (arc_x < arc_y)
                    arc_s = arc_x;
                else
                    arc_s = arc_y;
                parentimage_obj.transform.localScale = new Vector3(firstscale_parentimage_obj.x * arc_s, firstscale_parentimage_obj.y * arc_s, 1f);


                //BayatGames.SaveGameFree.SaveGame.Save(pin_sprit + createnum_select + pin_number.ToString(), name_list[true_value]);
                if (save)
                    XMLManager.XML_BackGround_Write(online_key_num + int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER_ONLINE, "1")), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE_ONLINE, 3), name_list[true_value]);

                Debug.Log("drp" + drp.value);
            }

        }
        //name_tmp.text = pin_number;

    }
    #endregion

    #region<Local>
    public IEnumerator ChangeImage_DropDown_First_Local()
    {

        //ドロップダウン
        image_dropdown.ClearOptions();

        for(int i = 0; i < PVCM.webcamdevice_list.Count; i++)
        {
            image_dropdown.options.Add(new TMPro.TMP_Dropdown.OptionData("音あり:"+PVCM.webcamdevice_list[i], webcam_sprite));
            image_dropdown.options.Add(new TMPro.TMP_Dropdown.OptionData("音なし:"+PVCM.webcamdevice_list[i], webcam_sprite));
        }
        image_dropdown.AddOptions(BackGroundColorChangeAddOption());

        image_dropdown.AddOptions(GSL.op_data);

        defalt_sprite_number = 0;
        var ops = image_dropdown.options;
        foreach (var op in ops)
        {
            name_list.Add(op.text);
            if (op.text == "デフォルト")
            {
                defalt_sprite_number = ops.IndexOf(op);
            }
        }

        string name;
        //Debug.Log("DATA_" + BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER,"1")+ "::" + BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE,3));
        yield return name = XMLManager.XML_BackGround_Read(int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER, "1")), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE, 3));
        yield return null;
        /*
        var cor = XMLManager.NextXML_BackGroundNameRead_First(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE).ToString());
        yield return StartCoroutine(cor);
        yield return name = (string)cor.Current;
        */

        foreach(var name_ in name_list)
        {
            Debug.Log("NameList :: "+ name_);
        }

        if (name == "デフォルト")
        {
            image_dropdown.value = defalt_sprite_number;
        }
        else
        {
            //var name = BayatGames.SaveGameFree.SaveGame.Load<string>(pin_sprit + createnum_select + pin_number.ToString());
            if (name_list.Contains(name))
            {
                var num = name_list.IndexOf(name);
                image_dropdown.value = num;
            }
            else
            {
                image_dropdown.value = defalt_sprite_number;
            }
        }

        //ボタンのテクスチャを設定する
        ChangeImage_DropDown_Local(image_dropdown, false);
        //parentimage_obj.GetComponent<Image>().sprite = GSL.texture_list[image_dropdown.value];
        //name_tmp.text = image_dropdown.captionText.text;

        //ドロップダウンのコンポーネントにメソッドを定義
        image_dropdown.onValueChanged.AddListener(delegate
        {
            ChangeImage_DropDown_Local(image_dropdown, true);
        });


    }

    //ドロップダウンの処理
    public void ChangeImage_DropDown_Local(TMPro.TMP_Dropdown drp, bool save)
    {
        if (backgroundimageenable_flag)
        {
            if (drp.captionText.text.Contains(":"))
            {
                var text = drp.captionText.text.Split(':')[1];
                if (PVCM.webcamdevice_list.Contains(text))
                {
                    //ウェブカメラ
                    whichimageused_flag = false;
                    //ウェブカメラの音声を再生する
                    if (drp.captionText.text.Contains("あり"))
                        AudioRecoder.WCAP.WebCamera_Audio_SerchAndPlay(text);
                    else
                        AudioRecoder.WCAP.WebCamera_Audio_Stop();
                    //ボタンのテクスチャを設定する
                    background_image.enabled = false;
                    //ビデオチャット
                    rawimage.enabled = true;

                    PVCM.LocalWebCamera(select_webcam_device_number, false, int.Parse(pin_number));
                    select_webcam_device_number = 404;
                    //rawimage.texture = PVCM.LocalWebCamera();
                    select_webcam_device_number = PVCM.webcamdevice_list.IndexOf(text);
                    var tex = PVCM.LocalWebCamera(select_webcam_device_number, true, int.Parse(pin_number));
                    var w = tex.width;
                    var h = tex.height;

                    var rawimage_rt = rawimage.gameObject.GetComponent<RectTransform>();
                    var rawimage_vec = new Vector3(1.0f, 1.0f, 1.0f);
                    //取得した画像の解像度に合うようにテクスチャサイズを変更
                    var parent_obj_size = rawimage_rt.sizeDelta;
                    double x = tex.width / parent_obj_size.x;
                    double y = tex.height / parent_obj_size.y;
                    rawimage_rt.localScale = new Vector3(rawimage_vec.x * (float)x, rawimage_vec.y * (float)y, 1f);
                    rawimage_vec = rawimage_rt.localScale;
                    //画面に合わせて拡大及び縮小
                    float arc_x = parent_obj_size.x / tex.width;
                    float arc_y = parent_obj_size.y / tex.height;
                    float arc_s;
                    if (arc_x < arc_y)
                        arc_s = arc_x;
                    else
                        arc_s = arc_y;
                    rawimage_rt.localScale = new Vector3(rawimage_vec.x * arc_s, rawimage_vec.y * arc_s, 1f);

                    rawimage.texture = tex;
                    rawimage.texture.filterMode = FilterMode.Bilinear;
                    //rawimage.material.mainTexture = tex;

                    var true_value = drp.value;
                    //BayatGames.SaveGameFree.SaveGame.Save(pin_sprit + createnum_select + pin_number.ToString(), name_list[true_value]);
                    if(save)
                        XMLManager.XML_BackGround_Write(int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER,"1")), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE,3), name_list[true_value]);
                }
            }
            else if (color_string.Contains(drp.captionText.text))
            {
                //背景色
                whichimageused_flag = true;
                if (rawimage.texture != null)
                {
                    //Destroy(rawimage.texture);
                }

                //var true_value = drp.value;

                var txt = drp.captionText.text;
                //ビデオチャット
                rawimage.enabled = false;
                PVCM.LocalWebCamera(select_webcam_device_number, false, int.Parse(pin_number));
                select_webcam_device_number = 404;
                //ウェブカメラの音声を停止する
                AudioRecoder.WCAP.WebCamera_Audio_Stop();
                //ボタンのテクスチャを設定する
                background_image.enabled = true;
                background_image.sprite = null;

                background_image.color = color_data[color_string.IndexOf(txt)];

                firstscale_parentimage_obj = new Vector3(1.0f, 1.0f, 1.0f);
                parentimage_obj.transform.localScale = firstscale_parentimage_obj;

                var true_value = drp.value;
                //BayatGames.SaveGameFree.SaveGame.Save(pin_sprit + createnum_select + pin_number.ToString(), name_list[true_value]);
                if (save)
                    XMLManager.XML_BackGround_Write(int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER,"1")), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE,3), name_list[true_value]);
            }
            else
            {
                //背景画像
                whichimageused_flag = true;
                if (rawimage.texture != null)
                {
                    //Destroy(rawimage.texture);
                }

                //ビデオチャットと背景色の分を引いた値
                var true_value = drp.value;// - (color_string.Count + PVCM.webcam_length);

                //ビデオチャット
                rawimage.enabled = false;
                PVCM.LocalWebCamera(select_webcam_device_number, false, int.Parse(pin_number));
                select_webcam_device_number = 404;
                //ウェブカメラの音声を停止する
                AudioRecoder.WCAP.WebCamera_Audio_Stop();
                //ボタンのテクスチャを設定する
                background_image.enabled = true;
                background_image.sprite = GSL.texture_dic[name_list[true_value]];
                background_image.color = Color.white;

                //リサイズ
                Debug.Log("GSL.texture_list[true_value]" + GSL.texture_dic[name_list[true_value]].texture.width + ":" + GSL.texture_dic[name_list[true_value]].texture.height);
                firstscale_parentimage_obj = new Vector3(1.0f, 1.0f, 1.0f);
                //取得した画像の解像度に合うようにテクスチャサイズを変更
                var parent_obj_size = parentimage_obj.GetComponent<RectTransform>().sizeDelta;
                float x = GSL.texture_dic[name_list[true_value]].texture.width / parent_obj_size.x;
                float y = GSL.texture_dic[name_list[true_value]].texture.height / parent_obj_size.y;
                parentimage_obj.transform.localScale = new Vector3(firstscale_parentimage_obj.x * x, firstscale_parentimage_obj.y * y, 1f);
                firstscale_parentimage_obj = parentimage_obj.transform.localScale;
                //画面に合わせて拡大及び縮小
                float arc_x = parent_obj_size.x / GSL.texture_dic[name_list[true_value]].texture.width;
                float arc_y = parent_obj_size.y / GSL.texture_dic[name_list[true_value]].texture.height;
                float arc_s;
                if (arc_x < arc_y)
                    arc_s = arc_x;
                else
                    arc_s = arc_y;
                parentimage_obj.transform.localScale = new Vector3(firstscale_parentimage_obj.x * arc_s, firstscale_parentimage_obj.y * arc_s, 1f);

                //BayatGames.SaveGameFree.SaveGame.Save(pin_sprit + createnum_select + pin_number.ToString(), name_list[true_value]);
                if (save)
                    XMLManager.XML_BackGround_Write(int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER,"1")), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE,3), name_list[true_value]);
            }
        }
    }

    #endregion

    public IEnumerator BackGroundXML_Exchange()
    {
        string name;
        if (PhotonNetwork.connected)
        {
            name = XMLManager.XML_BackGround_Read(online_key_num + int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER_ONLINE, "1")), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE_ONLINE, 3));
        }
        else
        {
            name = XMLManager.XML_BackGround_Read(int.Parse(BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER, "1")), BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE, 3));
        }
        Debug.Log("Named: " + name);
        Debug.Log("Defalt_Sprite_Number: " + defalt_sprite_number);

        yield return null;

        if (name == "デフォルト")
        {
            image_dropdown.value = defalt_sprite_number;
            Debug.Log("_0");
        }
        else
        {
            //var name = BayatGames.SaveGameFree.SaveGame.Load<string>(pin_sprit + createnum_select + pin_number.ToString());
            if (name_list.Contains(name))
            {
                var num = name_list.IndexOf(name);
                image_dropdown.value = num;
                Debug.Log("_1");
            }
            else
            {
                image_dropdown.value = defalt_sprite_number;
                Debug.Log("_2");
            }
        }

    }

    public void TextureEnableChange_Method(bool which)
    {
        backgroundimageenable_flag = which;
        if (backgroundimageenable_flag)
        {
            backgroundenable_images[0].sprite = image_sprites[0];
            backgroundenable_images[1].sprite = image_sprites[1];


            if (whichimageused_flag)
            {
                rawimage.enabled = false;
                background_image.enabled = true;
            }
            else
            {
                rawimage.enabled = true;
                background_image.enabled = false;
            }
        }
        else
        {
            backgroundenable_images[0].sprite = image_sprites[1];
            backgroundenable_images[1].sprite = image_sprites[0];

            rawimage.enabled = false;
            background_image.enabled = false;
        }
    }
}
