using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Gif.Components;
using Newtonsoft.Json.Bson;

public class GroupSessionLocal : MonoBehaviour
{
    const string PANEL_CREATE = "titlemanager_createnumber";
    const string PRESET_NUMBER = "preset_number";
    private Color ONCOLOR = new Color(1, 1, 1);
    private Color OFFCOLOR = new Color(0.3f, 0.3f, 0.3f);
    private Color ON_COLOR = new Color(1f, 1f, 1f);
    private Color OFF_COLOR = new Color(0.4f, 0.4f, 0.4f);
    private Color ModeON_COLOR = new Color(1f, 0.7f, 0.25f);
    private const int pin_startindex = 2;
    private const int pin_count = 8 + pin_startindex;
    public int pins { get; set; }
    //イメージふぁるが読めたかどうかのフラグ
    public bool directory_download_complete_flag {get; private set;}
    [SerializeField]
    private LoadingScene loadingScene;
    //名前を表示するテキスト
    [SerializeField]
    private TMPro.TextMeshProUGUI roomname_tmp;
    //選択したポート名を表示するテキスト
    [SerializeField]
    private TMPro.TextMeshProUGUI portname_tmp;
    //タイトルテキスト
    [SerializeField]
    private TMPro.TextMeshProUGUI titlename_tmp;
    [SerializeField]
    private TextMeshProUGUI causion_tmp;

    //元となるパネル
    [SerializeField]
    private GameObject panel_prefab;
    //生成するパネルを収容
    public List<GameObject> panel_objs { get; private set; }
    //パネルの親
    [SerializeField]
    public GameObject panel_parent;

    //ローカルでは使わないものを非表示にする
    [SerializeField]
    private GameObject[] hideobject;
    [SerializeField]
    private GameObject[] hideobject_local;

    //使用するテクスチャの保存先
    public Dictionary<string, string> texturename_dic { get; set; }
    public Dictionary<string, Sprite> texture_dic { get; private set; }
    //public List<Sprite> texture_list { get; private set; }
    public List<TMP_Dropdown.OptionData> op_data { get; private set; }
    //テクスチャの数
    private int image_length;

    //使用するオーディオファイルの保存先
    public Dictionary<string, AudioClip> textureaudio_dic { get; set; }
    [SerializeField]
    private Sprite speaker_sprite;
    [SerializeField]
    private AudioSource audiorecorder_audiosource;


    //ドロップダウンの選択(バイブマンの動き方)
    public List<string> vibework_list { get; private set; }
    //ドロップダウンの選択(大きさ)
    public List<string> panelscale_list { get; private set; }
    //ドロップダウンの選択（回転)
    public List<string> panelrotate_list { get; private set; }
    //ドロップダウンの選択(透明度)
    public List<string> panelopacity_list { get; private set; }

    //設定を収納しておくやつ
    public List<GameObject> panelsettings_list { get; set; }
    public List<GameObject> dragsettings_list { get; set; }
    //rivate List<GameObject> movesettings_list;
    public bool panelsetting_flag { get; private set; }
    [SerializeField]
    private Image panelsettingbutton_image;
    [SerializeField]
    private Image backbutton_image;
    [SerializeField]
    private Image exitbutton_image;


    //デフォルトに戻すやつ
    [SerializeField]
    private GameObject default_panel;
    private GameObject defaultset_obj;

    //注視時間
    [SerializeField]
    private GameObject userassistant_panel;
    public float dwell_time { get; private set; }
    [SerializeField]
    private TextMeshProUGUI dwelltime_tmp;
    [SerializeField]
    private Image[] selectmode_image;
    private const string dwell_ = "dwell_time";
    private const string selectmode_ = "select_mode_enter";
    [SerializeField]
    private Image userassistant_image;

    //生成枚数
    private int x_ = 4;
    private int y_ = 2;
    private int[] cre_x = new int[6] { 1, 2, 3, 2, 3, 4 };
    private int[] cre_y = new int[6] { 1, 1, 1, 2, 2, 2 };
    //private int[] cre_x = new int[2] { 2, 4 };
    //private int[] cre_y = new int[2] { 2, 2 };
    //ボタン間の空白
    private float space = 20f;

    [SerializeField]
    private Sprite defalt_sprite;

    [SerializeField]
    private AudioSource selectSE;

    [SerializeField]
    private GameObject donttouchpanel_obj;
    [SerializeField]
    private GameObject backgroundsetting_obj;
    [SerializeField]
    private GameObject imagepreset_obj;
    [SerializeField]
    private GameObject intraction_obj;
    [SerializeField]
    private GameObject mixcardcreate_obj;

    [SerializeField]
    private TextMeshProUGUI preset_text_tmp;
    //ショートカットしない
    private static bool shortcutkey_flag = true;

    List<GameObject> playing_obj_list;

    //カードの番号とカードを対応させる
    public Dictionary<string, GameObject> CardNumber_CardObject_Dic { get; private set; }

    //プリセットを管理するスクリプト
    [SerializeField]
    Preset_Setting_Manager PSM;

    //対応していない拡張子のファイルが見つかった場合に警告する
    [SerializeField]
    GameObject fileloadfaild_dialogpanel;

    //使用するジングルの保存先
    public Dictionary<string, AudioClip> jingleaudio_dic { get; set; }
    //[SerializeField]
    //AudioSource jingleAudioSource;

    private void Awake()
    {

        selectSE.volume = 0f;

        if (PhotonNetwork.connected)
        {
            foreach (var obj in hideobject_local)
            {
                obj.SetActive(false);
            }
            foreach (var obj in hideobject)
            {
                obj.SetActive(true);
            }

            this.enabled = false;
        }
        else
        {
            donttouchpanel_obj.SetActive(true);
            foreach (var obj in hideobject)
            {
                obj.SetActive(false);
            }
            foreach (var obj in hideobject_local)
            {
                obj.SetActive(true);
            }
        }
    }

    private void Start()
    {
        directory_download_complete_flag = false;
        playing_obj_list = new List<GameObject>();
        mixing_obj_list = new List<GameObject>();
        dwell_time = BayatGames.SaveGameFree.SaveGame.Load<float>(dwell_, 2.0f);
        DwellTimeChange(0);
        CoolTimeDropDown_First();

        //pinのやつ
        pins = 0;

        panelsetting_flag = false;

        #if !UNITY_WEBGL
        //選択したポートの名前を入れる
        if(SerialManager.CurrentPorts.Count() > 0)
            portname_tmp.text = SerialManager.CurrentPorts[0].PortName;
        #endif
        //roomの名前
        roomname_tmp.text = "Local";
        //タイトルの名前
        //titlename_tmp.text = "振動フィードバック バイブマンβ2";
        //titlename_tmp.text = "イラストカード選択" + "\n<size=\"15\"><color=\"yellow\">★「ラッチ」のみ同時動作が可能です。</color></size>";
        titlename_tmp.text = "イラストカード選択";
        titlename_tmp.gameObject.transform.localPosition = new Vector3(0f, titlename_tmp.gameObject.transform.localPosition.y, titlename_tmp.gameObject.transform.localPosition.z);
        causion_tmp.text = "<size=\"15\"><color=\"yellow\">注意:各chの同時動作は「ラッチ」のみです</color></size>";

        StartCoroutine(StartManager());
        StartCoroutine(selectSE_On());
        //StartCoroutine(SetSettingPreset("00"));
    }

    IEnumerator selectSE_On()
    {
        yield return new WaitForSeconds(0.5f);
        selectSE.volume = 0.5f;
    }

