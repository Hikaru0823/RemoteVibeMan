using System;
using System.Collections;
using System.IO;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class AudioRecoder : MonoBehaviour
{
    private const int Frequency = 44100;
    private const int MaxLengthSec = 600;

    private const int HeaderLength = 44;
    private const int RescaleFactor = 32767;

    private FileStream _fileStream;
    private AudioClip _audioClip;
    private string _micName = null;

    private Coroutine _recordingCoroutine;

    public bool IsRecording { get; private set; } = false;

    public const string path = "./YOUR_RESOURCES/SOUND_BOX/" + "test" + ".wav";
    private const string dir_path = "./YOUR_RESOURCES/SOUND_BOX/";

    public static WebCameraAudioPlay WCAP;

    //MikeListClass
    private MikeList ML;
    [SerializeField]
    private TMPro.TMP_Dropdown mike_dropdown;
    [SerializeField]
    private GameObject canvas_ar_obj;
    [SerializeField]
    private GameObject wordpad_obj;
    [SerializeField]
    private UnityEngine.UI.Image audiobutton_image;

    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private AudioClip recordstart_audioclip;
    [SerializeField]
    private UnityEngine.UI.Button audio_record_check_button;

    [SerializeField]
    private TMPro.TextMeshProUGUI rectime_tmp;
    private float rectime;
    //マイクボタンのイメージ
    [SerializeField]
    UnityEngine.UI.Image mike_button_image;
    //試聴ボタン
    [SerializeField]
    UnityEngine.UI.Button testplay_button;
    //破棄ボタン
    [SerializeField]
    UnityEngine.UI.Button worstfile_button;
    //ファイル保存表示ボタン
    [SerializeField]
    UnityEngine.UI.Button filesave_open_button;
    //音声録音した後に、マイクボタンを押せないようにするパネル
    [SerializeField]
    GameObject mike_record_blockpanel;

    //Audioの名前に使用するためのスクロールビュー
    [SerializeField]
    private GameObject ComponentSample_Content;
    [SerializeField]
    private GameObject ComponentSample_Panel_obj;
    private List<GameObject> ComponentSample_Panel_obj_list;
    private static bool component_content_flag;
    //
    //入力欄
    [SerializeField]
    private TMPro.TMP_InputField InputNameText;
    //音声ファイルの保存先を記載する
    [SerializeField]
    private TMPro.TextMeshProUGUI File_Save_Text;
    //音声ファイルが存在する場合のダイアログ
    [SerializeField]
    private GameObject File_Exist_Dialog_Panel;
    //ファイルの保存が成功した場合のパネル
    [SerializeField]
    private GameObject Success_File_Save_Panel;
    //音声ファイルを破棄する
    [SerializeField]
    private GameObject Dispose_Dialog_Panel;

    // Start is called before the first frame update
    void Start()
    {
        ML = new MikeList(mike_dropdown);
        WCAP = new WebCameraAudioPlay(audioSource);
        component_content_flag = false;

        testplay_button.onClick.AddListener(() => 
        {
            TestPlayWavFile();
        });
        worstfile_button.onClick.AddListener(() =>
        {
            DeleteWavFile();
            mike_record_blockpanel.SetActive(false);
            testplay_button.gameObject.SetActive(false);
            worstfile_button.gameObject.SetActive(false);
            filesave_open_button.gameObject.SetActive(false);
        });
        filesave_open_button.onClick.AddListener(() =>
        {
            wordpad_obj.SetActive(true);
        });

        //ファイルが存在する場合のダイアログ
        var dialog_child_buttons = File_Exist_Dialog_Panel.GetComponentsInChildren<UnityEngine.UI.Button>();
        dialog_child_buttons[0].onClick.AddListener(() =>
        {
            //キャンセル
            File_Exist_Dialog_Panel.SetActive(false);
        });
        dialog_child_buttons[1].onClick.AddListener(() =>
        {
            //OK
            AudioNameSet(true);
            File_Exist_Dialog_Panel.SetActive(false);
        });
        //音声ファイルが存在する場合に破棄するダイアログ
        var dispose_dialog_child_buttons = Dispose_Dialog_Panel.GetComponentsInChildren<UnityEngine.UI.Button>();
        dispose_dialog_child_buttons[0].onClick.AddListener(() =>
        {
            //キャンセル
            Dispose_Dialog_Panel.SetActive(false);
        });
        dispose_dialog_child_buttons[1].onClick.AddListener(() =>
        {
            //破棄
            StartCoroutine(BackButtonCoroutine());
            wordpad_obj.SetActive(false);
            canvas_ar_obj.SetActive(false);
            Dispose_Dialog_Panel.SetActive(false);
        });

        //mikeのリストを際確認するボタン
        audio_record_check_button.onClick.AddListener(() => 
        {
            ML.SerchMikeList();
        });
    }

    public void RecordButton()
    {
        if (!IsRecording)
        {
            StartRecord();
        }
        else
        {
            StopRecord();
            mike_record_blockpanel.SetActive(true);
            testplay_button.gameObject.SetActive(true);
            worstfile_button.gameObject.SetActive(true);
            filesave_open_button.gameObject.SetActive(true);
        }
    }

    #region<<RecordButton関係>>
    public void StartRecord()
    {
        #if UNITY_WEBGL
        return;
        #endif
        if (!Directory.Exists(dir_path))
        {
            Directory.CreateDirectory(dir_path);
        }

        if (IsRecording || _recordingCoroutine != null)
        {
            return;
        }

        IsRecording = true;
        _recordingCoroutine = StartCoroutine(StartRecordCoroutine());
        StartCoroutine(Mikeicon_BlinkCoroutine());
        audiobutton_image.color = Color.red;
        audioSource.PlayOneShot(recordstart_audioclip);
    }

    public void StopRecord()
    {
        StartCoroutine(StopRecordCoroutine());
    }

    /// <summary>
    /// yield return StartCoroutine(MicRecorder.StopRecord());
    /// </summary>
    public IEnumerator StopRecordCoroutine()
    {
        audiobutton_image.color = Color.black;
        IsRecording = false;
        yield return _recordingCoroutine;
        _recordingCoroutine = null;
    }


    private IEnumerator StartRecordCoroutine()
    {
        rectime = 0f;
        rectime_tmp.text = rectime.ToString("F2") + " s";
        yield return new WaitForSeconds(recordstart_audioclip.length);
        #if !UNITY_WEBGL
        try
        {
            //path = "./YOUR_RESOUCES/VoiceRecod/" + "test" + ".wav";

            _fileStream = new FileStream(path, FileMode.Create);
            const byte emptyByte = new byte();
            for (var count = 0; count < HeaderLength; count++)
            {
                _fileStream.WriteByte(emptyByte);
            }

            if (Microphone.devices.Length == 0)
            {
                yield break;
            }

            _micName = ML.select_microphone;
            _audioClip = Microphone.Start(_micName, true, MaxLengthSec, Frequency);
            var buffer = new float[MaxLengthSec * Frequency];

            var head = 0;
            int pos;
            do
            {
                rectime += Time.deltaTime; 
                rectime_tmp.text = rectime.ToString("F2") + " s";

                pos = Microphone.GetPosition(_micName);
                if (pos >= 0 && pos != head)
                {
                    _audioClip.GetData(buffer, 0);
                    var writeBuffer = CreateWriteBuffer(pos, head, buffer);
                    ConvertAndWrite(writeBuffer);
                    head = pos;
                }

                yield return null;
            } while (IsRecording);


            pos = Microphone.GetPosition(_micName);
            if (pos >= 0 && pos != head)
            {
                _audioClip.GetData(buffer, 0);
                var writeBuffer = CreateWriteBuffer(pos, head, buffer);
                ConvertAndWrite(writeBuffer);
            }

            Microphone.End(_micName);

            try
            {
                WriteWavHeader(_fileStream, _audioClip.channels, Frequency);
            }
            catch(System.NullReferenceException e)
            {
                StartCoroutine(NothingMikeDeviceDialog());
                yield break;
            }
        }
        finally
        {
            _fileStream?.Dispose();
            _fileStream = null;
            AudioClip.Destroy(_audioClip);
            _audioClip = null;
            _micName = null;
        }
        #endif
    }
    /// <summary>
    /// マイクがない場合の処理
    /// </summary>
    /// <returns></returns>
    IEnumerator NothingMikeDeviceDialog()
    {
        //マイクがない場合の処理
        var txt = Success_File_Save_Panel.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        var img = Success_File_Save_Panel.GetComponent<UnityEngine.UI.Image>();

        txt.text = "マイクがありません";
        Success_File_Save_Panel.SetActive(true);
        float m_t = 1.5f;
        var anim = new AnimationCurve(new Keyframe(0, 255), new Keyframe(m_t, 0));
        float t = 0;
        while (true)
        {
            t += Time.deltaTime;
            txt.color = new Color(txt.color.r, txt.color.g, txt.color.b, anim.Evaluate(t));
            img.color = new Color(img.color.r, img.color.g, img.color.b, anim.Evaluate(t));
            if (t >= m_t)
                break;
            yield return null;
        }
        Success_File_Save_Panel.SetActive(false);
    }


    /// <summary>
    /// マイクのアイコンを点滅させる
    /// </summary>
    /// <returns></returns>
    private IEnumerator Mikeicon_BlinkCoroutine()
    {
        //var s = mike_button_image.colors.selectedColor;
        //UnityEngine.UI.ColorBlock cb = mike_button_image.colors;

        int i = 255;
        do
        {
            mike_button_image.color = new Color(i/255f, i/255f, i/255f);
            //cb.selectedColor = new Color(i, i, i);
            //mike_button_image.colors = cb;
            yield return null;
            if (i <= 150)
                i = 255;
            i-= 2;
            Debug.Log("MikeC" + i);
        }
        while (IsRecording);

        mike_button_image.color = new Color(1,1,1);
    }
    #endregion

    #region<録音してwavファイルを作成するまで>

    private static float[] CreateWriteBuffer(int pos, int head, float[] buffer)
    {
        float[] writeBuffer;
        if (head < pos)
        {
            writeBuffer = new float[pos - head];
            Array.Copy(buffer, head, writeBuffer, 0, writeBuffer.Length);
        }
        else
        {
            writeBuffer = new float[(buffer.Length - head) + pos];
            Array.Copy(buffer, head, writeBuffer, 0, (buffer.Length - head));
            Array.Copy(buffer, 0, writeBuffer, (buffer.Length - head), pos);
        }

        return writeBuffer;
    }

    private void ConvertAndWrite(float[] dataSource)
    {
        Int16[] intData = new Int16[dataSource.Length];
        var bytesData = new byte[dataSource.Length * 2];
        for (int i = 0; i < dataSource.Length; i++)
        {
            intData[i] = (short)(dataSource[i] * RescaleFactor);
            var byteArr = new byte[2];
            byteArr = BitConverter.GetBytes(intData[i]);
            byteArr.CopyTo(bytesData, i * 2);
        }

        _fileStream.Write(bytesData, 0, bytesData.Length);
    }

    private void WriteWavHeader(FileStream fileStream, int channels, int samplingFrequency)
    {
        var samples = ((int)fileStream.Length - HeaderLength) / 2;

        fileStream.Flush();
        fileStream.Seek(0, SeekOrigin.Begin);

        Byte[] riff = System.Text.Encoding.UTF8.GetBytes("RIFF");
        fileStream.Write(riff, 0, 4);

        Byte[] chunkSize = BitConverter.GetBytes(fileStream.Length - 8);
        fileStream.Write(chunkSize, 0, 4);

        Byte[] wave = System.Text.Encoding.UTF8.GetBytes("WAVE");
        fileStream.Write(wave, 0, 4);

        Byte[] fmt = System.Text.Encoding.UTF8.GetBytes("fmt ");
        fileStream.Write(fmt, 0, 4);

        Byte[] subChunk1 = BitConverter.GetBytes(16);
        fileStream.Write(subChunk1, 0, 4);

        //UInt16 _two = 2;
        UInt16 _one = 1;

        Byte[] audioFormat = BitConverter.GetBytes(_one);
        fileStream.Write(audioFormat, 0, 2);

        Byte[] numChannels = BitConverter.GetBytes(channels);
        fileStream.Write(numChannels, 0, 2);

        Byte[] sampleRate = BitConverter.GetBytes(samplingFrequency);
        fileStream.Write(sampleRate, 0, 4);

        Byte[] byteRate = BitConverter.GetBytes(samplingFrequency * channels * 2);
        fileStream.Write(byteRate, 0, 4);

        UInt16 blockAlign = (ushort)(channels * 2);
        fileStream.Write(BitConverter.GetBytes(blockAlign), 0, 2);

        UInt16 bps = 16;
        Byte[] bitsPerSample = BitConverter.GetBytes(bps);
        fileStream.Write(bitsPerSample, 0, 2);

        Byte[] datastring = System.Text.Encoding.UTF8.GetBytes("data");
        fileStream.Write(datastring, 0, 4);

        Byte[] subChunk2 = BitConverter.GetBytes(samples * channels * 2);
        fileStream.Write(subChunk2, 0, 4);

        fileStream.Flush();
        fileStream.Close();
    }

    #endregion


    public void SerchMike()
    {
        ML.SerchMikeList();
    }

    public void MikeDropDownChange()
    {
        ML.MikeDropDownChange(mike_dropdown);
    }

    public void TestPlayWavFile()
    {

        StartCoroutine(LoadToAudioClipAndPlay(path));
    }

    public void DeleteWavFile()
    {

        try
        {
            File.Delete(path);
        }
        catch (IOException e)
        {
            Debug.Log(e);
        }

        rectime = 0f;
        rectime_tmp.text = rectime.ToString("F2") + " s";
    }

    #region <ファイルの読み込み（ダウンロード）と再生>
    IEnumerator LoadToAudioClipAndPlay(string path)
    {
        if (audioSource == null || string.IsNullOrEmpty(path))
            yield break;

        if (!File.Exists(path))
        {
            //ここにファイルが見つからない処理
            Debug.Log("File not found.");
            yield break;
        }

        using (WWW www = new WWW(Path.Combine(Directory.GetCurrentDirectory() + path)))  //※あくまでローカルファイルとする
        {
            while (!www.isDone)
                yield return null;

            AudioClip audioClip = www.GetAudioClip(false, true);
            if (audioClip.loadState != AudioDataLoadState.Loaded)
            {
                //ここにロード失敗処理
                Debug.Log("Failed to load AudioClip.");
                yield break;
            }

            //ここにロード成功処理
            audioSource.clip = audioClip;
            audioSource.Play();
            Debug.Log("Load success : " + path);
            StartCoroutine(Playing_Intraction(audioClip.length));
        }
    }

    IEnumerator Playing_Intraction(float play_time)
    {
        var img = testplay_button.gameObject.GetComponent<UnityEngine.UI.Image>();
        var anim = new AnimationCurve(new Keyframe(0, 255), new Keyframe(1.0f, 150));
        float time = 0;
        while (true)
        {
            Debug.Log("enters:"+ (anim.Evaluate(time % 1)/255));
            time += Time.deltaTime;
            img.color = new Color(anim.Evaluate(time%1) / 255f, anim.Evaluate(time%1) / 255f, anim.Evaluate(time%1) / 255f);
            if(time >= play_time)
            {
                img.color = new Color(1f, 1f, 1f);
                break;
            }
            yield return null;
        }
    }
    #endregion

    /// <summary>
    /// 名前を保存するメソッド
    /// </summary>
    /// <param name="which">上書きするかどうか</param>
    public void AudioNameSet(bool which)
    {

        DirectoryInfo d = new DirectoryInfo(dir_path);
        FileInfo[] infos = d.GetFiles();
        int filecount = infos.Length;


        if (PlayerNameManager_AR.NameList.Count == 0)
        {
            try
            {
                File.Move(path, Path.Combine(dir_path + "Sample_" + filecount + ".wav"));
            }
            catch (Exception e)
            {
                Debug.Log(e);
                StartCoroutine(Success_File_Save_Panel_Method(false));
                return;
            }
            finally
            {
                StartCoroutine(Success_File_Save_Panel_Method(true));
            }
        }
        else
        {
            string name = "";
            for (int i = 0; i < PlayerNameManager_AR.NameList.Count; i++)
            {
                name += PlayerNameManager_AR.NameList[i];
            }

            if (!File.Exists(Path.Combine(dir_path + name + ".wav")))
            {
                //ファイルが存在しないとき
                try
                {
                    File.Move(path, Path.Combine(dir_path + name + ".wav"));
                }
                catch (Exception e)
                {
                    Debug.Log(e);
                    StartCoroutine(Success_File_Save_Panel_Method(false));
                    return;
                }
                finally
                {
                    StartCoroutine(Success_File_Save_Panel_Method(true));
                }
            }
            else
            {
                if (!which)
                {
                    //ファイルが存在する時
                    File_Exist_Dialog_Panel.SetActive(true);
                    return;
                }
                else
                {
                    var p = Path.Combine(dir_path + name + ".wav");
                    //上書き
                    try
                    {
                        File.Delete(p);
                    }
                    catch (System.Exception e)
                    {
                        Debug.Log(e);
                        StartCoroutine(Success_File_Save_Panel_Method(false));
                        return;
                    }
                    finally
                    {
                        try
                        {
                            File.Move(path, p);
                        }
                        catch (Exception e)
                        {
                            Debug.Log(e);
                            StartCoroutine(Success_File_Save_Panel_Method(false));
                        }
                        finally
                        {
                            StartCoroutine(Success_File_Save_Panel_Method(true));
                        }
                    }
                }
            }
        }

        Debug.Log("File.Delete");
        try
        {
            File.Delete(path);
        }
        catch (IOException e)
        {
            Debug.Log(e);
        }

        rectime = 0f;
        rectime_tmp.text = rectime.ToString("F2") + " s";

        wordpad_obj.SetActive(false);
        mike_record_blockpanel.SetActive(false);
        testplay_button.gameObject.SetActive(false);
        worstfile_button.gameObject.SetActive(false);
        filesave_open_button.gameObject.SetActive(false);
    }

    /// <summary>
    /// ファイルが保存できたか確認するメソッド
    /// </summary>
    /// <param name="which"></param>
    /// <returns></returns>
    IEnumerator Success_File_Save_Panel_Method(bool which)
    {
        var txt = Success_File_Save_Panel.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        var img = Success_File_Save_Panel.GetComponent<UnityEngine.UI.Image>();
        if (which)
        {
            txt.text = "ファイルの作成に成功しました!";
        }
        else
        {
            txt.text = "ファイルの作成に失敗しました...";
        }
        Success_File_Save_Panel.SetActive(true);
        float m_t = 1.5f;
        var anim = new AnimationCurve(new Keyframe(0, 255), new Keyframe(m_t, 0));
        float t = 0;
        while (true)
        {
            t += Time.deltaTime;
            txt.color = new Color(txt.color.r,txt.color.g,txt.color.b,anim.Evaluate(t));
            img.color = new Color(img.color.r, img.color.g, img.color.b, anim.Evaluate(t));
            if (t >= m_t)
                break;
            yield return null;
        }
        Success_File_Save_Panel.SetActive(false);
        if (true)
        {
            //各カードの配列に反映する
            FindObjectOfType<GroupSessionLocal>().ImageListDropDownUpdate();
        }
    }

    public void OpenButton()
    {
        canvas_ar_obj.SetActive(true);
        mike_record_blockpanel.SetActive(false);
        testplay_button.gameObject.SetActive(false);
        worstfile_button.gameObject.SetActive(false);
        filesave_open_button.gameObject.SetActive(false);
        ScrollView_ImageComponent();
    }

    public void BackButton()
    {
        if (rectime != 0f)
        {
            Dispose_Dialog_Panel.SetActive(true);
        }
        else
        {
            StartCoroutine(BackButtonCoroutine());
            canvas_ar_obj.SetActive(false);
        }
    }

    IEnumerator BackButtonCoroutine()
    {
        if (IsRecording)
        {
            yield return StartCoroutine(StopRecordCoroutine());
        }

        DeleteWavFile();
        rectime = 0f;
        rectime_tmp.text = rectime.ToString("F2") + " s";
    }

    public void BackButton2()
    {
        wordpad_obj.SetActive(false);
    }

    #region<<Audioの名前に使用するためのスクロールビュー>>
    public void ScrollView_ImageComponent()
    {
        #if UNITY_WEBGL
        return;
        #endif
        if (!component_content_flag)
        {
            ComponentSample_Panel_obj_list = new List<GameObject>();
            var GSL = FindObjectOfType<GroupSessionLocal>();
            File_Save_Text.text = "保存先: " + dir_path;
            var rt_width = ComponentSample_Panel_obj.GetComponent<RectTransform>().sizeDelta.x;
            int i = 0;
            foreach (var op in GSL.op_data)
            {
                var obj = Instantiate(ComponentSample_Panel_obj);
                obj.transform.SetParent(ComponentSample_Content.transform, false);
                obj.transform.localPosition = new Vector3(obj.transform.localPosition.x + (rt_width * (i % 2)), obj.transform.localPosition.y, obj.transform.localPosition.z);
                obj.GetComponentsInChildren<UnityEngine.UI.Image>()[1].sprite = op.image;
                var txt = obj.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                txt.text = op.text;
                obj.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
                {
                    InputNameText.text = txt.text;
                });
                ComponentSample_Panel_obj_list.Add(obj);
                i++;
            }
            component_content_flag = true;
        }
    }
    #endregion

    #region<マイクとウェブカメラのクラス>

    /// <summary>
    /// マイクのリストを編集するクラス
    /// </summary>
    public class MikeList
    {
        private TMPro.TMP_Dropdown mike_dropdown { get; set; }
        public string select_microphone { get; private set; }

        //コンストラクタ
        public MikeList(TMPro.TMP_Dropdown mike_dropdown)
        {
            this.mike_dropdown = mike_dropdown;
            SerchMikeList();
        }

        public void SerchMikeList()
        {
            #if !UNITY_WEBGL
            mike_dropdown.ClearOptions();
            var mikes = Microphone.devices;
            var mike_list = new List<string>();
            //check can i use mike  
            foreach (var mike in mikes)
            {
                try
                {
                    var check = Microphone.Start(mike, true, 1, Frequency);
                    if (check)
                        mike_list.Add(mike);
                }
                catch(System.Exception e)
                {
                    Debug.Log(e);
                }
                finally
                {
                    Microphone.End(mike);
                }

            }

            //microphone dropdown text color
            if (mike_list.Count == 0)
            {
                mike_list.Add("Not Found Mike");
                mike_dropdown.captionText.color = Color.red;
            }
            else
            {
                mike_dropdown.captionText.color = Color.white;
            }


            mike_dropdown.AddOptions(mike_list);
            #endif
        }

        public void MikeDropDownChange(TMPro.TMP_Dropdown mike_dropdown)
        {
            this.mike_dropdown.value = mike_dropdown.value;
            select_microphone = mike_dropdown.captionText.ToString();
        }
    }

    public class WebCameraAudioPlay
    {
        AudioSource audioSource;

        public WebCameraAudioPlay(AudioSource audioSource)
        {
            this.audioSource = audioSource;
        }

        public void WebCamera_Audio_SerchAndPlay(string device_name)
        {
            #if !UNITY_WEBGL
            audioSource.clip = null;
            audioSource.loop = true;
            var mikes = Microphone.devices;
            var mike_list = mikes.ToList<string>();
            for (int i =0; i<mike_list.Count;i++)
            {
                Debug.Log("devices:: "+mike_list[i]);
                if (mike_list[i].Contains("マイク"))
                {
                    var sp1 = mike_list[i].Split('(');
                    var sp2 = sp1[1].Split(')');
                    var name = sp2[0];
                    if (device_name.Contains(name))
                    {
                        audioSource.clip = Microphone.Start(mike_list[i], true,1, Frequency);
                        audioSource.Play();
                        break;
                    }
                }
            }

            if(audioSource.clip == null)
            {
                Debug.Log("Cannot Find MicroPhone");
            }
            else
            {
                Debug.Log("Find MicroPhone");
            }
            #endif
        }

        public void WebCamera_Audio_Stop()
        {
            audioSource.Stop();
            audioSource.loop = false;
        }
    } 
    #endregion

}
