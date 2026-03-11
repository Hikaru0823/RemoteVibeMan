using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GazeManager : MonoBehaviour
{
    GazeView GV;

    [SerializeField]
    private Sprite[] gazecontrol_sprites;
    [SerializeField]
    private UnityEngine.UI.Image gazecontrol_image;
    public static int gazecontrol_process;

    float timer;
    IEnumerator timercount_coroutine;
    [SerializeField]
    TMPro.TextMeshProUGUI timer_text;
    [SerializeField]
    GameObject countdownpanel_obj;

    private void Start()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        int num = scene.buildIndex;
        //UnityEngine.Debug.Log("SceneManager.ActiveScene " + num.ToString());

        switch (num)
        {
            case 0:
                //titlescene
                gazecontrol_image.GetComponentInParent<GameObject>().SetActive(false);
                break;
            case 1:
                //vibemanstate
                break;
            case 2:
                //ratchandtimerscene
                gazecontrol_image.GetComponentInParent<GameObject>().SetActive(false);
                break;
            case 3:
                //groupsessionscene
                if (PhotonNetwork.connected)
                {
                    gazecontrol_image.GetComponentInParent<GameObject>().SetActive(false);
                }
                break;
        }

        GV = FindObjectOfType<GazeView>();
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            GazeControlButton(false);
        }
    }

    /// <summary>
    /// ボタン制御
    /// </summary>
    public void GazeControlButton()
    {
        switch (gazecontrol_process)
        {
            case 0:
                //再生
                StartCoroutine(PanelGazeData_Start());
                //GV.StartMethod();
                gazecontrol_process = 1;
                break;
            case 1:
                //停止
                PanelGazeData_Stop(true);
                //GV.HeatMapCrateing();
                gazecontrol_process = 2;
                break;
            case 2:
                //消去
                PanelGazeData_Reset();
                //GV.ResetMethod();
                gazecontrol_process = 0;
                break;
        }
        gazecontrol_image.sprite = gazecontrol_sprites[gazecontrol_process];
    }

    /// <summary>
    /// ショートカット制御
    /// </summary>
    /// <param name="which"></param>
    public void GazeControlButton(bool which)
    {
        switch (gazecontrol_process)
        {
            case 0:
                //再生
                StartCoroutine(PanelGazeData_Start());
                //GV.StartMethod();
                gazecontrol_process = 1;
                break;
            case 1:
                //停止
                PanelGazeData_Stop(which);
                //GV.HeatMapCrateing();
                gazecontrol_process = 2;
                break;
            case 2:
                //消去
                PanelGazeData_Reset();
                //GV.ResetMethod();
                gazecontrol_process = 0;
                break;
        }
        gazecontrol_image.sprite = gazecontrol_sprites[gazecontrol_process];
    }

    /// <summary>
    /// カードごとのPXと時間の計測を開始する（初期化）
    /// </summary>
    private IEnumerator PanelGazeData_Start()
    {
        yield return StartCoroutine(CountDown_Coroutine(3.0f));

        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        int num = scene.buildIndex;
        //UnityEngine.Debug.Log("SceneManager.ActiveScene " + num.ToString());

        switch (num)
        {
            case 0:
                //titlescene
                break;
            case 1:
                //vibemanstate
                var p_obj = FindObjectOfType<OnlinePortPanelStates>().panel_objs;
                foreach (var obj in p_obj)
                {
                    obj.GetComponent<ButtonMouseOver>().MyGazeData_First();
                }
                break;
            case 2:
                //ratchandtimerscene
                break;
            case 3:
                //groupsessionscene
                if (!PhotonNetwork.connected)
                {
                    var p_obj_ = FindObjectOfType<GroupSessionLocal>().panel_objs;
                    foreach(var obj in p_obj_)
                    {
                        obj.GetComponent<ButtonMouseOver>().MyGazeData_First();
                    }
                }
                break;
        }
        
        GV.StartMethod();
        timercount_coroutine = TimerCount();
        StartCoroutine(timercount_coroutine);

    }

    public List<Vector2> px_time_list { get; set; }
    /// <summary>
    /// カードごとのPXと時間の計測を終了する
    /// </summary>
    private void PanelGazeData_Stop(bool which)
    {

        px_time_list = new List<Vector2>();
        
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        int num = scene.buildIndex;
        //UnityEngine.Debug.Log("SceneManager.ActiveScene " + num.ToString());

        switch (num)
        {
            case 0:
                //titlescene
                break;
            case 1:
                //vibemanstate
                var p_obj = FindObjectOfType<OnlinePortPanelStates>().panel_objs;
                foreach (var obj in p_obj)
                {
                    px_time_list.Add(obj.GetComponent<ButtonMouseOver>().MyGazeData_Stop(num));
                }
                break;
            case 2:
                //ratchandtimerscene
                break;
            case 3:
                //groupsessionscene
                if (!PhotonNetwork.connected)
                {
                    var p_obj_ = FindObjectOfType<GroupSessionLocal>().panel_objs;
                    foreach (var obj in p_obj_)
                    {
                        px_time_list.Add(obj.GetComponent<ButtonMouseOver>().MyGazeData_Stop(num));
                    }
                }
                break;
        }

        GV.HeatMapCrateing(which);
        StopCoroutine(timercount_coroutine);
    }

    /// <summary>
    /// カードごとのPXと時間の表示をリセットする
    /// </summary>
    private void PanelGazeData_Reset()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        int num = scene.buildIndex;
        //UnityEngine.Debug.Log("SceneManager.ActiveScene " + num.ToString());

        switch (num)
        {
            case 0:
                //titlescene
                break;
            case 1:
                //vibemanstate
                var p_obj = FindObjectOfType<OnlinePortPanelStates>().panel_objs;
                foreach (var obj in p_obj)
                {
                    obj.GetComponent<ButtonMouseOver>().MyGazeData_Reset(num);
                }
                break;
            case 2:
                //ratchandtimerscene
                break;
            case 3:
                //groupsessionscene
                if (!PhotonNetwork.connected)
                {
                    var p_obj_ = FindObjectOfType<GroupSessionLocal>().panel_objs;
                    foreach (var obj in p_obj_)
                    {
                        obj.GetComponent<ButtonMouseOver>().MyGazeData_Reset(num);
                    }
                }
                break;
        }

        GV.ResetMethod();
        timer_text.text = 0.ToString("F0") + "s";
    }


    IEnumerator TimerCount()
    {
        timer = 0f;
        while (true)
        {
            timer += Time.deltaTime;
            timer_text.text = timer.ToString("F0") + "s";
            yield return new WaitForEndOfFrame();
        }
    }

    IEnumerator CountDown_Coroutine(float count_time)
    {
        if(!countdownpanel_obj.activeSelf)
            countdownpanel_obj.SetActive(true);

        var text = countdownpanel_obj.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        float timer = count_time;
        while (true)
        {
            timer -= Time.deltaTime;
            text.text = timer.ToString("F0");
            if (timer <= 0f)
                break;
            yield return null;
        }

        if (countdownpanel_obj.activeSelf)
            countdownpanel_obj.SetActive(false);
    }

}
