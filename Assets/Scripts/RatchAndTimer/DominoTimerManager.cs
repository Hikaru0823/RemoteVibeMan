using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DominoTimerManager : MonoBehaviour
{
    [SerializeField]
    private TMPro.TMP_Text timer_txt;
    [SerializeField]
    private AudioSource countDownSE;
    [SerializeField]
    private AudioSource finishSE;

    private float time;
    private float debugTime;
    private float ratchTime;
    private float nowTime;
    private int shotSECounter;
    private bool timeCount_bool;

    private const string VIVEMAN_WRITE_8 = "8";

    [SerializeField]
    private Image buttonwork_image;
    [SerializeField]
    private Image button_image;

    // Use this for initialization
    void Start()
    {
        SerialStateManager.Instance.SetPosition(new Vector2(-13, -150), new Vector2(1, 1), new Vector2(1, 1));
        time = 0.1f;
        debugTime = time; 
        timeCount_bool = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (timeCount_bool)
        {
            TimeCount();
        }
    }

    void TimeCount()
    {
        time += Time.deltaTime;
        nowTime = ratchTime - time;
        int minute = (int)(nowTime) / 60;
        int second = (int)Mathf.Ceil((nowTime) % 60);
        if (second == 60)
        {
            minute += 1;
            second = 0;
        }

        timer_txt.text = minute.ToString("00") + ":" + second.ToString("00");
        if (nowTime <= 0)
        {
            nowTime = 0;
            time = 0;
            timeCount_bool = false;
            timer_txt.text = "00:00";
            PlayFinishSE();
        }
        else
        {
            if (shotSECounter != second)
            {
                PlayCountSE();
                shotSECounter = second;
            }
        }
    }

    public void HitChangeColorDomino()
    {
        Debug.Log("Time : " + time.ToString());
    }
    public void EndDomino()
    {
        //cameraMove.CameraStop();
    }

    string brank = ":";
    string next = "\n";
    public void StartDomino(int settingTime)
    {
        timeCount_bool = true;
        ratchTime = settingTime;
        shotSECounter = (int)Mathf.Ceil((ratchTime) % 60);
        Debug.Log("RatchTime : " + ratchTime.ToString());
        if(!StaticVariableField.StartVibeFlag_bool)
        {
            StaticVariableField.StartVibeFlag_bool = true;
            Debug.Log("SerialPort_SendMessege_StartAction");

            if(ratchTime == 0)
            {
                /*
                //ドミノ開始時にバイブマンに送る信号
                string write = "7" + brank + "2" + next;
                SerialManager.Write(write);
                */
            }
            else
            {
                #if !UNITY_WEBGL
                string writes = VIVEMAN_WRITE_8 + brank + "2" + brank + (ratchTime * 1000).ToString() + next;
                Debug.Log("write" + writes);
                SerialManager.Write(writes);
                StartCoroutine(VIbe_WorkImageManage(1.0f, ratchTime));
               #endif
            }
        }


    }

    public void ResetTime()
    {
        time = 0.1f;
        timeCount_bool = false;
    }

    public void PlayCountSE()
    {
        countDownSE.Play();
    }

    public void PlayFinishSE()
    {
        finishSE.Play();
        if(StaticVariableField.StartVibeFlag_bool)
        {
            Debug.Log("SerialPort_SendMessege_EndAction");
            //ドミノ終了時にバイブマンに送る信号
            //SerialManager.Write(VIVEMAN_WRITE_8);
            /*
            if (ratchTime == 0)
            {
                //ドミノ開始時にバイブマンに送る信号
                string write = "7" + brank + "2" + next;
                SerialManager.Write(write);
            }
            */
            StaticVariableField.StartVibeFlag_bool = false;
        }
        //デフォルトのタイマー時間へ戻す
        StartCoroutine(FindObjectOfType<TimerSettingManager>().ResetTimerText(finishSE.clip.length));
    }


    private IEnumerator RachOn_So_Wait_cor;
    public bool rach_on_flag { private get; set; } = false;
    public IEnumerator Ratch_WorkImageManage(float per_time, float pur_time)
    {
        Debug.Log("rach_on_flag:" + rach_on_flag);
        Debug.Log("ComeOn");

        FindObjectOfType<TimerSettingManager>().userassistant_raycast_image.enabled = true;
        rach_on_flag = true;
        RachOn_So_Wait_cor = WorkImage2(per_time);
        while (true)
        {
            RachOn_So_Wait_cor = WorkImage2(per_time);
            yield return StartCoroutine(RachOn_So_Wait_cor);
        }
        /*
        if (!rach_on_flag)
        {
            Debug.Log("ComeOn");

            FindObjectOfType<TimerSettingManager>().userassistant_raycast_image.enabled = true;
            rach_on_flag = true;
            RachOn_So_Wait_cor = WorkImage2(per_time);
            while (rach_on_flag)
            {
                if (!rach_on_flag)
                    break;
                RachOn_So_Wait_cor = WorkImage2(per_time);
                yield return StartCoroutine(RachOn_So_Wait_cor);
            }
        }
        else
        {
            Debug.Log("ComeNo");

            rach_on_flag = false;
            FindObjectOfType<TimerSettingManager>().userassistant_raycast_image.enabled = false;
        }
        */
    }

    public static bool RachAndTimer_Local_VibeWorkFlag=false;
    //無効時間的な
    public IEnumerator VIbe_WorkImageManage(float per_time, float pur_time)
    {
        FindObjectOfType<TimerSettingManager>().userassistant_raycast_image.enabled = true;
        RachAndTimer_Local_VibeWorkFlag = true;
        //IEnumerator cor = null;
        int roop = (int)(pur_time / per_time);
        for (int i = 0; i < roop; i++)
        {
            if (RachOn_So_Wait_cor != null)
            {
                StopCoroutine(RachOn_So_Wait_cor);
            }
            if (!RachAndTimer_Local_VibeWorkFlag)
            {
                break;
            }
            RachOn_So_Wait_cor = WorkImage2(per_time);
            StartCoroutine(RachOn_So_Wait_cor);
            yield return new WaitForSeconds(per_time);
           //StopCoroutine(cor);
        }
        RachAndTimer_Local_VibeWorkFlag = false;
        FindObjectOfType<TimerSettingManager>().userassistant_raycast_image.enabled = false;
    }

    IEnumerator WorkImage(float per_time)
    {
        float maxtime_half = per_time / 2;
        float set_time = 0f;
        float time = 0f;
        while (true)
        {
            time += Time.deltaTime;
            set_time += Time.deltaTime;
            if (time <= maxtime_half)
            {
                if (!buttonwork_image.fillClockwise)
                {
                    buttonwork_image.fillClockwise = true;
                }
                buttonwork_image.fillAmount = time / maxtime_half;
            }
            else
            {
                if (buttonwork_image.fillClockwise)
                {
                    buttonwork_image.fillClockwise = false;
                }
                buttonwork_image.fillAmount = 1f - ((time - maxtime_half) / maxtime_half);

                if (time >= per_time)
                {
                    time = 0f;
                    break;
                }
            }
            yield return null;
        }
    }

    IEnumerator WorkImage2(float per_time)
    {
        Color color_high = Color.red;
        Color color_low = new Color(0.4f,0.4f,0.4f);
        //Color color_low = Color.white;

        AnimationCurve a_r = new AnimationCurve(new Keyframe(0f, color_high.r), new Keyframe(per_time, color_low.r));
        AnimationCurve a_g = new AnimationCurve(new Keyframe(0f, color_high.g), new Keyframe(per_time, color_low.g));
        AnimationCurve a_b = new AnimationCurve(new Keyframe(0f, color_high.b), new Keyframe(per_time, color_low.b));
        float time = 0f;

        while (true)
        {
            time += Time.deltaTime;
            button_image.color = new Color(a_r.Evaluate(time), a_g.Evaluate(time), a_b.Evaluate(time));
            if (time >= per_time)
            {
                time = 0f;
                button_image.color = new Color(a_r.Evaluate(time), a_g.Evaluate(time), a_b.Evaluate(time));
                break;
            }
            yield return null;
        }
    }


    public void ResetCoroutine()
    {
        rach_on_flag = false;
        RachAndTimer_Local_VibeWorkFlag = false;
        try
        {
            if (RachOn_So_Wait_cor != null)
            {
                StopCoroutine(RachOn_So_Wait_cor);
            }
            //StopAllCoroutines();
        }
        catch(System.Exception e)
        {
            Debug.Log(e);
        }
        finally
        {

            Start();
            if((StaticVariableField.MinuteTimer * 60) + (StaticVariableField.SecondTimer) > 0){
                nowTime = ratchTime;
                int minute = (int)(nowTime) / 60;
                int second = (int)Mathf.Ceil((nowTime) % 60);
                timer_txt.text = minute.ToString("00") + ":" + second.ToString("00");
            }

        }
    }
}