    private IEnumerator StartManager()
    {
        TitleManager.createnumber = BayatGames.SaveGameFree.SaveGame.Load<int>(PANEL_CREATE, 3);
        x_ = cre_x[TitleManager.createnumber];
        y_ = cre_y[TitleManager.createnumber];
        string start_preset = BayatGames.SaveGameFree.SaveGame.Load<string>(PRESET_NUMBER, "1");

        yield return StartCoroutine(GetSettingPreset(start_preset, true));
        yield return StartCoroutine(SerchDirectory());
        yield return StartCoroutine(SerchDirectory_AudioClip());
        yield return StartCoroutine(SerchDirectory_JINGLE_AudioClip());
        yield return StartCoroutine(PreSetSample_First(int.Parse(start_preset) - 1));
        CreatePanelDropDown_First();
        yield return StartCoroutine(CreatePanel(x_, y_));
        SelectModeChange(BayatGames.SaveGameFree.SaveGame.Load<int>(selectmode_, 2));
        directory_download_complete_flag = true;
        yield return new WaitForSeconds(1.0f);
        donttouchpanel_obj.SetActive(false);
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
        jingleaudio_dic = new Dictionary<string, AudioClip>();

        //デフォルトのやつ
        texturename_dic.Add("ボタン", "");
        texture_dic.Add("ボタン", defalt_sprite);
        textureaudio_dic.Add("ボタン", null);
        jingleaudio_dic.Add("ボタン", null);

        var notcoorectformat_list = new List<string>();
        var serch_extention = new List<string>() { "png", "jpg", "jpeg", "gif", "bmp", "PNG", "JPEG", "JPG", "GIF", "BMP" };

        foreach (var profile in OptionManager.ImageFile_Profile_List)
        {
            if (profile.use_flag)
            {
                string directory_path = profile.path;//".\\YOUR_RESOURCES\\" + OptionManager.ImageFile_Name;
                System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(directory_path);
                var filesInResouceFolder = di.EnumerateFiles("*", SearchOption.TopDirectoryOnly);
                foreach (var file in filesInResouceFolder)
                {
                    
                    //拡張子の削除
                    string[] p = file.Name.Split('.');
                    //スペースの削除もいるかも？
                    //metaの削除
                    if (p.Length == 2)
                    {
                        if (serch_extention.Contains(p[1]))
                        {
                            texturename_dic.Add(file.FullName, p[1]);
                            AddTexture_Async(file.FullName, file.FullName, p[1]);

                            //var cor = AddTexture(directory_path + "/" + fi.Name, p[0]);
                            //StartCoroutine(cor);

                        }
                        else
                        {
                            //読み込めないファイルが混じっている場合
                            notcoorectformat_list.Add(file.FullName);
                        }
                    }
                }
            }
        }

        StartCoroutine(NotCorrectFormatFile_Dialog(notcoorectformat_list));
        yield return null;
    }

    /// <summary>
    /// 読み込めないファイルについて表示する
    /// </summary>
    /// <param name="name_list"></param>
    /// <returns></returns>
    IEnumerator NotCorrectFormatFile_Dialog(List<string> name_list/*, string format*/)
    {
        foreach(var name in name_list)
        {
            var txt = fileloadfaild_dialogpanel.GetComponentInChildren<TextMeshProUGUI>();
            txt.text = "\"" + name /*+ format*/ + "\"" + "\nは、対応していない拡張子です。";
            fileloadfaild_dialogpanel.SetActive(true);
            yield return new WaitForSeconds(1f);
            fileloadfaild_dialogpanel.SetActive(false);
        }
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
                        else
                        {
                            textureaudio_dic[a] = null;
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
            Debug.Log("exist:" + tex_exist + "  " + "Name:" + directory_path);

            //テクスチャの名前に対応するwavファイルが存在しない場合
            using (WWW www = new WWW(Path.Combine(Directory.GetCurrentDirectory() + directory_path + fi.Name)))  //※あくまでローカルファイルとする
            {
                while (!www.isDone)
                    yield return null;

                try
                {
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
                catch(System.Exception e)
                {
                    Debug.Log(e);
                }

            }
        }
    }

    private IEnumerator SerchDirectory_JINGLE_AudioClip()
    {

        string directory_path = "./YOUR_RESOURCES/JUKE_BOX/";
        string a;

        if (Directory.Exists(directory_path))
        {
            yield return StartCoroutine(Convert_JINGLE_AudioClip(directory_path));

            System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(directory_path);
            var serch_extention = new string[1] { "wav"};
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
                    cor = LoadAudioClip_JINGLE(directory_path, fi, p);
                    yield return StartCoroutine(cor);
                }
            }
        }
        else
        {
            Debug.Log("NotFiles : " + directory_path);
        }

    }

    private IEnumerator Convert_JINGLE_AudioClip(string path)
    {
        System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(path);

        var serch_extention = new string[1] { "mp3" };
        var files = di.EnumerateFiles("*", SearchOption.AllDirectories);
        Debug.Log("DirectoryCount : " + files.Count());
        Debug.Log("Heresss");
        IEnumerator cor;
        foreach (var fi in files)
        {
            //拡張子の削除
            string[] p = fi.Name.Split('.');
            if (serch_extention.Contains(p[1]))
            {
                yield return StartCoroutine(Selected_BGM.Convert_mp3_to_wav(path + p[0]));
                //読み取り専用か調べて、強制的に削除
                if ((fi.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                {
                    fi.Attributes = FileAttributes.Normal;
                }
                fi.Delete();
            }
        }

    }

    private IEnumerator LoadAudioClip_JINGLE(string directory_path,FileInfo fi,string[] p)
    {
        Debug.Log(Path.Combine(Directory.GetCurrentDirectory() + directory_path + fi.Name));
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

            //重複して追加される場合がある
            if (!jingleaudio_dic.ContainsKey(p[0]))
            {
                jingleaudio_dic.Add(p[0], audio);
            }
        }
    }

    #endregion



    /// <summary>
    #region /// リストに画像を保存する
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    private IEnumerator AddTexture(string path, string name)
    {
        /*
        if (path.Contains(".bmp"))
        {
            using (var bmp = new System.Drawing.Bitmap(path,false))
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    for (int y = 0; y < bmp.Height; y++)
                    {
                        var pixelColor = bmp.GetPixel(x, y);
                        var newColor = System.Drawing.Color.FromArgb(pixelColor.R, 0, 0);
                        bmp.SetPixel(x, y, newColor);
                    }
                }

                //System.Drawing.ImageFormatConverter(bmp,System.Drawing.Imaging.ImageFormat.Png);
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
        }
        else
        {
            WWW www = new WWW(path);
            yield return www;
            var tex = www.textureNonReadable;
            texture_dic.Add(name, Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero));
            textureaudio_dic.Add(name, null);
        }
        */
        WWW www = new WWW(path);
        yield return www;
        var tex = www.textureNonReadable;
        texture_dic.Add(name, Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero));
        textureaudio_dic.Add(name, null);
        jingleaudio_dic.Add(name, null);

        /*
        byte[] values;
        using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
        {
            BinaryReader bin = new BinaryReader(fileStream);
            yield return values = bin.ReadBytes((int)bin.BaseStream.Length);
            bin.Close();
            var tex = new Texture2D(256, 256);
            yield return tex.LoadImage(values);
            texture_dic.Add(name, Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero));
            textureaudio_dic.Add(name, null);
        }
        */
    }

    private async void AddTexture_Async(string path, string name, string format)
    {
        //拡張子なしのファイル名を取得
        string filename = Path.GetFileName(name);
        string finename_without_extention = Path.GetFileNameWithoutExtension(name);

        //メインスレッドの確保
        var main_thread = SynchronizationContext.Current;
        #if UNITY_WEBGL
        return;
        #endif
        await Task.Run(() =>
        {
            if (format == "bmp" || format == "BMP")
            {
                main_thread.Post(_ =>
                {
                    //exif判定ありで読み込み
                    //var bmp = Check_Exif_Data(path);
                    //exif判定なしで読み込み
                    var bytes = File.ReadAllBytes(path);
                    var loader = new B83.Image.BMP.BMPLoader();
                    //loader.ForceAlphaReadWhenPossible = true; // can be uncomment to read alpha
                    var bmpImage = loader.LoadBMP(bytes);
                    Texture2D tex = bmpImage.ToTexture2D();
                    //tex.Compress(true);
                    //tex.Apply(false, false);
                    tex.Apply(false, true);
                    texture_dic.Add(name, Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero));
                    textureaudio_dic.Add(name, null);
                }, null);
            }
            else if (format == "gif" || format == "GIF")
            {
                #if !UNITY_WEBGL
                main_thread.Post(_ =>
                {
                    //var ms = new MemoryStream();
                    GifDecoder gifDecoder = new GifDecoder();
                    gifDecoder.Read(path);
                    var frame = gifDecoder.GetFrame(0);
                    var d_path = ".\\YOUR_RESOURCES\\" + finename_without_extention + "_conv" + ".png";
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
                            texture_dic.Add(name, sp);
                            textureaudio_dic.Add(name, null);
                            File.Delete(d_path);
                            break;
                        }
                    }
                    /*
                    GifDecoder gifDecoder = new GifDecoder();
                    gifDecoder.Read(path);
                    var frame = gifDecoder.GetFrame(0);
                    //frame.Save(name + "_conv" + ".png", System.Drawing.Imaging.ImageFormat.Png);
                    frame.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    var buffer = new byte[ms.Length];
                    ms.Position = 0;
                    ms.Read(buffer, 0, buffer.Length);
                    Texture2D tex = new Texture2D(1, 1);
                    tex.LoadImage(buffer);
                    texture_dic.Add(name, Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero));
                    textureaudio_dic.Add(name, null);
                    */
                    /*
                    var bmp = new System.Drawing.Bitmap(path);
                    var loader = new B83.Image.BMP.BMPLoader();
                    MemoryStream ms = new MemoryStream();
                    bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                    var bmpImage = loader.LoadBMP(ms.GetBuffer());
                    Texture2D tex = bmpImage.ToTexture2D();
                    texture_dic.Add(name, Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero));
                    textureaudio_dic.Add(name, null);
                    */
                }, null);
                /*
                //exif判定なしで読み込み
                var fs = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                var bin = new System.IO.BinaryReader(fs);
                var bytes = bin.ReadBytes((int)bin.BaseStream.Length);
                bin.Close();
                main_thread.Post(_ =>
                {
                    var tex = new Texture2D(1, 1);
                    tex.LoadImage(bytes);

                    texture_dic.Add(name, Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero));
                    textureaudio_dic.Add(name, null);
                }, null);
                */
            #endif
            }
            else
            {
                //exif判定ありで読み込み
                /*
                main_thread.Post(_ =>
                {
                    var bmp = Check_Exif_Data(path);
                    MemoryStream ms = new MemoryStream();
                    bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    var buffer = new byte[ms.Length];
                    ms.Position = 0;
                    ms.Read(buffer, 0, buffer.Length);
                    Texture2D tex = new Texture2D(1, 1);
                    tex.LoadImage(buffer);
                    texture_dic.Add(name, Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero));
                    textureaudio_dic.Add(name, null);
                }, null);
                */

                //exif判定なしで読み込み
                var fs = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                var bin = new System.IO.BinaryReader(fs);
                var bytes = bin.ReadBytes((int)bin.BaseStream.Length);
                bin.Close();
                fs.Close();
                main_thread.Post(_ =>
                {
                    var tex = new Texture2D(4, 4);
                    tex.LoadImage(bytes);
                    //tex.Compress(true);
                    //tex.Apply(false, false);
                    tex.Apply(false, true);
                    texture_dic.Add(name, Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero));
                    textureaudio_dic.Add(name, null);
                }, null);
            }

        }
        );
    }

