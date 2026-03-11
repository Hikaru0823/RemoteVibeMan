using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using TMPro;
using BayatGames.SaveGameFree;
using System.Linq;

public class Selected_BGM : MonoBehaviour
{
    //BGMの名前を記録するための変数
    private const string bgm_name_data = "bgm_name_data";

    //使いたい各BGMのシーン名を入力
    [SerializeField]
    string[] sceneBGMEntry;
    //デフォルトで使用するBGMを登録
    [SerializeField]
    AudioClip[] bgmDefaltClip;
    //シーンのBGMを変更するゲームオブジェクト
    [SerializeField]
    GameObject bgmDropdownObj;
    //シーンのBGMを変更するゲームオブジェクトの親
    [SerializeField]
    Transform bgmDropdownObj_Parent;

    //[SerializeField]
    //private TMP_Dropdown bgm_dropdown_tmp;

    [SerializeField]
    private AudioSource defaltbgm_audiosource;
    private const string BGM_PATH = "\\..\\YOUR_RESOURCES\\BGM\\";

    //bgmの名称保存用
    private static List<string> bgmname_list;
    //bgmのaudioclip保存用
    private static List<AudioClip> bgm_clip_list;
    //シーンのBGMを変更するオブジェクトのリスト
    List<GameObject> bgmDropdownObj_List;
    //シーンのBGMを管理するリスト
    static List<int> bgmDropdownValue_List;
    //シーンのデフォルトのBGMを管理するリスト
    static List<AudioClip> bgmDefaltClip_List;
    //ゲームを一度起動したら、一回だけ実行される。
    private static bool OnlyAwakeLoadBGM = false;
    //ドロップダウンの値を取得
    //private int dropdown_value;

    private void Awake()
    {
        bgmDropdownObj_List = new List<GameObject>();
        if (!OnlyAwakeLoadBGM)
        {
            //初期化
            //dropdown_value = 0;
            bgmname_list = new List<string>();
            bgm_clip_list = new List<AudioClip>();
            bgmDropdownValue_List = new List<int>();
            bgmDefaltClip_List = new List<AudioClip>(bgmDefaltClip);
            bgmname_list.Add("Defalt_BGM");
            bgm_clip_list.Add(defaltbgm_audiosource.clip);
            StartCoroutine(GetBGM());
            OnlyAwakeLoadBGM = true;
        }
        else
        {
            StartCoroutine(CreateBGMEntry());
            /*
            foreach (var name in sceneBGMEntry)
            {
                var obj = Instantiate(bgmDropdownObj);
                obj.transform.SetParent(bgmDropdownObj_Parent, false);
                var drp = obj.GetComponentInChildren<TMPro.TMP_Dropdown>();
                drp.ClearOptions();
                drp.AddOptions(bgmname_list);

                //前回選択したBGMをセットする
                var load_path = SaveGame.Load<string>(bgm_name_data + name, "Defalt_BGM");
                if (bgmname_list.Contains(load_path))
                {
                    drp.value = bgmname_list.IndexOf(load_path);
                }
                else
                {
                    drp.value = 0;
                    SaveGame.Save(bgm_name_data + name, "Defalt_BGM");
                }

                drp.onValueChanged.AddListener(delegate
                {
                    SaveGame.Save(bgm_name_data + name, drp.captionText.text);
                    Debug.Log("bgm_name_data-> " + drp.captionText.text);
                });

            }
            */
        }
    }

    //mp3をwavに変更できるが、NAudio.dllがいるぞ
    public static IEnumerator Convert_mp3_to_wav(string path_name)
    {
        NAudio.Wave.WaveFormat format = new NAudio.Wave.WaveFormat(44100, 16, 1);
        NAudio.Wave.Mp3FileReader reader = new NAudio.Wave.Mp3FileReader(path_name + ".mp3");
        //NAudio.MediaFoundation.MediaType mediaType = new NAudio.MediaFoundation.MediaType(format);
        using (NAudio.Wave.WaveFormatConversionStream stream = new NAudio.Wave.WaveFormatConversionStream(format, reader))
        {
            //encoder.Encode(bgmPath + name + ".wav", reader);
            NAudio.Wave.WaveFileWriter.CreateWaveFile(path_name + ".wav", stream);
            //Option_Manager.Create_wavFilePath_list.Add(bgmPath + name + ".wav"); // 作成したwavを終了時に消すために作った関数やけど使ってない
        }

        yield return null;
    }

