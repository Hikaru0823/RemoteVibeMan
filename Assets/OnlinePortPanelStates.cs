using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System.Linq;
using System.Threading;
using Gif.Components;

public class OnlinePortPanelStates : MonoBehaviour
{
    const string PANEL_CREATE_ONLINE = "titlemanager_createnumber_online";
    const string PRESET_NUMBER = "preset_number_online";
    const int online_key_num = 10;

    private Color ONCOLOR = new Color(1, 1, 1);
    private Color OFFCOLOR = new Color(0.3f, 0.3f, 0.3f);
    private Color ON_COLOR = new Color(1f, 1f, 1f);
    private Color OFF_COLOR = new Color(0.4f, 0.4f, 0.4f);
    private Color ModeON_COLOR = new Color(1f, 0.7f, 0.25f);

    private const int pin_startindex = 2;
    private const int pin_count = 8 + pin_startindex;
    public int pins { get; set; }
    //イメージふぁるが読めたかどうかのフラグ
    public bool directory_download_complete_flag { get; private set; }

    //注視時間
    [SerializeField]
    private GameObject userassistant_panel;
    public float dwell_time { get; private set; }
    [SerializeField]
    private TMPro.TextMeshProUGUI dwelltime_tmp;
    [SerializeField]
    private UnityEngine.UI.Image[] selectmode_image;
    private const string dwell_ = "dwell_time";
    private const string selectmode_ = "select_mode_enter";
    public static int selectmode_flag;
    [SerializeField]
    public Image userassistant_image;

    //ボイスチャットのパネル
    [SerializeField]
    private GameObject voicechatpanel_obj;

    //元となるパネル
    [SerializeField]
    private GameObject panel_prefab;
    //生成するパネルを収容
    public List<GameObject> panel_objs { get; private set; }
    //パネルの親
    [SerializeField]
    public GameObject panel_parent;

    //使用するテクスチャの保存先
    public Dictionary<string, string> texturename_dic { get; set; }
    public Dictionary<string, Sprite> texture_dic { get; private set; }
    //public List<Sprite> texture_list { get; private set; }
    public List<TMP_Dropdown.OptionData> op_data { get; private set; }
    //テクスチャの数
    private int image_length;

    //ドロップダウンの選択(バイブマンの動き方)
    public List<string> vibework_list { get; private set; }
    //ドロップダウンの選択(大きさ)
    public List<string> panelscale_list { get; private set; }
    //ドロップダウンの選択(大きさ)
    public List<string> panelrotate_list { get; private set; }
    //ドロップダウンの選択(透明度)
    public List<string> panelopacity_list { get; private set; }

    //設定を収納しておくやつ
    public List<GameObject> panelsettings_list;
    private List<GameObject> movesettings_list;
    public bool panelsetting_flag { get; private set; }
    public List<GameObject> dragsettings_list { get; set; }
    [SerializeField]
    private Image panelsettingbutton_image;
    //使用するオーディオファイルの保存先
    public Dictionary<string, AudioClip> textureaudio_dic { get; set; }
    [SerializeField]
    private Sprite speaker_sprite;
    [SerializeField]
    private AudioSource audiorecorder_audiosource;

    //デフォルトに戻すやつ
    [SerializeField]
    private GameObject default_panel;
    private GameObject defaultset_obj;

    //生成枚数
    private int x_ = 4;
    private int y_ = 2;
    //private int[] cre_x = new int[6] { 1, 2, 3, 2, 3, 4 };
    //private int[] cre_y = new int[6] { 1, 1, 1, 2, 2, 2 };
    private int[] cre_x = new int[2] { 2, 4 };
    private int[] cre_y = new int[2] { 2, 2 };
    private int[] cre_exchange = new int[2] { 3, 5 };
    //ボタン間の空白
    private float space = 20f;

    [SerializeField]
    private Sprite defalt_sprite_button;
    [SerializeField]
    private Sprite defalt_sprite_butter;
    [SerializeField]
    private Sprite videochatdefalt_spriite;
    [SerializeField]
    private AudioSource selectSE;

    [SerializeField]
    private GameObject backgroundimagesetting_obj;
    [SerializeField]
    private GameObject mixcardcreatepanel_obj;
    [SerializeField]
    private GameObject presetpanel_obj;

    [SerializeField]
    private TextMeshProUGUI preset_text_tmp;
    //ショートカットしない
    private static bool shortcutkey_flag;

    //カードの番号とカードを対応させる
    public Dictionary<string, GameObject> CardNumber_CardObject_Dic { get; private set; }