#if !UNITY_WEBGL
    /// <summary>
    /// Exif情報から画像を回転させる
    /// </summary>
    /// <param name="path"></param>
    /// <returns></returns>
    System.Drawing.Bitmap Check_Exif_Data(string path)
    {
        var bmp = new System.Drawing.Bitmap(path);
        // 0x0112 = Orientation を保持するタグ ID
        var property = bmp.PropertyItems.FirstOrDefault(p => p.Id == 0x0112);
        if (property != null)
        {
            var rotation = System.Drawing.RotateFlipType.RotateNoneFlipNone;
            var orientation = (ExifOrientation)System.BitConverter.ToUInt16(property.Value, 0);
            Debug.Log("orientation:" + orientation);
            switch (orientation)
            {
                case ExifOrientation.TopLeft:
                    break;
                case ExifOrientation.TopRight:
                    rotation = System.Drawing.RotateFlipType.RotateNoneFlipX;
                    break;
                case ExifOrientation.BottomRight:
                    rotation = System.Drawing.RotateFlipType.Rotate180FlipNone;
                    break;
                case ExifOrientation.BottomLeft:
                    rotation = System.Drawing.RotateFlipType.RotateNoneFlipY;
                    break;
                case ExifOrientation.LeftTop:
                    rotation = System.Drawing.RotateFlipType.Rotate270FlipY;
                    break;
                case ExifOrientation.RightTop:
                    rotation = System.Drawing.RotateFlipType.Rotate90FlipNone;
                    break;
                case ExifOrientation.RightBottom:
                    rotation = System.Drawing.RotateFlipType.Rotate90FlipY;
                    break;
                case ExifOrientation.LeftBottom:
                    rotation = System.Drawing.RotateFlipType.Rotate270FlipNone;
                    break;
            }

            var c_bmp = (System.Drawing.Bitmap)bmp.Clone();
            c_bmp.RotateFlip(rotation);

            //property.Value = System.BitConverter.GetBytes((ushort)ExifOrientation.TopLeft);
            //c_bmp.SetPropertyItem(property);
            

            return c_bmp;

        }
        else
        {
            Debug.Log("not orientation:");
            return bmp;
        }
    }