    private IEnumerator GetBGM()
    {

        //ディレクトリのパスを取得
        var di = new DirectoryInfo(Application.dataPath + BGM_PATH);
        //ディレクトリ以下に存在するファイルの名前を取得
        var fileinfo = new List<FileInfo>();
        //拡張子mp3をすべて取得
        fileinfo.AddRange(di.GetFiles("*.mp3"));
        //wavに変換する
        foreach (var fi in fileinfo)
        {
            //string s = "File://" + fi;
            yield return StartCoroutine(Convert_mp3_to_wav(Path.GetFileNameWithoutExtension(fi.Name)));

        }
        //mp3を削除
        foreach (var fi in fileinfo)
        {
            //読み取り専用か調べて、強制的に削除
            if ((fi.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
            {
                fi.Attributes = FileAttributes.Normal;
            }
            fi.Delete();
        }

        //ディレクトリ以下に存在するwavファイルの名前を取得
        var fileinfo_wav = new List<FileInfo>();
        //拡張子mp3をすべて取得
        fileinfo_wav.AddRange(di.GetFiles("*.wav"));
        //名前順に並び替える
        fileinfo_wav.Sort(delegate (FileInfo x, FileInfo y) { return x.Name.CompareTo(y.Name); });
        foreach (var fi in fileinfo_wav)
        {
            //"File://"とは、ファイルを開きますよというスキーム名。
            var path = "File://" + fi;
            var www = new WWW(path);
            yield return www;
            bgm_clip_list.Add(www.GetAudioClip(true, true));

            //指定したパスのファイル名を拡張子を取り除いて返す
            bgmname_list.Add(Path.GetFileNameWithoutExtension(path).Replace(",", ""));
        }

        StartCoroutine(CreateBGMEntry());

    }

    IEnumerator CreateBGMEntry()
    {
        var num_list = sceneBGMEntry.ToList();
        foreach (var name in sceneBGMEntry)
        {
            var obj = Instantiate(bgmDropdownObj);
            obj.transform.SetParent(bgmDropdownObj_Parent, false);
            obj.GetComponentInChildren<TextMeshProUGUI>().text = " " + name;
            var drp = obj.GetComponentInChildren<TMPro.TMP_Dropdown>();
            drp.ClearOptions();
            drp.AddOptions(bgmname_list);

            yield return null;

            //前回選択したBGMをセットする
            var load_path = SaveGame.Load<string>(bgm_name_data + name, "Defalt_BGM");
            if (bgmname_list.Contains(load_path))
            {
                drp.value = bgmname_list.IndexOf(load_path);
            }
            else
            {
                drp.value = 0;
                SaveGame.Save(bgm_name_data + name, "Defalt_BGM");
            }

            drp.onValueChanged.AddListener(delegate
            {
                SaveGame.Save(bgm_name_data + name, drp.captionText.text);
                Debug.Log("bgm_name_data-> " + drp.captionText.text + ":" + num_list.IndexOf(name));
                StartCoroutine(TestBGM_Play(num_list.IndexOf(name), drp.value));
            });

            bgmDropdownValue_List.Add(drp.value);
            yield return null;
        }

        yield return null;

        TestBGM_Stop();
    }

    [SerializeField]
    private AudioSource titlebgm_audiosource;//タイトルのBGMのAudioSouce
    [SerializeField]
    private Image audio_image;
    [SerializeField]
    private Sprite[] audio_sprite;
    //private bool testplaybgm_flag = false;
    IEnumerator TestBGM_Play(int i, int drp_value)
    {
        bgmDropdownValue_List[i] = drp_value;

        //タイトルのBGMがあるなら止める
        if (titlebgm_audiosource != null)
            titlebgm_audiosource.Stop();

        if (defaltbgm_audiosource.isPlaying)
            defaltbgm_audiosource.Stop();

        yield return null;
        //audio_image.sprite = audio_sprite[0];

        if (drp_value == 0)
        {
            defaltbgm_audiosource.clip = SetAudioClip(i);
        }
        else
        {
            defaltbgm_audiosource.clip = bgm_clip_list[drp_value];
        }
        defaltbgm_audiosource.Play();

    }

    public void TestBGM_Stop()
    {
        defaltbgm_audiosource.Stop();

        var aud = SetAudioClip(0);

        if (titlebgm_audiosource != null)
        {
            titlebgm_audiosource.Stop();
            titlebgm_audiosource.clip = aud;
            titlebgm_audiosource.Play();
        }

        //audio_image.sprite = audio_sprite[1];
    }

    public static AudioClip SetAudioClip(int scene_num)
    {
        Debug.Log("scene_num:" + scene_num);

        // nullチェックと範囲チェック
        if (bgmDropdownValue_List == null || bgmDefaltClip_List == null || bgm_clip_list == null)
        {
            Debug.LogWarning("BGMリストが初期化されていません");
            return null;
        }
        if (scene_num < 0 || scene_num >= bgmDropdownValue_List.Count || scene_num >= bgmDefaltClip_List.Count)
        {
            Debug.LogWarning("scene_numがリストの範囲外です: " + scene_num);
            return null;
        }

        int dropdownValue = bgmDropdownValue_List[scene_num];

        if (dropdownValue == 0)
        {
            return bgmDefaltClip_List[scene_num];
        }
        else
        {
            // bgm_clip_listの範囲チェック
            if (dropdownValue < 0 || dropdownValue >= bgm_clip_list.Count)
            {
                Debug.LogWarning("dropdownValueがbgm_clip_listの範囲外です: " + dropdownValue);
                return null;
            }
            return bgm_clip_list[dropdownValue];
        }
    }

}

