using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class ButtonMouseOver : MonoBehaviour, IPointerEnterHandler,IPointerExitHandler
{
    private const string selectmode_ = "select_mode_enter";
    private const string dwell_ = "dwell_time";

    private Button _button;
    [SerializeField]
    private string buttonimageshape;
    [SerializeField]
    private Image dwell_image;

    private RectTransform rt;
    //private float max_x, min_x;
    //private float max_y, min_y;
    //private float max_r, min_r;
    public int max_x { get; private set; }
    public int min_x { get; private set; }
    public int max_y { get; private set; }
    public int min_y { get; private set; }
    public int max_r;

    private bool mouse_on;

    private int mode_save;
    private float time;

    //circleのみ-----------------
    private float magnification_x,magnification_y;
    [SerializeField]
    private RectTransform canvasRect;
    [SerializeField]
    private float correction_r = 1f;

    public bool clicked_flag { get; private set; }
    public bool timer_flag { get; set; }
    //---------------------------
    //ちょい厄介な奴(ラッチ起動中でもタイマーも使えるようになれば用済み)
    //private bool coolmethod_flag = false, focus_flag = false; 

    //無効時間動作中の注意書き(ButtonMouseOver.csと同じTMPを管理する)
    [SerializeField]
    private TMPro.TextMeshProUGUI continueinputstate_tmp;
    IEnumerator continueinputstate_cor;

    GroupSessionLocal GSL;
    OnlinePortPanelStates OPPS;
    VibeManStates VMS;
    LocalPortPanel_Manager LPPM;
    Mix_LocalPortPanel_Manager MLPPM;
    OnlinePortPanel_Manager OPPM;

    int card_type;
    int enviroment;

    private void Awake()
    {
        card_type = Check_CardType();
        _button = GetComponent<Button>();
        rt = GetComponent<RectTransform>();
    }

    int Check_CardType()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        enviroment = scene.buildIndex;

        switch (enviroment)
        {
            case 0:
                break;
            case 1:
                //Online
                OPPS = FindObjectOfType<OnlinePortPanelStates>();
                VMS = FindObjectOfType<VibeManStates>();

                OPPM = GetComponent<OnlinePortPanel_Manager>();
                MLPPM = GetComponent<Mix_LocalPortPanel_Manager>();
                if (OPPM != null)
                    return 2;
                else
                    return 1;
                break;
            case 2:
                //Racth & Timer
                return 3;
                break;
            case 3:
                //Local
                GSL = FindObjectOfType<GroupSessionLocal>();

                LPPM = GetComponent<LocalPortPanel_Manager>();
                MLPPM = GetComponent<Mix_LocalPortPanel_Manager>();
                if (LPPM != null)
                    return 0;
                else
                    return 1;
        }

        return 0;
    }

    int Check_CardWorkState()
    {
        switch(card_type)
        {
            case 0:
                switch (LPPM.work_select_prop)
                {
                    case 4:
                        //ジュークボックス
                        return 1;
                    default:
                        return LPPM.work_select_prop;
                }
            case 1:
                switch (MLPPM.work_dropdown.value)
                {
                    case 0:
                        //ラッチ
                        return 1;
                    case 1:
                        //点滅
                        return 2;
                    case 2:
                        //ロールオーバー
                        return 3;
                    case 3:
                        //ジュークボックス
                        return 1;
                    default:
                        return 0;
                }
                break;
            case 2:
                return OPPM.work_select_prop;
            case 3:
                return 1;
            default:
                return LPPM.work_select_prop;
        }
    }

    private void Start()
    {
        mouse_on = false;
        clicked_flag = false;
        timer_flag = false;
        time = 0f;
        //ScaleChanging();

        //_button.onClick.AddListener(OnButtonClickStateMouseOver);
        _button.onClick.AddListener(CoolTimeButton);
        mode_save = BayatGames.SaveGameFree.SaveGame.Load<int>(selectmode_);
    }

    private void Update()
    {
        if (mouse_on)
        {

            var mouse_pos = Input.mousePosition;
            

            if (gazedata_flag)
            {
                MyGazeData_Calc(mouse_pos);
            }

            //クリック
            if (Input.GetMouseButtonDown(0))
            {
                if(enviroment == 3)
                {
                    if (GSL.panelsetting_flag)
                        return;
                }

                if (enviroment == 1)
                {
                    if (OPPS.panelsetting_flag)
                        return;
                }

                //無効中の表記の表示関係
                if (!_button.interactable /*clicked_flag*/ /*!_button.GetComponentInChildren<Image>().raycastTarget*/)
                {
                    /*
                    //受信側の場合
                    if (PhotonNetwork.connected)
                    {
                        try
                        {
                            if (GetComponent<OnlinePortPanel_Manager>().online_state_receve_flag)
                            {
                                return;
                            }
                        }
                        catch (System.Exception e)
                        {
                            if (GetComponent<Mix_LocalPortPanel_Manager>().online_state_receve_flag)
                            {
                                return;
                            }
                        }
                    }
                    */

                    //無効時間動作中の注意書き(ButtonMouseOver.csと同じTMPを管理する)
                    //連続再生なしの場合
                    if (!BayatGames.SaveGameFree.SaveGame.Load<bool>(cooltime_flag_string, false))
                    {
                        if (continueinputstate_cor != null)
                        {
                            StopCoroutine(continueinputstate_cor);
                            continueinputstate_cor = null;
                        }
                        continueinputstate_cor = ContinueInputState();
                        StartCoroutine(continueinputstate_cor);
                    }
                }

            }

            //注視モード
            if (mode_save == 0)
            {
                if(enviroment == 3)
                {
                    if (GSL.panelsetting_flag)
                        return;
                }
                if (enviroment == 1)
                {
                    if (OPPS.panelsetting_flag)
                        return;
                }

                //ロールオーバーの時は使わない
                if (Check_CardWorkState() != 3)
                {
                    float dwell = BayatGames.SaveGameFree.SaveGame.Load<float>(dwell_, 2.0f);
                    time += Time.deltaTime;
                    dwell_image.fillAmount = time / dwell;
                    if (time >= dwell)
                    {
                        //無効中の表記の表示関係
                        if (!_button.interactable)
                        {
                            /*
                            //受信側の場合
                            if (PhotonNetwork.connected)
                            {
                                try
                                {
                                    if (GetComponent<OnlinePortPanel_Manager>().online_state_receve_flag)
                                    {
                                        return;
                                    }
                                }
                                catch (System.Exception e)
                                {
                                    if (GetComponent<Mix_LocalPortPanel_Manager>().online_state_receve_flag)
                                    {
                                        return;
                                    }
                                }
                            }
                            */

                            //無効時間動作中の注意書き(ButtonMouseOver.csと同じTMPを管理する)
                            //連続再生なしの場合
                            if (!BayatGames.SaveGameFree.SaveGame.Load<bool>(cooltime_flag_string, false))
                            {
                                if (continueinputstate_cor != null)
                                {
                                    StopCoroutine(continueinputstate_cor);
                                    continueinputstate_cor = null;
                                }
                                continueinputstate_cor = ContinueInputState();
                                StartCoroutine(continueinputstate_cor);
                            }
                        }
                        else
                        {
                            _button.onClick.Invoke();
                        }
                        time = 0f;
                        dwell_image.fillAmount = 0f;
                    }
                }
            }

        }
        else
        {
            //タイマー終了待ち
            if (timer_flag)
            {
                timer_flag = false;
                if (!_button.interactable)
                    _button.interactable = true;
            }
        }
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Card_Enter");

        mode_save = BayatGames.SaveGameFree.SaveGame.Load<int>(selectmode_);
        mouse_on = true;

        if (enviroment == 3)
        {
            if (GroupSessionLocal.GroupSeccionLocal_TimerFlag)
            {
                mouse_on = false;
                return;
            }

            if (GSL.panelsetting_flag)
            {
                mouse_on = false;
                return;
            }
        }

        if (enviroment == 1)
        {
            if (VibeManStates.VibeManSceneOnline_TimerFlag)
            {
                mouse_on = false;
                return;
            }

            if (OPPS.panelsetting_flag)
            {
                mouse_on = false;
                return;
            }
        }


        if (mode_save == 0)
        {
            //注視モード
            //if (!GSL.panelsetting_flag)
            //enter_flag = true;
            time = 0f;
            dwell_image.fillAmount = 0f;
        }

        //タイマー系
        if (Check_CardWorkState() > 3)
        {
            if (enviroment == 3)
            {
                if (GSL.RatchButtonIS_Playing)
                {
                    mouse_on = false;
                    return;
                }
            }


            if (enviroment == 1)
            {
                if (VMS.RatchButtonIS_Playing)
                {
                    mouse_on = false;
                    return;
                }
            }

            if (!_button.interactable)
                return;
        }

        //ワンショット
        if (Check_CardWorkState() == 0)
        {
            if (enviroment == 3)
            {
                if (GSL.RatchButtonIS_Playing)
                {
                    mouse_on = false;
                    return;
                }
            }

            if (enviroment == 1)
            {
                if (VMS.RatchButtonIS_Playing)
                {
                    mouse_on = false;
                    return;
                }
            }

            if (!_button.interactable)
                return;
        }

        //ロールオーバー
        if (Check_CardWorkState() == 3)
        {
            _button.onClick.Invoke();
            return;
        }

        //マウスオーバー
        if (mode_save == 1)
        {
            _button.onClick.Invoke();
            return;
        }
        //ほかの選択方法


    }
    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Card_Exit");

        mouse_on = false;
        clicked_flag = false;

        //注視モード
        if (mode_save == 0)
        {
            time = 0f;
            dwell_image.fillAmount = 0f;
        }

        if (enviroment == 3)
        {
            if (GroupSessionLocal.GroupSeccionLocal_TimerFlag)
                return;
            if (GSL.panelsetting_flag)
                return;
        }

        if (enviroment == 1)
        {
            if (VibeManStates.VibeManSceneOnline_TimerFlag)
                return;
            if (OPPS.panelsetting_flag)
                return;
        }

        //タイマー系
        if (Check_CardWorkState() > 3)
        {
            return;
        }

        //ロールオーバー
        if (Check_CardWorkState() == 3)
        {
            StartCoroutine(Test());
            return;
        }
        _button.interactable = true;
    }

    IEnumerator Test()
    {
        yield return null;
        _button.onClick.Invoke();
    }

    /// <summary>
    /// ボタンが押下されたことを知らせるコールバック（ボタンに追加)
    /// </summary>
    public void OnButtonClickStateMouseOver()
    {
        //マウスオーバーの時だけ
        if (BayatGames.SaveGameFree.SaveGame.Load<int>(selectmode_) == 1)
        {
            mouse_on = !mouse_on;
        }

        Debug.Log("MouseOver");
    }

    /// <summary>
    /// ボタンのスケールが変わったとき
    /// </summary>
    public void ScaleChanging()
    {

        switch (buttonimageshape)
        {
            case "circle":
                magnification_x = canvasRect.sizeDelta.x / Screen.width;
                magnification_y = canvasRect.sizeDelta.y / Screen.height;
                //max_r = (int)Mathf.Pow(((rt.gameObject.transform.position.x + (((rt.sizeDelta.x * rt.gameObject.transform.lossyScale.x) - 0f) / 2)) / 2), 2);
                max_r = (int)(Mathf.Pow(0 - (rt.sizeDelta.x * rt.gameObject.transform.lossyScale.x / 2f), 2) * correction_r);
                break;
            case "rect":
                //max_x = rt.gameObject.transform.position.x + ((rt.sizeDelta.x - 0f) / 2);
                //max_y = rt.gameObject.transform.position.y + ((rt.sizeDelta.y - 0f) / 2);
                max_x = (int)(rt.gameObject.transform.position.x + ((rt.sizeDelta.x * rt.gameObject.transform.lossyScale.x - 0f) / 2));
                max_y = (int)(rt.gameObject.transform.position.y + ((rt.sizeDelta.y * rt.gameObject.transform.lossyScale.y - 0f) / 2));
                min_x = (int)(rt.gameObject.transform.position.x - ((rt.sizeDelta.x * rt.gameObject.transform.lossyScale.x - 0f) / 2));
                min_y = (int)(rt.gameObject.transform.position.y - ((rt.sizeDelta.y * rt.gameObject.transform.lossyScale.y - 0f) / 2));
                break;
        }

        Debug.Log("max_r " + max_r);
        //Debug.Log("min_r " + min_r);
        Debug.Log("max_x " + max_x);
        Debug.Log("min_x " + min_x);
        Debug.Log("max_y " + max_y);
        Debug.Log("min_y " + min_y);
    }

    private const string cooltime_flag_string = "coolime_flag";
    private const string cooltime_time_string = "cooltime_time";
    /// <summary>
    /// ボタンにアドリスナーするやつ
    /// </summary>
    public void CoolTimeButton()
    {
        if (enviroment == 3)
        {
            if (GSL.panelsetting_flag)
                return;
        }
        if (enviroment == 1)
        {
            if (OPPS.panelsetting_flag)
                return;
        }

        _button.interactable = false;
        clicked_flag = true;
        
        //ロールオーバー
        if (Check_CardWorkState() == 3)
        {
            //_button.interactable = true;
            return;
        }

        //タイマー系
        if(Check_CardWorkState() > 3)
        {
            return;
        }
        
        //ロールオーバーと
        //マウスオーバー以外の時だけ
        if (BayatGames.SaveGameFree.SaveGame.Load<int>(selectmode_) != 1)
        {
            StartCoroutine(CoolTimerManagement());
        }
    }
    /// <summary>
    /// 無効時間のやつ
    /// </summary>
    /// <returns></returns>
    IEnumerator CoolTimerManagement()
    {
        /*_button.GetComponentInChildren<Image>().raycastTarget = false;*/

        //連続再生ありの場合
        if (BayatGames.SaveGameFree.SaveGame.Load<bool>(cooltime_flag_string, false))
        {
            //coolmethod_flag = true;
            yield return new WaitForSeconds(BayatGames.SaveGameFree.SaveGame.Load<float>(cooltime_time_string, 0f));
            //yield return null;
            CoolTimer_ButtonRayCastOn();
            //coolmethod_flag = false;
        }

        //Debug.Log("cooltime:" + BayatGames.SaveGameFree.SaveGame.Load<bool>(cooltime_flag_string, false));
    }
    /// <summary>
    /// 無効時間レイキャストの設定
    /// </summary>
    private void CoolTimer_ButtonRayCastOn()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        int num = scene.buildIndex;
        //UnityEngine.Debug.Log("SceneManager.ActiveScene " + num.ToString());

        /*
        switch (num)
        {
            case 0:
                //titlescene
                break;
            case 1:
                //vibemanstate
                if (!VibeManStates.VibeManSceneOnline_TimerFlag)
                {
                    _button.GetComponentInChildren<Image>().raycastTarget = true;
                }
                break;
            case 2:
                //ratchandtimerscene
                if (!DominoTimerManager.RachAndTimer_Local_VibeWorkFlag)
                {
                    _button.GetComponent<Image>().raycastTarget = true;
                }
                break;
            case 3:
                //groupsessionscene
                if (!PhotonNetwork.connected)
                {
                    if (!GroupSessionLocal.GroupSeccionLocal_TimerFlag)
                    {
                        //_button.GetComponent<Image>().raycastTarget = true;
                        _button.GetComponentInChildren<Image>().raycastTarget = true;
                    }
                }
                else
                    Debug.Log("");
                break;
        }
        */

        clicked_flag = false;
        _button.interactable = true;

    }

    #region<視線PXと時間の計測>

    bool gazedata_flag = false;
    float gaze_time; //{ get; private set; }
    float gaze_px; //{ get; private set; }
    Vector2 gaze_pos_old;

    /// <summary>
    /// 初期か
    /// </summary>
    public void MyGazeData_First()
    {
        gazedata_flag = true;
        gaze_time = 0f;
        gaze_px = 0f;
        gaze_pos_old.x = -100f;
        gaze_pos_old.y = -100f;
    }
    /// <summary>
    /// データの渡し
    /// </summary>
    /// <returns></returns>
    public Vector2 MyGazeData_Stop(int num)
    {
        gazedata_flag = false;
        var px_time = new Vector2(gaze_px, gaze_time);
        switch (num)
        {
            case 1:
                GetComponent<OnlinePortPanel_Manager>().MyGazeData_Stop(px_time);
                break;
            case 3:
                try
                {
                    GetComponent<LocalPortPanel_Manager>().MyGazeData_Stop(px_time);
                }
                catch (System.NullReferenceException e)
                {
                    Debug.Log(e);
                    GetComponent<Mix_LocalPortPanel_Manager>().MyGazeData_Stop(px_time);
                }
                break;
        }
        return px_time;
    }
    /// <summary>
    /// データの渡し
    /// </summary>
    /// <returns></returns>
    public void MyGazeData_Reset(int num)
    {
        switch (num)
        {
            case 1:
                GetComponent<OnlinePortPanel_Manager>().MyGazeData_Reset();
                break;
            case 3:
                try
                {
                    GetComponent<LocalPortPanel_Manager>().MyGazeData_Reset();
                }
                catch (System.NullReferenceException e)
                {
                    Debug.Log(e);
                    GetComponent<Mix_LocalPortPanel_Manager>().MyGazeData_Reset();
                }
                break;
        }
    }
    /// <summary>
    /// 計算
    /// </summary>
    /// <param name="mouse_pos"></param>
    private void MyGazeData_Calc(Vector2 mouse_pos)
    {
        gaze_time += Time.deltaTime;
        if (gaze_pos_old.x < 0f)
        {
            gaze_pos_old = mouse_pos;
        }
        else
        {
            float px = Mathf.Sqrt(Mathf.Pow(mouse_pos.x - gaze_pos_old.x, 2) + Mathf.Pow(mouse_pos.y - gaze_pos_old.y, 2));
            gaze_px += px;
            gaze_pos_old = mouse_pos;
        }
    }
    #endregion

    #region<<無効時間動作中の注意書き>>
    IEnumerator ContinueInputState()
    {
        if(continueinputstate_tmp != null)
        {
            continueinputstate_tmp.text = "連続入力無効中";

            float m_t = 1.5f;
            float time = 0f;
            var anim = new AnimationCurve(new Keyframe(0, 180), new Keyframe(m_t, 0));
            while (true)
            {
                time += Time.deltaTime;
                continueinputstate_tmp.color = new Color(continueinputstate_tmp.color.r, continueinputstate_tmp.color.g, continueinputstate_tmp.color.b, anim.Evaluate(time));
                if (time >= m_t)
                {
                    break;
                }
                yield return null;
            }
            continueinputstate_tmp.text = "";
        }
    }
    #endregion
}
