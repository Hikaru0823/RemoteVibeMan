using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimerSettingManager : MonoBehaviour
{

    private const int MINUTE = 1;
    private const int SECOND = 1;
    private const int F_SECOND = 10;
    private const int MAXMINUTETIME = 10;
    private const int MINMINUTETIME = 0;
    private const int MAXSECONDTIME = 59;
    private const int MINSECONDTIME = 0;

    private const string VIVEMAN_WRITE_8 = "8";

    [SerializeField]
    private CreateDomino createDomino;
    [SerializeField]
    private TMPro.TMP_Text timer_txt;
    [SerializeField]
    private TMPro.TMP_Text mode_txt;
    [SerializeField]
    private Image[] mode_image;
    [SerializeField]
    private Canvas mainCanvas;
    [SerializeField]
    private DominoTimerManager dominoTimerManager;
    [SerializeField]
    private GameObject serialObj;
    [SerializeField]
    private AudioSource selectSE;
    [SerializeField]
    private AudioSource finishSE;
    //[SerializeField]
    //private Image startbutton_image;
    private Color ON_COLOR = new Color(1f, 1f, 1f);
    private Color OFF_COLOR = new Color(0.85f, 0.85f, 0.85f);
    private Color ModeON_COLOR = new Color(1f, 0.7f, 0.25f);
    private Color Button_OFF_COLOR = new Color(0.4f, 0.4f, 0.4f);

    //注視かクリックか
    [SerializeField]
    private GameObject selectmode_obj;
    public static int selectmode_flag;
    public static float dwell_time;
    [SerializeField]
    private Image[] selectmode_image;
    [SerializeField]
    private TMPro.TextMeshProUGUI dwelltime_tmp;
    private const string dwell_ = "dwell_time";
    private const string selectmode_ = "select_mode_enter";

    private int settingTime_int;

    [SerializeField]
    public Image userassistant_raycast_image;

    IEnumerator A;
    IEnumerator B;

    private void Awake()
    {
        selectSE.volume = 0f;
    }

    // Use this for initialization
    void Start()
    {
        //Instantiate(serialObj, Vector3.zero, Quaternion.identity);
        SelectModeButton(BayatGames.SaveGameFree.SaveGame.Load(selectmode_, 2));
        dwell_time = BayatGames.SaveGameFree.SaveGame.Load(dwell_, 2.0f);
        DwellTimeChange(0);
        TimeTextChange();
        CoolTimeDropDown_First();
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
    }
    #region<タイマーの時間を変更するボタンのメソッド>
    public void ClickedMinuteBtn_Up(Image button_image)
    {
        StartCoroutine(StartButtonColor(button_image));

        if (StaticVariableField.MinuteTimer < MAXMINUTETIME)
        {
            StaticVariableField.MinuteTimer += MINUTE;
        }
        else
        {
            StaticVariableField.MinuteTimer = MINMINUTETIME;
        }
        if (StaticVariableField.StartVibeFlag_bool)
        {
            //SerialManager.Write(VIVEMAN_WRITE_8);
            StaticVariableField.StartVibeFlag_bool = false;
        }
        TimeTextChange();
        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");
    }
    public void ClickedMinuteBtn_Down()
    {
        if (StaticVariableField.MinuteTimer > MINMINUTETIME)
        {
            StaticVariableField.MinuteTimer -= MINUTE;
        }
        else
        {
            StaticVariableField.MinuteTimer = MAXMINUTETIME;
        }
        if (StaticVariableField.StartVibeFlag_bool)
        {
            //SerialManager.Write(VIVEMAN_WRITE_8);
            StaticVariableField.StartVibeFlag_bool = false;
        }
        TimeTextChange();
        //SelectSE_Play();
    }
    public void ClickedSecondBtn_Up(Image button_image)
    {
        StartCoroutine(StartButtonColor(button_image));

        if (StaticVariableField.SecondTimer < MAXSECONDTIME)
        {
            StaticVariableField.SecondTimer += SECOND;
        }
        else
        {
            StaticVariableField.SecondTimer = MINSECONDTIME;
        }
        if (StaticVariableField.StartVibeFlag_bool)
        {
            //SerialManager.Write(VIVEMAN_WRITE_8);
            StaticVariableField.StartVibeFlag_bool = false;
        }
        TimeTextChange();
        //SelectSE_Play();
    }
    public void ClickedSecondBtn_Down()
    {
        if (StaticVariableField.SecondTimer > MINSECONDTIME)
        {
            StaticVariableField.SecondTimer -= SECOND;
        }
        else
        {
            StaticVariableField.SecondTimer = MAXSECONDTIME;
        }
        if (StaticVariableField.StartVibeFlag_bool)
        {
            //SerialManager.Write(VIVEMAN_WRITE_8);
            StaticVariableField.StartVibeFlag_bool = false;
        }
        TimeTextChange();
        //SelectSE_Play();
    }
    public void Clicked5SecondBtn_Up(Image button_image)
    {
        StartCoroutine(StartButtonColor(button_image));

        if (StaticVariableField.SecondTimer <= MAXSECONDTIME - 10)
        {
            StaticVariableField.SecondTimer += F_SECOND;
        }
        else if (StaticVariableField.SecondTimer < MAXMINUTETIME)
        {
            StaticVariableField.SecondTimer = MAXSECONDTIME;
            Debug.Log("TimeUpdate.");

        }
        else
        {
            StaticVariableField.SecondTimer = MINSECONDTIME;
        }
        if (StaticVariableField.StartVibeFlag_bool)
        {
            //SerialManager.Write(VIVEMAN_WRITE_8);
            StaticVariableField.StartVibeFlag_bool = false;
        }
        TimeTextChange();
        //SelectSE_Play();
    }
    public void Clicked5SecondBtn_Down()
    {
        if (StaticVariableField.SecondTimer >= MINSECONDTIME + 10)
        {
            StaticVariableField.SecondTimer -= F_SECOND;
        }
        else if (StaticVariableField.SecondTimer > MINSECONDTIME)
        {
            StaticVariableField.SecondTimer = MINSECONDTIME;
            Debug.Log("TimeUpdate.");
        }
        else
        {
            StaticVariableField.SecondTimer = MAXSECONDTIME;
        }
        if (StaticVariableField.StartVibeFlag_bool)
        {
            //SerialManager.Write(VIVEMAN_WRITE_8);
            StaticVariableField.StartVibeFlag_bool = false;
        }
        TimeTextChange();
        //SelectSE_Play();
    }
    #endregion

    public void ClickedResetBtn(Image button_image)
    {
        StartCoroutine(StartButtonColor(button_image));
        StaticVariableField.MinuteTimer = 0;
        StaticVariableField.SecondTimer = 0;
        TimeTextChange();
        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");
    }

    string brank = ":";
    string next = "\n";
    [SerializeField]
    private Image[] timecountbutton_image;
    [SerializeField]
    private Image resetbutton_image;
    [SerializeField]
    private Image startbutton_image;
    [SerializeField]
    private TMPro.TextMeshProUGUI startbutton_tmp;
    public void ClickedStartBtn()
    {

        int timer = (StaticVariableField.MinuteTimer * 60) + (StaticVariableField.SecondTimer);
        Debug.Log("timer: " + timer);
        TimeTextChange();
        if (selectmode_flag == 1)
        {
            //MouseOver

            //startbutton_image.color = ON_COLOR;
            //StartCoroutine(StartButtonColor(startbutton_image));
            if (!StaticVariableField.StartVibeFlag_bool)
            {
                string write = "7" + brank + "2" + next;
                Debug.Log("write" + write);
                #if !UNITY_WEBGL
                SerialManager.Write(write);
                #endif


                StaticVariableField.StartVibeFlag_bool = true;
                startbutton_image.color = ON_COLOR;

                foreach (var img in timecountbutton_image)
                {
                    img.raycastTarget = false;
                }
                resetbutton_image.raycastTarget = false;
                startbutton_tmp.text = "Stop!";

                A = dominoTimerManager.Ratch_WorkImageManage(1.0f, 1.0f);
                StartCoroutine(A);
                //StartCoroutine(dominoTimerManager.Ratch_WorkImageManage(1.0f, 1.0f));

            }
            else
            {
                string write = "7" + brank + "2" + next;
                Debug.Log("write" + write);
                #if !UNITY_WEBGL
                SerialManager.Write(write);
                #endif


                StaticVariableField.StartVibeFlag_bool = false;
                startbutton_image.color = OFF_COLOR;

                foreach (var img in timecountbutton_image)
                {
                    img.raycastTarget = true;
                }
                resetbutton_image.raycastTarget = true;
                userassistant_raycast_image.enabled = false;
                startbutton_tmp.text = "Start!";

                StopCoroutine(A);
                //StartCoroutine(dominoTimerManager.Ratch_WorkImageManage(1.0f, 1.0f));
            }
        }
        else
        {
            if (timer > 0)
            {
                A = StartButtonColor(startbutton_image);
                StartCoroutine(A);
                //StartCoroutine(StartButtonColor(startbutton_image));

                //StartCoroutine(CreateDomino(timer));
                dominoTimerManager.StartDomino(timer);
                //cameraMove.CameraStart();
                //mainCanvas.enabled = false;
                foreach (var img in timecountbutton_image)
                {
                    img.raycastTarget = false;
                }
                resetbutton_image.raycastTarget = false;
                startbutton_image.raycastTarget = false;
                startbutton_tmp.text = "";
            }
            else
            {
                //startbutton_image.color = ON_COLOR;
                //StartCoroutine(StartButtonColor(startbutton_image));
                if (!StaticVariableField.StartVibeFlag_bool)
                {
                    string write = "7" + brank + "2" + next;
                    Debug.Log("write" + write);
                    #if !UNITY_WEBGL
                    SerialManager.Write(write);
                    #endif


                    StaticVariableField.StartVibeFlag_bool = true;
                    startbutton_image.color = ON_COLOR;

                    foreach (var img in timecountbutton_image)
                    {
                        img.raycastTarget = false;
                    }
                    resetbutton_image.raycastTarget = false;
                    startbutton_tmp.text = "Stop";

                    A = dominoTimerManager.Ratch_WorkImageManage(1.0f, 1.0f);
                    StartCoroutine(A);
                    //StartCoroutine(dominoTimerManager.Ratch_WorkImageManage(1.0f, 1.0f));
                }
                else
                {
                    Debug.Log("Start");

                    string write = "7" + brank + "2" + next;
                    Debug.Log("write" + write);
                    #if !UNITY_WEBGL
                    SerialManager.Write(write);
                    #endif


                    StopCoroutine(A);

                    StaticVariableField.StartVibeFlag_bool = false;
                    startbutton_image.color = OFF_COLOR;

                    foreach (var img in timecountbutton_image)
                    {
                        img.raycastTarget = true;
                    }
                    resetbutton_image.raycastTarget = true;
                    userassistant_raycast_image.enabled = false;
                    startbutton_tmp.text = "Start!";
                    
                    //StopAllCoroutines();
                    //StartCoroutine(dominoTimerManager.Ratch_WorkImageManage(1.0f, 1.0f));
                }
            }
        }

        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");
        //処理シーン
        StaticVariableField.PROCESS = 1;
    }

    public IEnumerator ResetTimerText(float wait_sec)
    {
        yield return new WaitForSeconds(wait_sec);
        //TimeTextChange();
        foreach (var img in timecountbutton_image)
        {
            img.raycastTarget = true;
        }
        resetbutton_image.raycastTarget = true;
        startbutton_image.raycastTarget = true;
        userassistant_raycast_image.enabled = false;
        startbutton_tmp.text = "Start!";
        TimeTextChange();
    }

    private IEnumerator CreateDomino(int timer)
    {
        yield return new WaitForSeconds(0.5f);
        createDomino.Create(timer);
    }

    /// <summary>
    /// ボタンの色を変える
    /// </summary>
    /// <param name="startbutton_image">button_image</param>
    /// <returns></returns>
    private IEnumerator StartButtonColor(Image startbutton_image)
    {
        startbutton_image.color = ON_COLOR;
        yield return new WaitForSeconds(0.5f);
        startbutton_image.color = OFF_COLOR;
        startbutton_image.raycastTarget = true;
    }

    public void ClickedBackBtn()
    {
        /*
        if (StaticVariableField.PROCESS == 1)
        {
            //処理シーン
            StaticVariableField.PROCESS = 0;

            mainCanvas.enabled = true;
            foreach (GameObject obj in StaticVariableField.Domino_objList)
            {
                Destroy(obj);
            }
            StaticVariableField.Domino_objList.Clear();
            StaticVariableField.Domino_objList = new List<GameObject>();
            //cameraMove.ResetCameraPos();
            dominoTimerManager.ResetTime();
            if (StaticVariableField.StartVibeFlag_bool)
            {
                //SerialManager.Write(VIVEMAN_WRITE_8);
                StaticVariableField.StartVibeFlag_bool = false;
            }
            SelectSE_Play();
            FinishSE_Stop();
        }
        else
        {
            SelectSE_Play();
            GetComponent<LoadingScene>().LoadTitleScene();
        }
        */
        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");
        GetComponent<LoadingScene>().LoadTitleScene();
    }

    public void ExitButton()
    {
        Application.Quit();
    }

    void TimeTextChange()
    {
        int timer = (StaticVariableField.MinuteTimer * 60) + (StaticVariableField.SecondTimer);
        timer_txt.text = StaticVariableField.MinuteTimer.ToString("00") + ":" + StaticVariableField.SecondTimer.ToString("00");
        Debug.Log("text: " + timer);

        if (timer == 0)
        {
            mode_txt.text = "ラッチ";
            mode_image[0].color = ModeON_COLOR;
            mode_image[1].color = Color.black;
            mode_image[2].color = Color.black;
        }
        else
        {
            mode_txt.text = "タイマー";
            mode_image[0].color = Color.black;
            mode_image[1].color = ModeON_COLOR;
            mode_image[2].color = Color.black;
        }

        if (selectmode_flag == 1)
        {
            mode_txt.text = "マウスオーバー";
            mode_image[0].color = Color.black;
            mode_image[1].color = Color.black;
            mode_image[2].color = ModeON_COLOR;
        }
    }

    void FinishSE_Stop()
    {
        if (finishSE.isPlaying)
        {
            finishSE.Stop();
        }
    }

    #region<ユーザーサポートパネル>
    public void SettingButton(Image button_image)
    {
        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");
        if (cooltime_obj.activeSelf)
        {
            button_image.color = Button_OFF_COLOR;
            //selectmode_obj.SetActive(true);
            //selectmode_obj.SetActive(false);
            cooltime_obj.SetActive(false);
        }
        else
        {
            button_image.color = ON_COLOR;
            //selectmode_obj.SetActive(true);
            cooltime_obj.SetActive(true);
        }

    }

    public void SelectModeButton(int mode)
    {
        //selectSE.PlayOneShot(selectSE.clip);
        //Debug.Log("SystemSE_On");
        switch (mode)
        {
            case 0:
                //注視
                selectmode_image[0].color = ModeON_COLOR;
                selectmode_image[1].color = Button_OFF_COLOR;
                selectmode_image[2].enabled = false;
                selectmode_image[3].color = Button_OFF_COLOR;
                IsMouseOver(false);
                break;
            case 1:
                //マウスオーバー
                selectmode_image[3].color = ModeON_COLOR;
                selectmode_image[0].color = Button_OFF_COLOR;
                selectmode_image[2].enabled = true;
                selectmode_image[1].color = Button_OFF_COLOR;
                IsMouseOver(true);
                break;
            case 2:
                //クリック
                selectmode_image[1].color = ModeON_COLOR;
                selectmode_image[0].color = Button_OFF_COLOR;
                selectmode_image[2].enabled = true;
                selectmode_image[3].color = Button_OFF_COLOR;
                IsMouseOver(false);
                break;
        }
        BayatGames.SaveGameFree.SaveGame.Save(selectmode_, mode);
        selectmode_flag = mode;

        TimeTextChange();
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
    private Image timercountbackground_image;
    [SerializeField]
    private Image resetbackground_image;
    /// <summary>
    /// マウスオーバーをオンにした時に、付随的に変更されるもの
    /// </summary>
    /// <param name="which"></param>
    private void IsMouseOver(bool which)
    {
        if (which)
        {
            foreach (var btn in timecountbutton_image)
            {
                btn.GetComponent<Button>().interactable = false;
            }
            resetbutton_image.raycastTarget = false;
            timercountbackground_image.enabled = true;
            resetbackground_image.enabled = true;
        }
        else
        {
            foreach (var btn in timecountbutton_image)
            {
                btn.GetComponent<Button>().interactable = true;
            }
            //resetbutton_image.raycastTarget = true;
            timercountbackground_image.enabled = false;
            resetbackground_image.enabled = false;
        }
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
    private List<string> st = new List<string>(4) { "0s","1s", "5s", "10s" };
    public float _cooltime{ get; set; }
    public void CoolTimeDropDown_First()
    {
        //最初はfalse
        BayatGames.SaveGameFree.SaveGame.Save(cooltime_flag_string, cooltime_toggle.isOn);

        cooltime_dropdown.ClearOptions();
        foreach(var s in st)
        {
            cooltime_dropdown.options.Add(new TMPro.TMP_Dropdown.OptionData(s));
        }

        cooltime_dropdown.value = BayatGames.SaveGameFree.SaveGame.Load<int>(cooltime_string,0);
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

    #endregion

    /// <summary>
    /// ポートのリセットとボタンのリセットを行う
    /// </summary>
    public void PortReset_Button()
    {
        #if !UNITY_WEBGL
        //ポートリセット
        SerialManager.Instance.PortReset();
        #endif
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
        StaticVariableField.StartVibeFlag_bool = false;
        if (A != null)
            StopCoroutine(A);

        startbutton_image.color = OFF_COLOR;

        foreach (var img in timecountbutton_image)
        {
            img.raycastTarget = true;
        }
        resetbutton_image.raycastTarget = true;
        startbutton_image.raycastTarget = true;
        userassistant_raycast_image.enabled = false;
        startbutton_tmp.text = "Start!";

        dominoTimerManager.ResetCoroutine();
        //StopCoroutine(StartButtonColor(startbutton_image));
        //dominoTimerManager.StartDomino(timer);
        //StopCoroutine(dominoTimerManager.Ratch_WorkImageManage(1.0f, 1.0f));
        //
    }
}