    private void Awake()
    {
        directory_download_complete_flag = false;
        selectSE.volume = 0f;
        //pinのやつ
        pins = 0;
        dwell_time = BayatGames.SaveGameFree.SaveGame.Load<float>(dwell_, 2.0f);
        DwellTimeChange(0);

        StartCoroutine(StartManager());
    }


    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(selectSE_On());
    }

    IEnumerator selectSE_On()
    {
        yield return new WaitForSeconds(0.5f);
        selectSE.volume = 0.5f;
    }

    private IEnumerator StartManager()
    {
        TitleManager.createnumber_online = BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE_ONLINE, 0);
        x_ = cre_x[TitleManager.createnumber_online];
        y_ = cre_y[TitleManager.createnumber_online];
        //x_ = cre_x[TitleManager.createnumber];
        //y_ = cre_y[TitleManager.createnumber];
        string start_preset = BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER, "1");

        yield return StartCoroutine(GetSettingPreset(start_preset, true));
        yield return StartCoroutine(SerchDirectory());
        yield return StartCoroutine(SerchDirectory_AudioClip());
        yield return StartCoroutine(PreSetSample_First(int.Parse(start_preset) - 1));
        CreatePanelDropDown_First();
        yield return StartCoroutine(CreatePanel(x_, y_));
        SelectModeButton(BayatGames.SaveGameFree.SaveGame.Load<int>(selectmode_, 2));
        directory_download_complete_flag = true;
    }

    /// <summary>
    #region    /// ディレクトリを検索
    /// </summary>
    /// <returns></returns>
    private IEnumerator SerchDirectory()
    {
        texturename_dic = new Dictionary<string, string>();
        texture_dic = new Dictionary<string, Sprite>();
        textureaudio_dic = new Dictionary<string, AudioClip>();
        //デフォルトのやつ
        //ABVersion　01_boy no ボタン
        var defaultname = "ボタン";
        texture_dic.Add(defaultname, defalt_sprite_button);
        // var defaultname = "01_boy";
        // texture_dic.Add(defaultname, defalt_sprite_butter);
        texturename_dic.Add(defaultname, "");

        string a;
        foreach (var profile in OptionManager.ImageFile_Profile_List)
        {
            if (profile.use_flag)
            {
                string directory_path = profile.path;
                System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(directory_path);
                var serch_extention = new string[5] { "png", "jpg", "jpeg", "gif", "bmp" };
                var files = di.EnumerateFiles("*", SearchOption.TopDirectoryOnly);
                foreach (var fi in files)
                {
                    a = fi.Name;
                    //拡張子の削除
                    string[] p = fi.Name.Split('.');
                    a = p[0];
                    //スペースの削除もいるかも？
                    //metaの削除
                    if (p.Length == 2)
                    {
                        if (serch_extention.Contains(p[1]) && !texturename_dic.ContainsKey(p[0]))
                        {
                            texturename_dic.Add(p[0], p[1]);
                            AddTexture(directory_path + "/" + fi.Name, p[0]);
                            //StartCoroutine(cor);
                        }
                    }
                }
            }
        }
        yield return null;
    }

    private IEnumerator SerchDirectory_AudioClip()
    {

        string directory_path = "./YOUR_RESOURCES/SOUND_BOX/";
        string a;
        if (Directory.Exists(directory_path))
        {
            System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(directory_path);
            var serch_extention = new string[1] { "wav" };
            var files = di.EnumerateFiles("*", SearchOption.AllDirectories);
            Debug.Log("DirectoryCount : " + files.Count());
            Debug.Log("Heresss");
            IEnumerator cor;
            foreach (var fi in files)
            {
                a = fi.Name;
                //拡張子の削除
                string[] p = fi.Name.Split('.');
                a = p[0];
                if (serch_extention.Contains(p[1]))
                {
                    if (textureaudio_dic.ContainsKey(a))
                    {
                        if (textureaudio_dic[a] == null)
                        {
                            cor = LoadAudioClip(true, directory_path, fi, p);
                            yield return StartCoroutine(cor);
                        }
                    }
                    else
                    {
                        cor = LoadAudioClip(false, directory_path, fi, p);
                        yield return StartCoroutine(cor);
                    }
                }
            }
        }
        else
        {
            Debug.Log("NotFiles : " + directory_path);
        }
    }

    private IEnumerator LoadAudioClip(bool tex_exist, string directory_path, FileInfo fi, string[] p)
    {
        if (tex_exist)
        {
            //テクスチャの名前に対応するwavファイルが存在する場合
            using (WWW www = new WWW(Path.Combine(Directory.GetCurrentDirectory() + directory_path + fi.Name)))  //※あくまでローカルファイルとする
            {
                while (!www.isDone)
                    yield return null;

                var audio = www.GetAudioClip(false, true);
                if (audio.loadState != AudioDataLoadState.Loaded)
                {
                    //ここにロード失敗処理
                    Debug.Log("Failed to load AudioClip.");
                    yield break;
                }
                textureaudio_dic[p[0]] = audio;
            }
        }
        else
        {
            //テクスチャの名前に対応するwavファイルが存在しない場合
            using (WWW www = new WWW(Path.Combine(Directory.GetCurrentDirectory() + directory_path + fi.Name)))  //※あくまでローカルファイルとする
            {
                while (!www.isDone)
                    yield return null;

                var audio = www.GetAudioClip(false, true);
                if (audio.loadState != AudioDataLoadState.Loaded)
                {
                    //ここにロード失敗処理
                    Debug.Log("Failed to load AudioClip.");
                    yield break;
                }
                //重複して追加される場合がある
                if (!texturename_dic.ContainsKey(p[0]))
                {
                    texturename_dic.Add(p[0], p[1]);
                    textureaudio_dic.Add(p[0], audio);
                    texture_dic.Add(p[0], speaker_sprite);
                }
            }
        }
    }
    #endregion

    /// <summary>
    #region /// リストに画像を保存する
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    private void AddTexture(string path, string name)
    {
        // WWW www = new WWW(path);
        // yield return www;
        // var tex = www.textureNonReadable;
        //var resizedTexture = new Texture2D(newWidth, newHeight);
        //TextureScale.Bilinear(texture2D, width, height);
        var tex = LoadTextureFromFile(path);
        if (tex != null)
        {
            texture_dic.Add(name, Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero));
            textureaudio_dic.Add(name, null);
        }
        else
        {
            texturename_dic.Remove(name);
        }
    }
    
    public static Texture2D LoadTextureFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogError("ファイルが存在しません: " + filePath);
            return null;
        }
        
        try
        {
            byte[] fileData = File.ReadAllBytes(filePath);
            Texture2D texture = new Texture2D(2, 2);
            
            // 拡張子をチェック
            string extension = Path.GetExtension(filePath).ToLower();
            string filename_without_extension = Path.GetFileNameWithoutExtension(filePath);

            if (extension == ".bmp")
            {
                var bytes = File.ReadAllBytes(filePath);
                var loader = new B83.Image.BMP.BMPLoader();
                //loader.ForceAlphaReadWhenPossible = true; // can be uncomment to read alpha
                var bmpImage = loader.LoadBMP(bytes);
                Texture2D tex = bmpImage.ToTexture2D();
                //tex.Compress(true);
                //tex.Apply(false, false);
                tex.Apply(false, true);
                return tex;
            }

            // GIFファイルの場合、最初のフレームのみが読み込まれる
            if (extension == ".gif")
            {
                Debug.Log("GIFファイルを静止画として読み込みました: " + filePath);
                GifDecoder gifDecoder = new GifDecoder();
                gifDecoder.Read(filePath);
                var frame = gifDecoder.GetFrame(0);
                var d_path = ".\\YOUR_RESOURCES\\" + filename_without_extension + "_conv" + ".png";
                frame.Save(d_path, System.Drawing.Imaging.ImageFormat.Png);
                frame.Dispose();
                gifDecoder.GetImage().Dispose();
                while (true)
                {
                    if (File.Exists(d_path))
                    {
                        //exif判定なしで読み込み
                        var fs = new System.IO.FileStream(d_path, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                        var bin = new System.IO.BinaryReader(fs);
                        var bytes = bin.ReadBytes((int)bin.BaseStream.Length);
                        bin.Close();
                        fs.Close();
                        var tex = new Texture2D(4, 4);
                        //tex.Compress(true);
                        //tex.Apply(false, false);
                        tex.Apply(false, true);
                        tex.LoadImage(bytes);
                        var sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
                        texture = tex;
                        File.Delete(d_path);
                        break;
                    }
                }
                return texture;
            }
            
            if (texture.LoadImage(fileData))
            {
                return texture;
            }
            else
            {
                Debug.LogError("画像の読み込みに失敗しました: " + filePath + " (拡張子: " + extension + ")");
                DestroyImmediate(texture);
                return null;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("ファイル読み込みエラー: " + e.Message + " ファイル: " + filePath);
            return null;
        }
    }
    #endregion

    /// <summary>
    /// ビデオチャットを追加する
    /// </summary>
    /// <param name="video_name"></param>
    public void VideoChatDataAddToAllPanel(string video_name)
    {
        foreach (var obj in panel_objs)
        {
            obj.GetComponent<OnlinePortPanel_Manager>().AddImage_DropdownIsVideoChat(video_name, videochatdefalt_spriite);
        }
    }

    /// <summary>
    #region /// パネルを作るとこ
    /// </summary>
    /// <param name="x_obj">行の生成数</param>
    /// <param name="y_obj">列の生成数</param>
    IEnumerator CreatePanel(int x_obj, int y_obj)
    {
        //var size_parent = panel_parent.GetComponent<RectTransform>().sizeDelta;
        var chi_size = panel_prefab.GetComponent<RectTransform>().sizeDelta;
        //補正
        //var sup = panel_prefab.GetComponentsInChildren<RectTransform>()[2].sizeDelta.y;
        //chi_size.y += sup;
        //Debug.Log("sup"+sup);
        //キャンバスの大きさから余白を設定し、生成するパネルのはそれ以内の範囲とする
        var can_s = panel_parent.GetComponentInParent<RectTransform>().sizeDelta;
        Debug.Log(can_s);
        //余白
        var can_size = can_s * 0.85f;
        //can_size = new Vector2(can_size.x + (space * x_obj), can_size.y + (space * y_obj));
        //今のパネルを単純に拡大したとき
        var s_x = (x_obj * chi_size.x) + (2 * x_obj * space);
        var s_y = (y_obj * chi_size.y) + (2 * y_obj * space);
        var s_size = new Vector2(s_x, s_y);
        var s = 1f;
        //倍率の計算
        s = ReScale(x_obj, y_obj, can_size, s_size);
        //s = ReScale(x_obj, y_obj, s_size, can_size);

        can_size = s_size * s;
        //sup = sup * s;

        image_length = panel_prefab.GetComponentsInChildren<Image>().Length;
        //生成するパネルの親となるパネルサイズ
        panel_parent.GetComponent<RectTransform>().sizeDelta = can_s;
        var size_parent = can_size;
        //panel_parent.transform.localPosition = new Vector3(panel_parent.transform.localPosition.x, panel_parent.transform.localPosition.y - 30f, panel_parent.transform.localPosition.z);

        var texname_list = texturename_dic.Keys.ToList();
        //ドロップダウンの要素を作成
        op_data = new List<TMP_Dropdown.OptionData>();
        for (int i = 0; i < texname_list.Count; i++)
            op_data.Add(new TMP_Dropdown.OptionData(texname_list[i], texture_dic[texname_list[i]]));
        var shotTime = XMLManager.XML_ShotTime_Read(99);
        //バイブマンの動かし方
        vibework_list = new List<string>();
        vibework_list.Add("ワンショット");
        vibework_list.Add("ラッチ");
        vibework_list.Add("ラッチ(点滅)");
        vibework_list.Add("" + "ロールオーバー");
        vibework_list.Add("" + " " + shotTime + "sec(カスタム)");
        vibework_list.Add("" + " 1sec");
        vibework_list.Add("" + " 5sec");
        vibework_list.Add("" + " 10sec");
        vibework_list.Add("" + " 30sec");
        vibework_list.Add("" + " 1min");
        //ドロップダウンの選択(大きさ)
        panelscale_list = new List<string>();
        panelscale_list.Add("最小");
        panelscale_list.Add("小");
        panelscale_list.Add("中");
        panelscale_list.Add("大");
        panelscale_list.Add("最大");
        //ドロップダウンの選択(大きさ)
        panelrotate_list = new List<string>();
        panelrotate_list.Add("0度");
        panelrotate_list.Add("90度");
        panelrotate_list.Add("180度");
        panelrotate_list.Add("270度");
        panelrotate_list.Add("左右反転");
        panelrotate_list.Add("上下反転");
        //ドロップダウンの選択(透明度)
        panelopacity_list = new List<string>();
        panelopacity_list.Add("不透明");
        panelopacity_list.Add("半透明");
        panelopacity_list.Add("透明");
        //設定を収納しておく
        panelsettings_list = new List<GameObject>();
        movesettings_list = new List<GameObject>();
        dragsettings_list = new List<GameObject>();

        //混合カードの倍率用
        mix_pow = s;

        //ラインを引く用20210122
        //パネルがあったら廃棄
        if (CardNumber_CardObject_Dic != null)
        {
            foreach (var obj in CardNumber_CardObject_Dic.Values)
            {
                Destroy(obj);
            }
        }
        //初期化及び、生成
        CardNumber_CardObject_Dic = new Dictionary<string, GameObject>();

        //パネルがあったら廃棄
        if (panel_objs != null)
        {
            foreach (var obj in panel_objs)
            {
                Destroy(obj);
            }
        }
        //ABVersion
        //初期化及び、生成
        panel_objs = new List<GameObject>();
        for (int i = 0; i < y_obj; i++)
        //for (int i = 0; i < 1; i++)
        {
            for (int j = 0; j < x_obj; j++)
            //for (int j = 0; j < 1; j++)
            {
                var obj = Instantiate(panel_prefab);
                obj.transform.SetParent(panel_parent.transform, false);
                //var pos_x = panel_parent.transform.localPosition.x - (space * x_obj) - (size_parent.x / 2) + ((((size_parent.x / x_obj) / 2) + space) * ((2 * j) + 1));
                //var pos_y = (panel_parent.transform.localPosition.y + (space * y_obj)) + (size_parent.y / 2) - ((((size_parent.y / y_obj) / 2) + (space)) * ((2 * i) + 1));
                //var pos_y = (panel_parent.transform.localPosition.y + (space * y_obj)) + (size_parent.y / 2) - ((((size_parent.y / y_obj) / 2) + (space/4)) * ((2 * i) + 1));
                var pos_x = panel_parent.transform.localPosition.x - (space * x_obj) - (size_parent.x / 2) + ((((size_parent.x / x_obj) / 2) + space) * ((2 * j) + 1));
                var pos_y = (panel_parent.transform.localPosition.y + (space * y_obj)) + (size_parent.y / 2) - ((((size_parent.y / y_obj) / 2) + (space)) * ((2 * i) + 1));

                Debug.Log(panel_parent.transform.localPosition.y + (size_parent.y / 2));
                Debug.Log(((((size_parent.y / y_obj) / 2) + (space / 2) /* +(sup / 2)*/) * ((2 * i) + 1)));
                //var pos_y = (panel_parent.transform.localPosition.y) + (size_parent.y / 2) - ((((size_parent.y / y_obj) / 2) + space) * ((2 * i) + 1));
                obj.transform.localPosition = new Vector3(pos_x, pos_y, 1);
                obj.GetComponent<RectTransform>().localScale = obj.GetComponent<RectTransform>().localScale * s;

                //ボタンのコンポーネントにメソッドを定義
                obj.GetComponent<Button>().onClick.AddListener(() =>
                {
                    ClickPinButton(obj);
                });

                /*
                //ドロップダウン
                var drp = obj.GetComponentInChildren<TMP_Dropdown>();
                drp.ClearOptions();                
                drp.AddOptions(op_data);
                drp.value = Random.Range(0,texname_list.Count);
                //ボタンのテクスチャを設定する
                obj.GetComponentsInChildren<Image>()[1].sprite = texture_list[drp.value];
                //ドロップダウンのコンポーネントにメソッドを定義
                drp.onValueChanged.AddListener(delegate
                {
                    ChangeImage_DropDown(drp,obj);
                });
                */

                var objs = obj.GetComponentsInChildren<Image>();
                foreach (var o in objs)
                {
                    switch (o.tag)
                    {
                        case "hidepanel":
                            o.GetComponent<Image>().enabled = false;
                            break;
                        case "imagewaku":
                            o.GetComponent<Image>().enabled = false;
                            break;
                    }
                }
                /*
                obj.GetComponentsInChildren<Image>()[2+1].enabled = false;
                obj.GetComponentsInChildren<Image>()[3+1].enabled = false;
                */
                //設定用のオブジェクトグループの保存
                var set_obj = obj.GetComponent<OnlinePortPanel_Manager>().setting_buttons;
                panelsettings_list.Add(set_obj);
                set_obj.SetActive(false);
                var mov_obj = obj.GetComponent<OnlinePortPanel_Manager>().movesetting_buttons;
                movesettings_list.Add(mov_obj);
                mov_obj.SetActive(false);
                var drg_obj = obj.GetComponent<OnlinePortPanel_Manager>().dragmove_buttons;
                dragsettings_list.Add(drg_obj);
                drg_obj.SetActive(false);

                panel_objs.Add(obj);
            }
        }

        yield return null;

        //ミックスカードを調べる
        MixCard_ReadXML();
    }

    /// <summary>
    /// 倍率の計算
    /// </summary>
    /// <param name="x_obj">数</param>
    /// <param name="y_obj">数</param>
    /// <param name="par_size">親のサイズ</param>
    /// <returns></returns>
    private float ReScale(int x_obj, int y_obj, Vector2 par_size, Vector2 chi_size)
    {

        //var n_x = par_size.x / x_obj;
        //var n_y = par_size.y / y_obj;

        var s_x = (par_size.x / (chi_size.x));
        var s_y = (par_size.y / (chi_size.y));

        //var s_x = (par_size.x / (chi_size.x * x_obj));
        //var s_y = (par_size.y / (chi_size.y * y_obj));

        if (s_x < s_y)
            return s_x;
        else
            return s_y;


    }

    #endregion

    //ボタンを押したときの処理の定義
    public void ClickPinButton(GameObject obj)
    {
        // if (!GetComponent<VibeManStates>().master_is_me)
        //     return;
        //色変更
        foreach (var o in panel_objs)
        {
            if (o == obj)
            {
                /*
                o.GetComponentsInChildren<Image>()[2+1].enabled = false;
                o.GetComponentsInChildren<Image>()[3+1].enabled = true;
                */
                var objs = o.GetComponentsInChildren<Image>();
                foreach (var _o in objs)
                {
                    switch (_o.tag)
                    {
                        case "hidepanel":
                            _o.GetComponent<Image>().enabled = false;
                            break;
                        case "imagewaku":
                            _o.GetComponent<Image>().enabled = true;
                            break;
                    }
                }

                //GetComponent<Image>().color = ONCOLOR;
                if (panelsetting_flag)
                {
                    //設定のグループ
                    panelsettings_list[panel_objs.IndexOf(o)].SetActive(true);
                    //movesettings_list[panel_objs.IndexOf(o)].SetActive(true);
                    dragsettings_list[panel_objs.IndexOf(o)].SetActive(true);
                    //o.GetComponentsInChildren<Image>()[2].enabled = true;
                }

                //最後尾へ
                o.transform.SetAsLastSibling();
                //デフォルトに戻すオブジェクトの格納
                defaultset_obj = o;
            }
            else
            {
                /*
                o.GetComponentsInChildren<Image>()[2+1].enabled = false;
                o.GetComponentsInChildren<Image>()[3+1].enabled = false;
                */
                var objs = o.GetComponentsInChildren<Image>();
                foreach (var _o in objs)
                {
                    switch (_o.tag)
                    {
                        case "hidepanel":
                            _o.GetComponent<Image>().enabled = false;
                            break;
                        case "imagewaku":
                            _o.GetComponent<Image>().enabled = false;
                            break;
                    }
                }
                //GetComponent<Image>().color = OFFCOLOR;
                if (panelsetting_flag)
                {
                    //設定のグループ
                    panelsettings_list[panel_objs.IndexOf(o)].SetActive(false);
                    //movesettings_list[panel_objs.IndexOf(o)].SetActive(false);
                    //o.GetComponentsInChildren<Image>()[2+1].enabled = true;
                    dragsettings_list[panel_objs.IndexOf(o)].SetActive(false);
                    foreach (var _o in objs)
                    {
                        switch (_o.tag)
                        {
                            case "hidepanel":
                                _o.GetComponent<Image>().enabled = true;
                                break;
                        }
                    }
                }
            }
        }
        if (default_panel != null)
            default_panel.GetComponentsInChildren<Button>()[1].interactable = true;

    }

    public IEnumerator SceneMove_Judge(string cause)
    {
        //PSI.CreatePanelNumber = TitleManager.createnumber.ToString();
        BayatGames.SaveGameFree.SaveGame.Save(PANEL_CREATE_ONLINE, TitleManager.createnumber_online);
        BayatGames.SaveGameFree.SaveGame.Save(PRESET_NUMBER, (preset_dropdown.value + 1).ToString());
        var cor = XMLManager.NextXMLWrite((preset_dropdown.value + 1).ToString(), PSI, cre_exchange[TitleManager.createnumber_online].ToString(),false);//XMLManager.WriteXML_PanelSetting(TitleManager.createnumber.ToString(), PSI, true);
        yield return StartCoroutine(cor);
        yield return cor.Current;

        yield return null;
        switch (cause)
        {
            case "escape":
                if (PhotonNetwork.connected)
                {
                    FindObjectOfType<PhotonConnectionManager>().isSelfDisconnect =true;
                    PhotonNetwork.LeaveRoom();
                    PhotonNetwork.Disconnect();
                }    
                FindObjectOfType<LoadingScene>().LoadTitleScene();
                break;
            case "exit":
                Application.Quit();
                break;
        }
    }

    public void SettingButton()
    {
        FindObjectOfType<OnlineMouseMoveInputManager>().ResetMouseMoveParam();
        if (panelsetting_flag)
        {
            panelsetting_flag = false;
            panelsettingbutton_image.color = OFFCOLOR;

            foreach (var obj in panelsettings_list)
            {
                //設定のグループ
                if (obj.activeSelf)
                    obj.SetActive(false);
            }
            /*
            foreach (var obj in movesettings_list)
            {
                //設定のグループ
                if (obj.activeSelf)
                    obj.SetActive(false);
            }
            */

            foreach (var o in panel_objs)
            {
                //o.GetComponentsInChildren<Image>()[2+1].enabled = false;
                var objs = o.GetComponentsInChildren<Image>();
                foreach (var _o in objs)
                {
                    switch (_o.tag)
                    {
                        case "hidepanel":
                            _o.GetComponent<Image>().enabled = false;
                            break;
                    }
                }
            }
            /*
            foreach (var o in panel_objs)
            {
                o.GetComponentsInChildren<Image>()[2+1].enabled = false;
            }
            */
            foreach (var obj in dragsettings_list)
            {
                //設定のグループ
                if (obj.activeSelf)
                    obj.SetActive(false);
            }

            //userassistant_panel.SetActive(false);
            userassistant_panel.SetActive(true);
            voicechatpanel_obj.SetActive(false);
            if (default_panel != null)
                default_panel.SetActive(false);
            cooltime_obj.SetActive(false);
            backgroundimagesetting_obj.SetActive(false);
            mixcardcreatepanel_obj.SetActive(false);
            presetpanel_obj.SetActive(false);
        }
        else
        {
            panelsetting_flag = true;
            panelsettingbutton_image.color = ONCOLOR;

            foreach (var obj in panel_objs)
                obj.GetComponent<Button>().interactable = true;

            foreach (var o in panel_objs)
            {
                var objs = o.GetComponentsInChildren<Image>();
                foreach (var _o in objs)
                {
                    switch (_o.tag)
                    {
                        case "imagewaku":
                            if (_o.enabled)
                            {
                                //設定のグループ
                                panelsettings_list[panel_objs.IndexOf(o)].SetActive(true);
                                //movesettings_list[panel_objs.IndexOf(o)].SetActive(true);
                                //dragsettings_list[panel_objs.IndexOf(o)].SetActive(true);
                                dragsettings_list[panel_objs.IndexOf(o)].SetActive(true);
                            }
                            else
                            {
                                foreach (var __o in objs)
                                {
                                    if (__o.tag == "hidepanel")
                                        __o.GetComponent<Image>().enabled = true;
                                }
                            }
                            break;
                    }
                }
                /*
                if (o.GetComponentsInChildren<Image>()[3+1].enabled)
                {
                    //設定のグループ
                    panelsettings_list[panel_objs.IndexOf(o)].SetActive(true);
                    //movesettings_list[panel_objs.IndexOf(o)].SetActive(true);

                }
                else
                {
                    o.GetComponentsInChildren<Image>()[2+1].enabled = true;
                    //o.GetComponentsInChildren<Image>()[3].enabled = false;
                }
                //o.GetComponentsInChildren<Image>()[2].enabled = true;
                */
            }
            /*
            foreach (var o in panel_objs)
            {
                o.GetComponent<Image>().raycastTarget = false;
            }
            */
            userassistant_panel.SetActive(true);
            voicechatpanel_obj.SetActive(true);
            if (default_panel != null)
                default_panel.SetActive(true);
            cooltime_obj.SetActive(true);
            backgroundimagesetting_obj.SetActive(true);
            mixcardcreatepanel_obj.SetActive(true);
            presetpanel_obj.SetActive(true);

            StartCoroutine(SettingButton_Intraction());
        }
    }

    /// <summary>
    /// 設定ボタン有効中は、点滅させる
    /// </summary>
    /// <returns></returns>
    IEnumerator SettingButton_Intraction()
    {
        float m_t = 1.5f;
        var anim = new AnimationCurve(new Keyframe(0, 255), new Keyframe(m_t, 150));
        float time = 0;
        do
        {
            //Debug.Log("enters:" + (anim.Evaluate(time % m_t) / 255));
            time += Time.deltaTime;
            panelsettingbutton_image.color = new Color(anim.Evaluate(time % m_t) / 255f, anim.Evaluate(time % m_t) / 255f, anim.Evaluate(time % m_t) / 255f);
            if (time >= m_t)
            {
                time = 0f;
            }
            yield return null;

        } while (panelsetting_flag);

        panelsettingbutton_image.color = new Color(1f, 1f, 1f);

    }

    /// <summary>
    /// 音声ファイルがあれば、再生する。
    /// </summary>
    /// <param name="itemtext"></param>
    public void RecordChack(string itemtext)
    {
        Debug.Log("Item" + itemtext);

        if (textureaudio_dic.ContainsKey(itemtext))
        {
            if (textureaudio_dic[itemtext] != null)
            {
                audiorecorder_audiosource.clip = textureaudio_dic[itemtext];
                audiorecorder_audiosource.Play();
            }
        }
    }

    private void MouseOverSettings(bool which)
    {
        foreach (var o in panel_objs)
        {
            try
            {
                o.GetComponent<OnlinePortPanel_Manager>().MouseOver_WorkingText(which);
            }
            catch (System.NullReferenceException e)
            {
                Debug.Log(e);
            }
        }
    }

    public void SelectModeButton(int mode)
    {
        selectSE.PlayOneShot(selectSE.clip);
        Debug.Log("SystemSE_On");

        switch (mode)
        {
            case 0:
                //注視
                selectmode_image[0].color = ModeON_COLOR;
                selectmode_image[1].color = OFF_COLOR;
                selectmode_image[2].enabled = false;
                selectmode_image[3].color = OFF_COLOR;
                selectmode_image[4].color = OFF_COLOR;
                MouseOverSettings(false);
                FindObjectOfType<OnlineMouseMoveInputManager>().IsMouseMoveInput = false;
                break;
            case 1:
                //マウスオーバー
                selectmode_image[3].color = ModeON_COLOR;
                selectmode_image[0].color = OFF_COLOR;
                selectmode_image[2].enabled = true;
                selectmode_image[1].color = OFF_COLOR;
                selectmode_image[4].color = OFF_COLOR;
                MouseOverSettings(true);
                FindObjectOfType<OnlineMouseMoveInputManager>().IsMouseMoveInput = false;
                break;
            case 2:
                //クリック
                selectmode_image[1].color = ModeON_COLOR;
                selectmode_image[0].color = OFF_COLOR;
                selectmode_image[2].enabled = true;
                selectmode_image[3].color = OFF_COLOR;
                selectmode_image[4].color = OFF_COLOR;
                MouseOverSettings(false);
                FindObjectOfType<OnlineMouseMoveInputManager>().IsMouseMoveInput = false;
                break;
            case 3:
                selectmode_image[0].color = OFF_COLOR;
                selectmode_image[1].color = OFF_COLOR;
                selectmode_image[2].enabled = true;
                selectmode_image[3].color = OFF_COLOR;
                selectmode_image[4].color = ModeON_COLOR;
                MouseOverSettings(false);
                FindObjectOfType<OnlineMouseMoveInputManager>().IsMouseMoveInput = true;
                break;
        }
        BayatGames.SaveGameFree.SaveGame.Save(selectmode_, mode);
        OnlinePortPanel_Manager.modeselect_flag = mode;
        selectmode_flag = mode;
    }

    public void DwellTimeChange(int value)
    {
        if (value > 0)
        {
            if (dwell_time < 5.0f)
            {
                dwell_time += (value / 10f);
            }
        }
        else
        {
            if (dwell_time > 0.2f)
            {
                dwell_time += (value / 10f);
            }
        }

        dwelltime_tmp.text = dwell_time.ToString("F1") + "s";
        BayatGames.SaveGameFree.SaveGame.Save(dwell_, dwell_time);
    }

    [SerializeField]
    private Toggle cooltime_toggle;
    [SerializeField]
    private GameObject cooltime_raycast;
    [SerializeField]
    private GameObject cooltime_obj;
    [SerializeField]
    private TMPro.TMP_Dropdown cooltime_dropdown;
    private const string cooltime_string = "cooltime_dropdown";
    private const string cooltime_flag_string = "coolime_flag";
    private const string cooltime_time_string = "cooltime_time";
    private List<string> st = new List<string>(4) { "0s", "1s", "5s", "10s" };
    public float _cooltime { get; set; }
    public void CoolTimeDropDown_First()
    {
        //最初はfalse
        BayatGames.SaveGameFree.SaveGame.Save(cooltime_flag_string, cooltime_toggle.isOn);

        cooltime_dropdown.ClearOptions();
        foreach (var s in st)
        {
            cooltime_dropdown.options.Add(new TMPro.TMP_Dropdown.OptionData(s));
        }

        cooltime_dropdown.value = 0;//BayatGames.SaveGameFree.SaveGame.Load<int>(cooltime_string, 0);
        //CoolTimeDropDown_Change();
    }
    public void CoolTimeDropDown_Change()
    {
        _cooltime = float.Parse(st[cooltime_dropdown.value].Split('s')[0]);
        BayatGames.SaveGameFree.SaveGame.Save(cooltime_string, cooltime_dropdown.value);
        BayatGames.SaveGameFree.SaveGame.Save(cooltime_flag_string, cooltime_toggle.isOn);
        BayatGames.SaveGameFree.SaveGame.Save(cooltime_time_string, _cooltime);

        Debug.Log("Here");
    }
    public void CoolTimeManager()
    {
        if (cooltime_toggle.isOn)
        {
            cooltime_raycast.SetActive(false);
        }
        else
        {
            cooltime_raycast.SetActive(true);
        }

        BayatGames.SaveGameFree.SaveGame.Save(cooltime_flag_string, cooltime_toggle.isOn);

    }

    #region<Preset関連>

    private static char split_char = ',';
    private List<string> preset_name_string = new List<string>(10) { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10" };
    //IniFileManager.PanelSettingInfo PSI { get; set; }
    public XMLManager.PanelSettingInfo PSI { get; set; }
    [SerializeField]
    public TMPro.TMP_Dropdown preset_dropdown;
    /// <summary>
    /// XMLを都度書き換える
    /// </summary>
    /// <returns></returns>
    public IEnumerator EveryTime_SetPriset()
    {
        var cor = XMLManager.NextXMLWrite((preset_dropdown.value + 1).ToString(), PSI, cre_exchange[TitleManager.createnumber_online].ToString(),false);//XMLManager.WriteXML_PanelSetting(sectionnumber, PSI, false);
        yield return StartCoroutine(cor);
        Debug.Log((string)cor.Current);
        //yield return StartCoroutine(PreSetSampleImage_Set());
    }
    /// <summary>
    /// XML読み込み
    /// </summary>
    /// <param name="sectionnumber"></param>
    /// <param name="defalt"></param>
    /// <returns></returns>
    public IEnumerator GetSettingPreset(string sectionnumber, bool defalt)
    {
        //XMLを読み込み
        var cor = XMLManager.NextXMLRead(sectionnumber, cre_exchange[TitleManager.createnumber_online].ToString(),false);//XMLManager.ReadXML_PanelSetting(sectionnumber, defalt);
        yield return StartCoroutine(cor);
        yield return PSI = (XMLManager.PanelSettingInfo)cor.Current;

        Debug.Log("ReadPSI");
    }
    /// <summary>
    /// パネルを作り直す
    /// </summary>
    /// <returns></returns>
    private IEnumerator ResetPanelObject()
    {
        var cre = cre_exchange.ToList();
        yield return TitleManager.createnumber_online = cre.IndexOf(int.Parse(PSI.CreatePanelNumber));
        x_ = cre_x[TitleManager.createnumber_online];
        y_ = cre_y[TitleManager.createnumber_online];

        foreach (var obj in panel_objs)
        {
            Destroy(obj);
        }
        foreach (var obj in CardNumber_CardObject_Dic.Values)
        {
            Destroy(obj);
        }
        mixing_obj_list = new List<GameObject>();
        Panel_LinkLine_Manager.ResetDataList();

        yield return null;

        //pinのやつ
        pins = 0;
        //donttouchpanel_obj.SetActive(true);
        yield return StartCoroutine(CreatePanel(x_, y_));
        //donttouchpanel_obj.SetActive(false);
    }
    /// <summary>
    /// プリセット最初に呼び出すやつ
    /// </summary>
    /// <param name="preset_dropdown_value"></param>
    /// <returns></returns>
    private IEnumerator PreSetSample_First(int preset_dropdown_value)
    {
        preset_dropdown.onValueChanged.AddListener(delegate
        {
            PresetDropdownChange();
            //$$
            //StartCoroutine(FindObjectOfType<Preset_Setting_Manager>().InitNameDataCheck(preset_dropdown));
        });

        //??
        var coroutine = XMLManager.NextXML_PreSetNameRead_First(cre_exchange[TitleManager.createnumber_online].ToString(),false);
        yield return StartCoroutine(coroutine);
        yield return preset_name_string = (List<string>)coroutine.Current;
        foreach (var p in preset_name_string)
        {
            Debug.Log("p:" + p);
        }

        preset_dropdown.ClearOptions();
        preset_dropdown.AddOptions(preset_name_string);
        preset_number_tmp.text = "0" + (cre_x[TitleManager.createnumber_online] * cre_y[TitleManager.createnumber_online]).ToString();
        preset_text_tmp.text = "" + preset_number_tmp.text + "枚モード: " + preset_dropdown.captionText.text;
        preset_dropdown.value = preset_dropdown_value;
        yield return null;

        //設定のXMLを読み込んで反映させる
        yield return StartCoroutine(XMLManager.XML_FieldSetting_First((preset_dropdown.value + 1), TitleManager.createnumber_online));
        //$$
        //FindObjectOfType<ParticleManager>().ParticleNameDropDownFirst();
        //$$
        //StartCoroutine(FindObjectOfType<Preset_Setting_Manager>().InitNameDataCheck(preset_dropdown));

    }

    static string keep_name;

    public IEnumerator PresetSample_Reload()
    {
        preset_dropdown.onValueChanged.RemoveAllListeners();
        preset_dropdown.ClearOptions();

        var coroutine = XMLManager.NextXML_PreSetNameRead_First(TitleManager.createnumber_online.ToString(), false);
        yield return StartCoroutine(coroutine);
        yield return preset_name_string = (List<string>)coroutine.Current;
        foreach (var p in preset_name_string)
        {
            Debug.Log("p:" + p);
        }

        preset_dropdown.AddOptions(preset_name_string);
        preset_dropdown.value = preset_name_string.IndexOf(keep_name);

        preset_number_tmp.text = "0" + (cre_x[TitleManager.createnumber_online] * cre_y[TitleManager.createnumber_online]).ToString();
        preset_text_tmp.text = "" + preset_number_tmp.text + "枚モード: " + preset_dropdown.captionText.text;

        preset_dropdown.onValueChanged.AddListener(delegate
        {
            PresetDropdownChange();
            //$$
            //StartCoroutine(FindObjectOfType<Preset_Setting_Manager>().InitNameDataCheck(preset_dropdown));
        });
        //$$
        //StartCoroutine(FindObjectOfType<Preset_Setting_Manager>().InitNameDataCheck(preset_dropdown));
    }

    //[SerializeField]
    //private GameObject presetsample_parent_obj;
    //[SerializeField]
    //private GameObject presetsample_obj;
    //private Image[] presetsample_obj_image;
    [SerializeField]
    private TMPro.TextMeshProUGUI preset_number_tmp;
    /// <summary>
    /// ドロップダウンから呼び出す
    /// </summary>
    public void PresetDropdownChange()
    {
        keep_name = preset_dropdown.captionText.text;
        StartCoroutine(preset_dropdownchange_cor());
        //$$
        BayatGames.SaveGameFree.SaveGame.Save(PRESET_NUMBER, (preset_dropdown.value + 1).ToString());
        StartCoroutine(FindObjectOfType<BackGroundChange>().BackGroundXML_Exchange());
    }
    private IEnumerator preset_dropdownchange_cor()
    {
        //XMLを読み込み
        var cor = XMLManager.NextXMLRead((preset_dropdown.value + 1).ToString(), cre_exchange[TitleManager.createnumber_online].ToString(), false);//XMLManager.ReadXML_PanelSetting(sectionnumber, defalt);
        yield return StartCoroutine(cor);
        yield return PSI = (XMLManager.PanelSettingInfo)cor.Current;
        Debug.Log("ReadPSI");
        Debug.Log("SetPSI");
        yield return StartCoroutine(ResetPanelObject());
        preset_number_tmp.text = "0" + (cre_x[TitleManager.createnumber_online] * cre_y[TitleManager.createnumber_online]).ToString();
        preset_text_tmp.text = "" + preset_number_tmp.text + "枚モード: " + preset_dropdown.captionText.text;
        preset_inputfild.text = preset_dropdown.captionText.text;
        //default_panel.GetComponentsInChildren<Button>()[1].interactable = false;
    }

    [SerializeField]
    private TMP_InputField preset_inputfild;
    [SerializeField]
    private GameObject preset_inputfild_obj;
    public void PreSetNameChange()
    {
        StartCoroutine(preset_dropdownname_cor());
    }

    private IEnumerator preset_dropdownname_cor()
    {
        string t;
        string num_add = "0" + (x_ * y_).ToString();
        var cor = XMLManager.NextXML_PreSetNameWrite((preset_name_string.IndexOf(preset_dropdown.captionText.text) + 1).ToString(), preset_inputfild.text, TitleManager.createnumber_online.ToString(), false);
        yield return StartCoroutine(cor);
        yield return t = (string)cor.Current;
        int num = preset_name_string.IndexOf(preset_dropdown.captionText.text);
        preset_dropdown.options[num].text = t;
        preset_dropdown.captionText.text = t;
        preset_number_tmp.text = "0" + (cre_x[TitleManager.createnumber_online] * cre_y[TitleManager.createnumber_online]).ToString();
        preset_text_tmp.text = "" + preset_number_tmp.text + "枚モード: " + preset_dropdown.captionText.text;
        preset_name_string[num] = t;
    }

    /// <summary>
    /// Preset_setting_Managerで使用
    /// </summary>
    /// <returns></returns>
    public IEnumerator preset_dropdownname_cor(string preset_num, string new_text)
    {
        string t;
        //string num_add = "0" + (x_ * y_).ToString();
        var cor = XMLManager.NextXML_PreSetNameWrite(preset_num, new_text, TitleManager.createnumber_online.ToString(), false);
        yield return StartCoroutine(cor);
        yield return t = (string)cor.Current;
    }

    public void PreSetReNamePanel()
    {
        preset_inputfild_obj.SetActive(!preset_inputfild_obj.activeSelf);
        if (preset_inputfild_obj.activeSelf)
        {
            shortcutkey_flag = false;
            preset_inputfild.text = preset_dropdown.captionText.text;
        }
        else
        {
            shortcutkey_flag = true;
        }
    }

    [SerializeField]
    private TMP_Dropdown createpanel_dropdown;
    [SerializeField]
    private GameObject preset_changepanel;
    public void CreatePanelDropDown_First()
    {
        createpanel_dropdown.ClearOptions();
        createpanel_dropdown.AddOptions(new List<string>(2) {"04", "08" });
        createpanel_dropdown.value = TitleManager.createnumber_online;

        //ドロップダウンのコンポーネントにメソッドを定義
        createpanel_dropdown.onValueChanged.AddListener(delegate
        {
            CreatePanelDropDown_Change_Quetion();
        });
    }
    public void CreatePanelDropDown_Change_Quetion()
    {
        preset_changepanel.SetActive(true);
    }
    public void CreatePanelDropDown_Change(bool which)
    {
        if (which)
        {
            //プリセット番号をリセットする
            preset_dropdown.value = 0;
            //カード作成しなおす
            TitleManager.createnumber_online = createpanel_dropdown.value;
            //$$
            BayatGames.SaveGameFree.SaveGame.Save(PANEL_CREATE_ONLINE, TitleManager.createnumber_online);
            StartCoroutine(PreSetSample_First(preset_dropdown.value));
            PresetDropdownChange();
            preset_changepanel.SetActive(false);
            //default_panel.GetComponentsInChildren<Button>()[1].interactable = false;
        }
        else
        {
            createpanel_dropdown.value = TitleManager.createnumber_online;
            preset_changepanel.SetActive(false);
        }
    }

    /// <summary>
    /// PresetSetting_Managerから呼び出す
    /// </summary>
    /// <param name="add_value"></param>
    public void CreatePanelDropDown_Change(int value, bool which)
    {
        if (which)
        {
            Debug.Log("Here");
            //プリセット番号をリセットする(これはいらんかも)
            preset_dropdown.value = 0;
            //カード作成しなおす
            TitleManager.createnumber_online = createpanel_dropdown.value;
            //$$
            BayatGames.SaveGameFree.SaveGame.Save(PANEL_CREATE_ONLINE, TitleManager.createnumber_online);
            StartCoroutine(PreSetSample_First(preset_dropdown.value));
            PresetDropdownChange();
        }
        else
        {
            Debug.Log("Debug2");
        }
        //preset_changepanel.SetActive(false);
    }

    #endregion

    #region<MixPanel系>

    [SerializeField]
    GameObject mixing_panel_prefab;
    float mix_pow;
    public List<GameObject> mixing_obj_list { get; set; }
    public void MixingPanelCreating(XMLManager.MixCardSetting mcs)
    {
        if (mixing_obj_list == null)
        {
            mixing_obj_list = new List<GameObject>();
        }
        var obj = Instantiate(mixing_panel_prefab);
        obj.transform.SetParent(panel_parent.transform, false);
        obj.GetComponent<RectTransform>().localScale = obj.GetComponent<RectTransform>().localScale * mix_pow;


        //ボタンのコンポーネントにメソッドを定義
        obj.GetComponent<Button>().onClick.AddListener(() =>
        {
            ClickPinButton(obj);
        });

        var objs = obj.GetComponentsInChildren<Image>();
        foreach (var o in objs)
        {
            switch (o.tag)
            {
                case "hidepanel":
                    o.GetComponent<Image>().enabled = false;
                    break;
                case "imagewaku":
                    o.GetComponent<Image>().enabled = false;
                    break;
            }
        }
        //設定用のオブジェクトグループの保存
        var set_obj = obj.GetComponent<Mix_LocalPortPanel_Manager>().setting_buttons;
        panelsettings_list.Add(set_obj);
        set_obj.SetActive(false);
        var drg_obj = obj.GetComponent<Mix_LocalPortPanel_Manager>().dragmove_buttons;
        dragsettings_list.Add(drg_obj);
        drg_obj.SetActive(false);
        panel_objs.Add(obj);
        mixing_obj_list.Add(obj);

        if (mcs != null)
        {
            obj.GetComponent<Mix_LocalPortPanel_Manager>().mcs = mcs;
        }
        else
        {
            mcs = new XMLManager.MixCardSetting();
            pins++;
            XMLManager.XML_MixCard_AddWrite(online_key_num + preset_dropdown.value + 1, int.Parse(PSI.CreatePanelNumber), pins, mcs);
            obj.GetComponent<Mix_LocalPortPanel_Manager>().mcs = mcs;
        }
        obj.GetComponent<Mix_LocalPortPanel_Manager>().Start_Method();
    }

    /// <summary>
    /// Mixカードが以前起動時に作成されているかを確認する
    /// </summary>
    private void MixCard_ReadXML()
    {

        var mixcard_list = XMLManager.XML_MixCard_Read(online_key_num + preset_dropdown.value + 1, int.Parse(PSI.CreatePanelNumber));
        foreach (var mixcard in mixcard_list)
        {
            MixingPanelCreating(mixcard);
        }

    }

    public void MixingPanelCreating_Button()
    {
        MixingPanelCreating(null);
    }

    #endregion

}