#endif

    public enum ExifOrientation : ushort
    {
        TopLeft = 1,
        TopRight = 2,
        BottomRight = 3,
        BottomLeft = 4,
        LeftTop = 5,
        RightTop = 6,
        RightBottom = 7,
        LeftBottom = 8
    }

    #endregion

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
        //panel_parent.transform.localPosition = new Vector3(panel_parent.transform.localPosition.x, panel_parent.transform.localPosition.y - 10f, panel_parent.transform.localPosition.z);

        var texname_list = texturename_dic.Keys.ToList();

        //ドロップダウンの要素を作成
        op_data = new List<TMP_Dropdown.OptionData>();
        /*
        foreach(var texname in texname_list)
        {
            string file_name = Path.GetFileNameWithoutExtension(texname);
            op_data.Add(
        }
        */
        for (int i = 0; i < texname_list.Count; i++)
        {
            string file_name = Path.GetFileNameWithoutExtension(texname_list[i]);
            Debug.Log("name :" + file_name);
            op_data.Add(new TMP_Dropdown.OptionData(file_name, texture_dic[texname_list[i]]));
        }
        var shotTime = XMLManager.XML_ShotTime_Read(99);
        //バイブマンの動かし方
        vibework_list = new List<string>();
        vibework_list.Add("ワンショット");
        vibework_list.Add("ラッチ");
        vibework_list.Add("" + "ラッチ(点滅)");
        vibework_list.Add("" + "ロールオーバー");
        vibework_list.Add("" + "ジュークボックス♪");
        foreach(var device in EyeMoTBleManager.Instance.BleDevices)
        {
            vibework_list.Add(device.Name);
        }
        vibework_list.Add("" + " " + shotTime + "sec (カスタム)");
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
        //ドロップダウンの選択(回転)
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
        dragsettings_list = new List<GameObject>();

        //混合カードの倍率用
        mix_pow = s;

        //ラインを引く用20210118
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
        //初期化及び、生成
        panel_objs = new List<GameObject>();
        for (int i = 0; i < y_obj; i++)
        {
            for (int j = 0; j < x_obj; j++)
            {
                var obj = Instantiate(panel_prefab);
                obj.transform.SetParent(panel_parent.transform, false);
                var pos_x = 0f/*panel_parent.transform.localPosition.x*/ - (space * x_obj) - (size_parent.x / 2) + ((((size_parent.x / x_obj) / 2) + space) * ((2 * j) + 1));
                var pos_y = (panel_parent.transform.localPosition.y + (space * y_obj)) + (size_parent.y / 2) - ((((size_parent.y / y_obj) / 2) + (space)) * ((2 * i) + 1));
                //var pos_y = (panel_parent.transform.localPosition.y + (sup * y_obj) + (space * y_obj)) + (size_parent.y / 2) - ((((size_parent.y / y_obj) / 2) + (space) - (sup)) * ((2 * i) + 1));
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
                var set_obj = obj.GetComponent<LocalPortPanel_Manager>().setting_buttons;
                panelsettings_list.Add(set_obj);
                set_obj.SetActive(false);
                //var mov_obj = obj.GetComponent<LocalPortPanel_Manager>().movesetting_buttons;
                //movesettings_list.Add(mov_obj);
                //mov_obj.SetActive(false);
                var drg_obj = obj.GetComponent<LocalPortPanel_Manager>().dragmove_buttons;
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
        //色変更
        foreach (var o in panel_objs)
        {
            if (o == obj)
            {
                /*
                o.GetComponentsInChildren<Image>()[2+1].enabled = false;
                o.GetComponentsInChildren<Image>()[3 + 1].enabled = true;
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
                o.GetComponentsInChildren<Image>()[2 + 1].enabled = false;
                o.GetComponentsInChildren<Image>()[3 + 1].enabled = false;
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
                    dragsettings_list[panel_objs.IndexOf(o)].SetActive(false);


                    //o.GetComponentsInChildren<Image>()[2 + 1].enabled = true;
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

        default_panel.GetComponentsInChildren<Button>()[1].interactable = true;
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

    /// <summary>
    /// ジングルの音声ファイルがあれば、データーをセットして再生する。
    /// </summary>
    /// <param name="itemtext"></param>
    public void JingleChack(string itemtext, AudioSource jingleAudioSource)
    {
        Debug.Log("Item" + itemtext);

        if (jingleaudio_dic.ContainsKey(itemtext))
        {
            if (jingleaudio_dic[itemtext] != null)
            {
                if (!jingleAudioSource.isPlaying)
                {
                    if(jingleAudioSource.clip == jingleaudio_dic[itemtext])
                    {
                        //同じ曲
                        jingleAudioSource.UnPause();
                    }
                    else
                    {
                        jingleAudioSource.Stop();
                        //異なる曲
                        jingleAudioSource.clip = jingleaudio_dic[itemtext];
                        jingleAudioSource.Play();
                    }

                }
                else
                {
                    jingleAudioSource.Pause();
                }
            }
            
        }
    }

    /*
    //ドロップダウンの処理
    public void ChangeImage_DropDown(TMP_Dropdown drp, GameObject obj)
    {
        //ボタンのテクスチャを設定する
        obj.GetComponentsInChildren<Image>()[1].sprite = texture_list[drp.value];
    }
    */

    private void MouseOverSettings(bool which)
    {

        foreach (var o in panel_objs)
        {
            try
            {
                o.GetComponent<LocalPortPanel_Manager>().MouseOver_WorkingText(which);
            }
            catch (System.NullReferenceException e)
            {
                o.GetComponent<Mix_LocalPortPanel_Manager>().MouseOver_WorkingText(which);
                Debug.Log(e);
            }
        }

    }

    public void SelectModeChange(int num)
    {
        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");

        LocalPortPanel_Manager.modeselect_flag = num;

        if (num == 0)
        {
            selectmode_image[0].color = ModeON_COLOR;
            selectmode_image[1].color = ONCOLOR;
            selectmode_image[2].color = OFFCOLOR;
            selectmode_image[3].enabled = false;
            selectmode_image[4].color = OFFCOLOR;
            selectmode_image[5].color = OFFCOLOR;
            MouseOverSettings(false);
            FindObjectOfType<MouseMoveInputManager>().IsMouseMoveInput = false;
        }
        else if (num == 1)
        {
            selectmode_image[0].color = OFFCOLOR;
            selectmode_image[1].color = OFFCOLOR;
            selectmode_image[2].color = OFFCOLOR;
            selectmode_image[3].enabled = true;
            selectmode_image[4].color = ModeON_COLOR;
            selectmode_image[5].color = OFFCOLOR;
            MouseOverSettings(true);
            FindObjectOfType<MouseMoveInputManager>().IsMouseMoveInput = false;
        }
        else if (num == 2)
        {
            selectmode_image[0].color = OFFCOLOR;
            selectmode_image[1].color = OFFCOLOR;
            selectmode_image[2].color = ModeON_COLOR;
            selectmode_image[3].enabled = true;
            selectmode_image[4].color = OFFCOLOR;
            selectmode_image[5].color = OFFCOLOR;
            MouseOverSettings(false);
            FindObjectOfType<MouseMoveInputManager>().IsMouseMoveInput = false;
        }
        else if(num == 3)
        {
            selectmode_image[0].color = OFFCOLOR;
            selectmode_image[1].color = OFFCOLOR;
            selectmode_image[2].color = OFFCOLOR;
            selectmode_image[3].enabled = true;
            selectmode_image[4].color = OFFCOLOR;
            selectmode_image[5].color = ModeON_COLOR;
            MouseOverSettings(false);
            FindObjectOfType<MouseMoveInputManager>().IsMouseMoveInput = true;
        }

        BayatGames.SaveGameFree.SaveGame.Save(selectmode_, num);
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
            if (dwell_time > 0.1f)
            {
                dwell_time += (value / 10f);
            }
        }

        dwelltime_tmp.text = dwell_time.ToString("F1") + "s";
        BayatGames.SaveGameFree.SaveGame.Save(dwell_, dwell_time);
    }

    #if !UNITY_WEBGL
    /// <summary>
    /// ポートのリセットとボタンのリセットを行う
    /// </summary>
    public void PortReset_Button()
    {
        //Debug.Log("押されてる？");
        //ポートリセット
        SerialManager.Instance.PortReset();
        /*
        var pol = new List<GameObject>(playing_obj_list);
        //ボタンリセット
        foreach(var obj in pol)
        {
            if(!mixing_obj_list.Contains(obj))
                obj.GetComponent<LocalPortPanel_Manager>().CardPlaying_Reset();
            else
                obj.GetComponent<Mix_LocalPortPanel_Manager>().CardPlaying_Reset();
        }
        */

        //動作中のフラグを初期化する
        PSM.PresetMovePanel_Raycast(true);
        panelsettingbutton_image.raycastTarget = true;
        backbutton_image.raycastTarget = true;
        exitbutton_image.raycastTarget = true;
        userassistant_image.enabled = false;
        backbutton_image.color = ON_COLOR;
        exitbutton_image.color = ON_COLOR;
        panelsettingbutton_image.color = ONCOLOR;
        GroupSeccionLocal_TimerFlag = false;
        RatchButtonIS_Playing = false;
        LocalPortPanel_Manager.GeneralButtonIS_Playing = false;//このフラグはなんの意味があるのかわからん
        //


        CreatePanelDropDown_Change(true);
    }
    #endif
    /*
    /// <summary>
    /// 特定のボタンを削除する
    /// </summary>
    /// <param name="_obj"></param>
    public void ObjReset_Button(GameObject _obj)
    {
        var pol = new List<GameObject>(playing_obj_list);
        //ボタンリセット
        foreach (var obj in pol)
        {
            if (obj == _obj)
            {
                if (!mixing_obj_list.Contains(obj))
                    obj.GetComponent<LocalPortPanel_Manager>().CardPlaying_Reset();
                else
                    obj.GetComponent<Mix_LocalPortPanel_Manager>().CardPlaying_Reset();
            }
        }
    }
    */

    public void Escape_Button()
    {
        if (!PhotonNetwork.connected)
        {
            StartCoroutine(SceneMove_Judge("escape"));
        }
        //loadingScene.LoadTitleScene();
    }

    public void ExitButton()
    {
        if (!PhotonNetwork.connected)
        {
            StartCoroutine(SceneMove_Judge("exit"));
        }
        //Application.Quit();
    }

    private IEnumerator SceneMove_Judge(string cause)
    {
        //PSI.CreatePanelNumber = TitleManager.createnumber.ToString();
        BayatGames.SaveGameFree.SaveGame.Save(PANEL_CREATE, TitleManager.createnumber);
        BayatGames.SaveGameFree.SaveGame.Save(PRESET_NUMBER, (preset_dropdown.value + 1).ToString());
        var cor = XMLManager.NextXMLWrite((preset_dropdown.value + 1).ToString(), panelSettingInfo,TitleManager.createnumber.ToString(), true);//XMLManager.WriteXML_PanelSetting(TitleManager.createnumber.ToString(), PSI, true);
        yield return StartCoroutine(cor);
        yield return cor.Current;

        yield return null;
        switch (cause)
        {
            case "escape":
                loadingScene.LoadTitleScene();
                break;
            case "exit":
                Application.Quit();
                break;
        }
    }

    /// <summary>
    /// デフォルトに戻すボタン
    /// </summary>
    [SerializeField]
    private GameObject defaltbutton_dialog;
    int defalt_select;
    public void DefaultButton_DialogOpen(int select)
    {
        defalt_select = select;
        switch (select)
        {
            case 0:
                defaltbutton_dialog.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "位置"+" を全てリセットしますか？";
                break;
            case 1:
                defaltbutton_dialog.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = "サイズ"+" を全てリセットしますか？";
                break;
            case 2:
                defaltbutton_dialog.GetComponentInChildren<TMPro.TextMeshProUGUI>().text =  "カード"+ " を全て復活させますか？";
                break;
        }
        if (!defaltbutton_dialog.activeSelf)
            defaltbutton_dialog.SetActive(true);
    }

    public void DefaultButton(bool which)
    {
        if (which)
        {
            switch (defalt_select)
            {
                case 0:
                    foreach(var obj in panel_objs)
                    {
                        if(!mixing_obj_list.Contains(obj))
                            obj.GetComponent<LocalPortPanel_Manager>().DefaultPosition_Button();
                        else
                            obj.GetComponent<Mix_LocalPortPanel_Manager>().DefaultPosition_Button();
                    }
                    break;
                case 1:
                    foreach (var obj in panel_objs)
                    {
                        if (!mixing_obj_list.Contains(obj))
                            obj.GetComponent<LocalPortPanel_Manager>().DefaultScale_Button();
                        else
                            obj.GetComponent<Mix_LocalPortPanel_Manager>().DefaultScale_Button();
                    }
                    break;
                case 2:
                    foreach (var obj in panel_objs)
                    {
                        if (!obj.activeSelf)
                            obj.SetActive(true);
                    }
                    break;
            }
        }

        if (defaltbutton_dialog.activeSelf)
            defaltbutton_dialog.SetActive(false);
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

        if (cooltime_dropdown != null)
        {
            cooltime_dropdown.ClearOptions();
            foreach (var s in st)
            {
                cooltime_dropdown.options.Add(new TMPro.TMP_Dropdown.OptionData(s));
            }

            cooltime_dropdown.value = 0;//BayatGames.SaveGameFree.SaveGame.Load<int>(cooltime_string, 0);
                                        //CoolTimeDropDown_Change();
        }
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
        if (cooltime_raycast != null)
        {
            if (cooltime_toggle.isOn)
            {
                cooltime_raycast.SetActive(false);
            }
            else
            {
                cooltime_raycast.SetActive(true);
            }
        }

        BayatGames.SaveGameFree.SaveGame.Save(cooltime_flag_string, cooltime_toggle.isOn);

    }

    public void SettingButton()
    {

        if (panelsetting_flag)
        {
            panelsetting_flag = false;
            //panelsettingbutton_image.color = ONCOLOR;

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
            foreach (var obj in dragsettings_list)
            {
                //設定のグループ
                if (obj.activeSelf)
                    obj.SetActive(false);
            }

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

            //userassistant_panel.SetActive(false);
            userassistant_panel.SetActive(true);
            default_panel.SetActive(false);
            cooltime_obj.SetActive(false);
            backgroundsetting_obj.SetActive(false);
            imagepreset_obj.SetActive(false);
            intraction_obj.SetActive(false);
            mixcardcreate_obj.SetActive(false);
            PSM.PresetMovePanel_Raycast(true);
        }
        else
        {
            panelsetting_flag = true;
            //panelsettingbutton_image.color = OFFCOLOR;

            foreach (var o in panel_objs)
            {
                /*
                if (o.GetComponentsInChildren<Image>()[3 + 1].enabled)
                {
                    //設定のグループ
                    panelsettings_list[panel_objs.IndexOf(o)].SetActive(true);
                    movesettings_list[panel_objs.IndexOf(o)].SetActive(true);

                }
                else
                {
                    o.GetComponentsInChildren<Image>()[2 + 1].enabled = true;
                }
                */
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
                                dragsettings_list[panel_objs.IndexOf(o)].SetActive(true);
                            }
                            else
                            {
                                foreach (var __o in objs)
                                {
                                    if(__o.tag == "hidepanel")
                                        __o.GetComponent<Image>().enabled = true;
                                }
                            }
                            break;
                    }
                }

            }
            /*
            foreach (var o in panel_objs)
            {
                o.GetComponent<Image>().raycastTarget = false;
            }
            */
            userassistant_panel.SetActive(true);
            default_panel.SetActive(true);
            cooltime_obj.SetActive(true);
            backgroundsetting_obj.SetActive(true);
            imagepreset_obj.SetActive(true);
            intraction_obj.SetActive(true);
            mixcardcreate_obj.SetActive(true);
            PSM.PresetMovePanel_Raycast(false);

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

    #region        //音声ファイルが新しく作成されたときに更新する
    public void ImageListDropDownUpdate()
    {
        //音声ファイルが新しく作成されたときに更新する。
        //戻るボタンにトリガーを付けておく
        StartCoroutine(corutine());

    }

    IEnumerator corutine()
    {
        yield return StartCoroutine(SerchDirectory_AudioClip());

        var texname_list = texturename_dic.Keys.ToList();
        op_data = new List<TMP_Dropdown.OptionData>();
        for (int i = 0; i < texname_list.Count; i++)
        {    
            string file_name = Path.GetFileNameWithoutExtension(texname_list[i]);
            op_data.Add(new TMP_Dropdown.OptionData(file_name, texture_dic[texname_list[i]]));
        }

        foreach (var obj in panel_objs)
        {
            //obj.GetComponent<LocalPortPanel_Manager>().NameListAdd();
            if(!mixing_obj_list.Contains(obj))
                obj.GetComponent<LocalPortPanel_Manager>().ChangeImage_DropDown_First();
        }
    }

    #endregion

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log("Escape");
            if (shortcutkey_flag)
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
    }

    public static bool GroupSeccionLocal_TimerFlag = false;
    /// <summary>
    /// タイマー起動時に、自分とほかのパネルを押せないようにする
    /// </summary>
    /// <param name="waittime"></param>
    /// <returns></returns>
    public IEnumerator Timer_WaitCorutine(float waittime, GameObject hit_obj)
    {
        Debug.Log("Timer");
        userassistant_image.enabled = true;
        GroupSeccionLocal_TimerFlag = true;
        foreach (var obj in panel_objs)
        {
            //if (obj != hit_obj)
            obj.GetComponentInChildren<Button>().interactable = false;/*obj.GetComponentInChildren<Image>().raycastTarget = false;*/
        }
        PSM.PresetMovePanel_Raycast(false);
        panelsettingbutton_image.raycastTarget = false;
        backbutton_image.raycastTarget = false;
        exitbutton_image.raycastTarget = false;
        //userassistant_image.enabled = true;
        backbutton_image.color = OFF_COLOR;
        exitbutton_image.color = OFF_COLOR;
        panelsettingbutton_image.color = OFFCOLOR;
        //再生中のオブジェクトとして保存する
        if (!playing_obj_list.Contains(hit_obj))
        {
            playing_obj_list.Add(hit_obj);
        }
        //----------------------------------
        yield return new WaitForSeconds(waittime);
        //----------------------------------
        //連続再生なしの場合
        if (!BayatGames.SaveGameFree.SaveGame.Load<bool>(cooltime_flag_string, false))
        {
            //hit_obj.GetComponentInChildren<Button>().interactable = true;
            foreach (var obj in panel_objs)
            {
                if (obj != hit_obj)
                    obj.GetComponentInChildren<Button>().interactable = true;//obj.GetComponentInChildren<Image>().raycastTarget = true;
                else
                    obj.GetComponent<ButtonMouseOver>().timer_flag = true;
            }
        }
        else
        {
            foreach (var obj in panel_objs)
            {
                obj.GetComponentInChildren<Button>().interactable = true;//obj.GetComponentInChildren<Image>().raycastTarget = true;

            }
        }
        PSM.PresetMovePanel_Raycast(true);
        panelsettingbutton_image.raycastTarget = true;
        backbutton_image.raycastTarget = true;
        exitbutton_image.raycastTarget = true;
        userassistant_image.enabled = false;
        backbutton_image.color = ON_COLOR;
        exitbutton_image.color = ON_COLOR;
        panelsettingbutton_image.color = ONCOLOR;
        GroupSeccionLocal_TimerFlag = false;
        //userassistant_image.enabled = false;
        //再生中のオブジェクトとして保存したものを削除する
        if (playing_obj_list.Contains(hit_obj))
        {
            playing_obj_list.Remove(hit_obj);
        }
        //---------------------------------------------
    }

    private static bool rach_wait_flag = false;
    /// <summary>
    /// ラッチ起動時に、ほかのパネルを押せないようにする
    /// </summary>
    /// <param name="waittime"></param>
    /// <returns></returns>
    public IEnumerator Ratch_WaitCorutine(GameObject _obj)
    {
        /*
        yield return null;
        //ちょい厄介な奴(ラッチ起動中でもタイマーを使えるようになれば用済み)--------
        bool check = false;
        foreach (var ob in panel_objs)
        {
            bool f = ob.GetComponent<LocalPortPanel_Manager>().rach_on_flag;
            if (f)
            {
                check = true;
                break;
            }
        }

        if (!check)
        {
            rach_wait_flag = !rach_wait_flag;
            panelsettingbutton_image.raycastTarget = !rach_wait_flag;
            backbutton_image.raycastTarget = !rach_wait_flag;
            exitbutton_image.raycastTarget = !rach_wait_flag;
            userassistant_image.enabled = rach_wait_flag;
            if (!panelsettingbutton_image.raycastTarget)
            {
                backbutton_image.color = OFF_COLOR;
                exitbutton_image.color = OFF_COLOR;
            }
            else
            {
                backbutton_image.color = ON_COLOR;
                exitbutton_image.color = ON_COLOR;
            }
            foreach (var obj in panel_objs)
            {
                if (obj != _obj)
                {
                    //ラッチ以外の動作なら使用させない
                    if (obj.GetComponent<LocalPortPanel_Manager>().work_select_prop != 1)
                        obj.GetComponent<Image>().raycastTarget = !rach_wait_flag;
                }
            }

            Debug.Log("!rach_wait_flag" + !rach_wait_flag);
            yield return null;
        }
        //---------
        */

        //保管
        rach_wait_flag = !rach_wait_flag;
        /*
        panelsettingbutton_image.raycastTarget = !rach_wait_flag;
        backbutton_image.raycastTarget = !rach_wait_flag;
        exitbutton_image.raycastTarget = !rach_wait_flag;
        //userassistant_image.enabled = rach_wait_flag;
        if (!panelsettingbutton_image.raycastTarget)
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
        foreach (var obj in panel_objs)
        {
            if (obj != _obj)
            {
                try
                {
                    int a = obj.GetComponent<LocalPortPanel_Manager>().work_select_prop;
                    //ラッチ以外の動作なら使用させない               
                    if (a != 1 && a != 2 && a != 3 && a != 4)
                    {
                        obj.GetComponent<Button>().interactable = false;//obj.GetComponentInChildren<Image>().raycastTarget = !rach_wait_flag;

                        Debug.Log("ratch_wait_flag");
                    }
                }
                catch (System.NullReferenceException e)
                {
                    Debug.Log(e);
                }

            }
        }

        //再生中のオブジェクトとして保存する
        if (!playing_obj_list.Contains(_obj))
        {
            playing_obj_list.Add(_obj);
        }
        else
        {
            playing_obj_list.Remove(_obj);
        }
        //----------------------------------

        Debug.Log("!rach_wait_flag" + !rach_wait_flag);
        yield return null;

    }


    //ちょい厄介な奴(ラッチ起動中でもタイマーも使えるようになれば用済み)
    public bool RatchButtonIS_Playing { get; private set; } = false;
    public IEnumerator CheckRachButtonIsPlaying(GameObject use_obj)
    {
        PSM.PresetMovePanel_Raycast(false);
        userassistant_image.enabled = true;
        //rach_wait_flag = !rach_wait_flag;
        panelsettingbutton_image.raycastTarget = false;
        backbutton_image.raycastTarget = false;
        exitbutton_image.raycastTarget = false;
        backbutton_image.color = OFF_COLOR;
        exitbutton_image.color = OFF_COLOR;
        panelsettingbutton_image.color = OFFCOLOR;

        bool which = false;
        foreach (var obj in panel_objs)
        {
            try
            {
                if (obj.GetComponent<LocalPortPanel_Manager>().RatchButtonIS_Playing)
                {
                    which = true;
                    break;
                }
            }
            catch (System.NullReferenceException e)
            {
                if (obj.GetComponent<Mix_LocalPortPanel_Manager>().RatchButtonIS_Playing)
                {
                    which = true;
                    break;
                }
                //obj.GetComponent<Mix_LocalPortPanel_Manager>().RatchButtonIS_Playing;
                Debug.Log(e);
            }
        }
        RatchButtonIS_Playing = which;
        Debug.Log("RatchButtonIS_Playing:" + RatchButtonIS_Playing);

        yield return null;
        if (!which)
        {
            foreach (var obj in panel_objs)
            {
                if (obj != use_obj)
                {
                    var btn = obj.GetComponent<Button>();
                    if (!btn.interactable)
                    {
                        btn.interactable = true;
                    }
                    /*
                    var img = obj.GetComponentInChildren<Image>();//obj.GetComponent<Image>();
                    if (!img.raycastTarget)
                    {
                        img.raycastTarget = true;
                    }
                    */
                }
            }

            PSM.PresetMovePanel_Raycast(true);
            userassistant_image.enabled = false;
            panelsettingbutton_image.raycastTarget = true;
            backbutton_image.raycastTarget = true;
            exitbutton_image.raycastTarget = true;
            backbutton_image.color = ON_COLOR;
            exitbutton_image.color = ON_COLOR;
            panelsettingbutton_image.color = ONCOLOR;
        }
    }

    #region<XML系>
    private const string pin_sprit = "pin_sprit_";
    private const string work_select = "work_select_";
    private const string scale_select = "scale_select_";
    private const string rotate_select = "rotate_select_";
    private const string move_select_x = "move_select_x_";
    private const string move_select_y = "move_select_y_";
    private const string preset_string = "setting_preset";
    private static char split_char = ',';
    private List<string> preset_name_string = new List<string>(10) { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10" };
    //IniFileManager.PanelSettingInfo PSI { get; set; }
    public XMLManager.PanelSettingInfo panelSettingInfo { get; set; }
    [SerializeField]
    public TMPro.TMP_Dropdown preset_dropdown;
    /*
    //プリセットの作成
    public IEnumerator SetSettingPreset(string sectionnumber, TextMeshProUGUI text)
    {
        PSI.CreatePanelNumber = TitleManager.createnumber.ToString();

        //var scr = XMLManager.TakeScreenShot(sectionnumber, false);
        //yield return StartCoroutine(scr);
        //Debug.Log((string)scr.Current);

        text.text = "";
        //XMLに書き込み
        var cor = XMLManager.NextXMLWrite(sectionnumber, PSI,TitleManager.createnumber.ToString());//XMLManager.WriteXML_PanelSetting(sectionnumber, PSI, false);
        yield return StartCoroutine(cor);
        Debug.Log((string)cor.Current);
        text.text = "OK!";
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(PreSetSampleImage_Set());
        text.text = "Save";
    }
    */
    /// <summary>
    /// XMLを都度書き換える
    /// </summary>
    /// <returns></returns>
    public IEnumerator EveryTime_SetPriset()
    {
        var cor = XMLManager.NextXMLWrite((preset_dropdown.value + 1).ToString(), panelSettingInfo, TitleManager.createnumber.ToString(), true);//XMLManager.WriteXML_PanelSetting(sectionnumber, PSI, false);
        yield return StartCoroutine(cor);
        Debug.Log((string)cor.Current);
        //yield return StartCoroutine(PreSetSampleImage_Set());
    }
    /*
    private IEnumerator GetPanelSettingManager(string sectionnumber, bool defalt, TextMeshProUGUI text)
    {
        text.text = "";

        //yield return StartCoroutine(XMLManager.ScreenShotToSprite(sectionnumber, defalt));
        yield return StartCoroutine(GetSettingPreset(sectionnumber, defalt));
        Debug.Log("SetPSI");
        yield return StartCoroutine(ResetPanelObject());

        text.text = "OK!";
        yield return new WaitForSeconds(1f);
        text.text = "Load";
    }
    */
    /// <summary>
    /// XML読み込み
    /// </summary>
    /// <param name="sectionnumber"></param>
    /// <param name="defalt"></param>
    /// <returns></returns>
    public IEnumerator GetSettingPreset(string sectionnumber, bool defalt)
    {
        //XMLを読み込み
        var cor = XMLManager.NextXMLRead(sectionnumber, TitleManager.createnumber.ToString(), true);//XMLManager.ReadXML_PanelSetting(sectionnumber, defalt);
        yield return StartCoroutine(cor);
        yield return panelSettingInfo = (XMLManager.PanelSettingInfo)cor.Current;

        Debug.Log("ReadPSI");
    }
    /// <summary>
    /// パネルを作り直す
    /// </summary>
    /// <returns></returns>
    private IEnumerator ResetPanelObject()
    {
        yield return TitleManager.createnumber = int.Parse(panelSettingInfo.CreatePanelNumber);
        x_ = cre_x[TitleManager.createnumber];
        y_ = cre_y[TitleManager.createnumber];

        foreach (var obj in panel_objs)
        {
            Destroy(obj);
        }
        foreach(var obj in CardNumber_CardObject_Dic.Values)
        {
            Destroy(obj);
        }
        mixing_obj_list = new List<GameObject>();
        Panel_LinkLine_Manager.ResetDataList();

        yield return null;

        //pinのやつ
        pins = 0;
        donttouchpanel_obj.SetActive(true);
        yield return StartCoroutine(CreatePanel(x_, y_));
        //プリセットの移動系
        yield return StartCoroutine(FindObjectOfType<Preset_Setting_Manager>().PreSetLoadAndExtend_OK());

        donttouchpanel_obj.SetActive(false);
    }

    /*
    public void PresetButton(GameObject obj)
    {
        var tex_tmp = obj.GetComponentInChildren<TextMeshProUGUI>();
        if (obj.name.Contains("Save"))
        {
            StartCoroutine(SetSettingPreset((preset_dropdown.value+1).ToString(), tex_tmp));
        }
        else
        {
            StartCoroutine(GetPanelSettingManager((preset_dropdown.value + 1).ToString(), false, tex_tmp));
        }
    }
    */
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
            StartCoroutine(FindObjectOfType<Preset_Setting_Manager>().InitNameDataCheck(preset_dropdown));
        });

        var coroutine = XMLManager.NextXML_PreSetNameRead_First(TitleManager.createnumber.ToString(), true);
        yield return StartCoroutine(coroutine);
        yield return preset_name_string = (List<string>)coroutine.Current;
        foreach(var p in preset_name_string)
        {
            Debug.Log("p:"+p);
        }
        
        preset_dropdown.ClearOptions();
        preset_dropdown.AddOptions(preset_name_string);
        preset_number_tmp.text = "0" + (cre_x[TitleManager.createnumber] * cre_y[TitleManager.createnumber]).ToString();
        preset_text_tmp.text = ""+ preset_number_tmp.text + "枚モード: " + preset_dropdown.captionText.text;
        preset_dropdown.value = preset_dropdown_value;
        yield return null;
        //設定のXMLを読み込んで反映させる
        yield return StartCoroutine(XMLManager.XML_FieldSetting_First((preset_dropdown.value + 1), TitleManager.createnumber));
        FindObjectOfType<ParticleManager>().ParticleNameDropDownFirst();
        StartCoroutine(FindObjectOfType<Preset_Setting_Manager>().InitNameDataCheck(preset_dropdown));
    }

    static string keep_name;

    public IEnumerator PresetSample_Reload()
    {
        preset_dropdown.onValueChanged.RemoveAllListeners();
        preset_dropdown.ClearOptions();

        var coroutine = XMLManager.NextXML_PreSetNameRead_First(TitleManager.createnumber.ToString(), true);
        yield return StartCoroutine(coroutine);
        yield return preset_name_string = (List<string>)coroutine.Current;
        foreach (var p in preset_name_string)
        {
            Debug.Log("p:" + p);
        }

        preset_dropdown.AddOptions(preset_name_string);
        preset_dropdown.value = preset_name_string.IndexOf(keep_name);

        preset_number_tmp.text = "0" + (cre_x[TitleManager.createnumber] * cre_y[TitleManager.createnumber]).ToString();
        preset_text_tmp.text = "" + preset_number_tmp.text + "枚モード: " + preset_dropdown.captionText.text;

        preset_dropdown.onValueChanged.AddListener(delegate
        {
            PresetDropdownChange();
            StartCoroutine(FindObjectOfType<Preset_Setting_Manager>().InitNameDataCheck(preset_dropdown));
        });
        StartCoroutine(FindObjectOfType<Preset_Setting_Manager>().InitNameDataCheck(preset_dropdown));
    }

    [SerializeField]
    private GameObject presetsample_parent_obj;
    [SerializeField]
    private GameObject presetsample_obj;
    private Image[] presetsample_obj_image;
    [SerializeField]
    private TMPro.TextMeshProUGUI preset_number_tmp;
    private IEnumerator PreSetSampleImage_Set()
    {
        /*
        var sample_psi = new XMLManager.PanelSettingInfo();
        //XMLを読み込み
        var cor = XMLManager.NextXMLRead((preset_name_string.IndexOf(preset_dropdown.captionText.text) + 1).ToString(), TitleManager.createnumber.ToString());//XMLManager.ReadXML_PanelSetting(preset_name_string.IndexOf(preset_dropdown.captionText.text).ToString(), false);
        yield return StartCoroutine(cor);
        yield return sample_psi = (XMLManager.PanelSettingInfo)cor.Current;
        if (sample_psi == null)
            yield break;
        Debug.Log("sample_psi.CreatePanelNumber" + sample_psi.CreatePanelNumber);
        int x = cre_x[int.Parse(sample_psi.CreatePanelNumber)];
        int y = cre_y[int.Parse(sample_psi.CreatePanelNumber)];

        for (int i = 0; i < x; i++)
        {
            for (int j = 0; j < y; j++)
            {
                if (textureaudio_dic.ContainsKey(sample_psi.ImageName[(y * i) + j]))
                {
                    yield return presetsample_obj_image[(y * i) + j].sprite = texture_dic[sample_psi.ImageName[(y * i) + j]];

                    var p_size = presetsample_obj_image[(y * i) + j].GetComponent<RectTransform>().sizeDelta;
                    var t_size = texture_dic[sample_psi.ImageName[(y * i) + j]].texture;
                    var x_ = t_size.width / p_size.x;
                    var y_ = t_size.height / p_size.y;
                    presetsample_obj_image[(y * i) + j].transform.localScale = new Vector3(1.0f * x_, 1.0f * y_, 1f);
                    var f_scale = presetsample_obj_image[(y * i) + j].transform.localScale;
                    float arc_x = p_size.x / t_size.width;
                    float arc_y = p_size.y / t_size.height;
                    float arc_s;
                    if (arc_x < arc_y)
                        arc_s = arc_x;
                    else
                        arc_s = arc_y;
                    presetsample_obj_image[(y * i) + j].transform.localScale = new Vector3(f_scale.x * arc_s, f_scale.y * arc_s, 1f);


                }
                else
                {
                    if (sample_psi.ImageName[(y * i) + j] == "ボタン")
                    {
                        yield return presetsample_obj_image[(y * i) + j].sprite = defalt_sprite;


                        var p_size = presetsample_obj_image[(y * i) + j].GetComponent<RectTransform>().sizeDelta;
                        var t_size = defalt_sprite.texture;
                        var x_ = t_size.width / p_size.x;
                        var y_ = t_size.height / p_size.y;
                        presetsample_obj_image[(y * i) + j].transform.localScale = new Vector3(1.0f * x_, 1.0f * y_, 1f);
                        var f_scale = presetsample_obj_image[(y * i) + j].transform.localScale;
                        float arc_x = p_size.x / t_size.width;
                        float arc_y = p_size.y / t_size.height;
                        float arc_s;
                        if (arc_x < arc_y)
                            arc_s = arc_x;
                        else
                            arc_s = arc_y;
                        presetsample_obj_image[(y * i) + j].transform.localScale = new Vector3(f_scale.x * arc_s, f_scale.y * arc_s, 1f);


                    }
                }
            }
        }
        */
        yield break;
    }
    /// <summary>
    /// ドロップダウンから呼び出す
    /// </summary>
    public void PresetDropdownChange()
    {
        keep_name = preset_dropdown.captionText.text;
        StartCoroutine(preset_dropdownchange_cor());
        BayatGames.SaveGameFree.SaveGame.Save(PRESET_NUMBER, (preset_dropdown.value + 1).ToString());
        StartCoroutine(FindObjectOfType<BackGroundChange>().BackGroundXML_Exchange());
    }
    private IEnumerator preset_dropdownchange_cor()
    {
        //XMLを読み込み
        var cor = XMLManager.NextXMLRead((preset_dropdown.value + 1).ToString(), TitleManager.createnumber.ToString(), true);//XMLManager.ReadXML_PanelSetting(sectionnumber, defalt);
        yield return StartCoroutine(cor);
        yield return panelSettingInfo = (XMLManager.PanelSettingInfo)cor.Current;
        Debug.Log("ReadPSI");
        Debug.Log("SetPSI");
        yield return StartCoroutine(ResetPanelObject());
        preset_number_tmp.text = "0" + (cre_x[TitleManager.createnumber] * cre_y[TitleManager.createnumber]).ToString();
        preset_text_tmp.text = "" + preset_number_tmp.text + "枚モード: " + preset_dropdown.captionText.text;
        preset_inputfild.text = preset_dropdown.captionText.text;
        //default_panel.GetComponentsInChildren<Button>()[1].interactable = false;
        //設定のXMLを読み込んで反映させる
        yield return StartCoroutine(XMLManager.XML_FieldSetting_First((preset_dropdown.value + 1), TitleManager.createnumber));
        FindObjectOfType<ParticleManager>().ParticleNameDropDownFirst();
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
        var cor = XMLManager.NextXML_PreSetNameWrite((preset_name_string.IndexOf(preset_dropdown.captionText.text) + 1).ToString(), preset_inputfild.text, TitleManager.createnumber.ToString(), true);
        yield return StartCoroutine(cor);
        yield return t = (string)cor.Current;
        int num = preset_name_string.IndexOf(preset_dropdown.captionText.text);
        preset_dropdown.options[num].text = t;
        preset_dropdown.captionText.text = t;
        preset_number_tmp.text = "0" + (cre_x[TitleManager.createnumber] * cre_y[TitleManager.createnumber]).ToString();
        preset_text_tmp.text = "" + preset_number_tmp.text + "枚モード: " + preset_dropdown.captionText.text;
        preset_name_string[num] = t;
    }

    /// <summary>
    /// Preset_setting_Managerで使用
    /// </summary>
    /// <returns></returns>
    public IEnumerator preset_dropdownname_cor(string preset_num,string new_text)
    {
        string t;
        //string num_add = "0" + (x_ * y_).ToString();
        var cor = XMLManager.NextXML_PreSetNameWrite(preset_num, new_text, TitleManager.createnumber.ToString(), true);
        yield return StartCoroutine(cor);
        yield return t = (string)cor.Current;
        //int num = preset_name_string.IndexOf(preset_dropdown.captionText.text);
        //preset_dropdown.options[num].text = t;
        //preset_dropdown.captionText.text = t;
        //preset_number_tmp.text = "0" + (cre_x[TitleManager.createnumber] * cre_y[TitleManager.createnumber]).ToString();
        //preset_text_tmp.text = "プリセット(" + preset_number_tmp.text + "): " + preset_dropdown.captionText.text;
        //preset_name_string[num] = t;


    }

    public void PreSetReNamePanel()
    {
        preset_inputfild_obj.SetActive(!preset_inputfild_obj.activeSelf);
        if (preset_inputfild_obj.activeSelf)
        {
            //shortcutkey_flag = true;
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
        createpanel_dropdown.AddOptions(new List<string>(6) { "01","02","03","04","06","08"});
        createpanel_dropdown.value = TitleManager.createnumber;

        //ドロップダウンのコンポーネントにメソッドを定義
        createpanel_dropdown.onValueChanged.AddListener(delegate
        {
            CreatePanelDropDown_Change_Quetion();

            //もし1枚ならプリセットを出さないようにする
            if (createpanel_dropdown.value == 0) FindObjectOfType<VibeManUIDisplayController>().mixCardAddButton_SetActive(false);
            else FindObjectOfType<VibeManUIDisplayController>().mixCardAddButton_SetActive(true);
        });

        //もし1枚ならプリセットを出さないようにする
        if (createpanel_dropdown.value == 0) FindObjectOfType<VibeManUIDisplayController>().mixCardAddButton_SetActive(false);
        else FindObjectOfType<VibeManUIDisplayController>().mixCardAddButton_SetActive(true);
    }
    public void CreatePanelDropDown_Change_Quetion()
    {
        preset_changepanel.SetActive(true);
    }
    public void CreatePanelDropDown_Change(bool is_reset_prisetnumber)
    {
        if (is_reset_prisetnumber)
        {
            Debug.Log("Debug3");
            //プリセット番号をリセットする
            //preset_dropdown.value = 0;
            //カード作成しなおす
            TitleManager.createnumber = createpanel_dropdown.value;
            BayatGames.SaveGameFree.SaveGame.Save(PANEL_CREATE, TitleManager.createnumber);
            StartCoroutine(PreSetSample_First(preset_dropdown.value));
            PresetDropdownChange();
            preset_changepanel.SetActive(false);
            //default_panel.GetComponentsInChildren<Button>()[1].interactable = false;
        }
        else
        {
            Debug.Log("Debug");
            createpanel_dropdown.value = TitleManager.createnumber;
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
            TitleManager.createnumber = createpanel_dropdown.value;
            BayatGames.SaveGameFree.SaveGame.Save(PANEL_CREATE, TitleManager.createnumber);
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
        if(mixing_obj_list == null)
        {
            mixing_obj_list = new List<GameObject>();
        }
        var obj = Instantiate(mixing_panel_prefab);
        obj.transform.SetParent(panel_parent.transform, false);
        obj.transform.SetAsFirstSibling();//最初の方に並び替える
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
            XMLManager.XML_MixCard_AddWrite(preset_dropdown.value + 1, int.Parse(panelSettingInfo.CreatePanelNumber), pins , mcs);
            obj.GetComponent<Mix_LocalPortPanel_Manager>().mcs = mcs;
        }
        obj.GetComponent<Mix_LocalPortPanel_Manager>().Start_Method();
    }

    /// <summary>
    /// Mixカードが以前起動時に作成されているかを確認する
    /// </summary>
    private void MixCard_ReadXML()
    {
        
        var mixcard_list = XMLManager.XML_MixCard_Read(preset_dropdown.value + 1, int.Parse(panelSettingInfo.CreatePanelNumber));
        foreach(var mixcard in mixcard_list)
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
