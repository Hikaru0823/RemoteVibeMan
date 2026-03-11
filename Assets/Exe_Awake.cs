using UnityEngine;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Text;
using System.Threading;

public class Exe_Awake : MonoBehaviour
{

    public static Process cmdprocess { get; private set; }
    ProcessStartInfo samp;
    private GameObject awaker;
    private static bool X_Push = false;

    private string s;

    public Texture2D CursorImage;
    private Vector2 hotspot;

    private static GameObject exe_awake;

    private Image eye_image;
    private Button eye_button;

    public static bool process_flag = false;

    [SerializeField]
    TMPro.TextMeshProUGUI tmp;
    [SerializeField]
    TMPro.TextMeshProUGUI tmp_1;
    [SerializeField]
    TMPro.TextMeshProUGUI gazedevice_tmp;

    SynchronizationContext main_thread;

    private void ChangedActiveScene(Scene current, Scene next)
    {
        string currentName = current.name;

        if (currentName == null)
        {
            // Scene1 has been removed
            currentName = "Replaced";
        }

        UnityEngine.Debug.Log("Scenes: " + currentName + ", " + next.name);
        SerchEyeMoTButtonImage();

    }

    /// <summary>
    ///     シーン内のImageを確保する
    /// </summary>
    private void SerchEyeMoTButtonImage()
    {
        var obj = GameObject.FindGameObjectWithTag("exe_awake");
        eye_image = obj.GetComponent<Image>();
        eye_button = obj.GetComponent<Button>();
        //ボタンのコンポーネントにメソッドを定義
        eye_button.onClick.AddListener(() =>
        {
            ClickedGazeBtn();
        });

        if (X_Push)
        {
            eye_image.color = new Color(1f, 1f, 1f, 1.0f);
            //X_Push = true;
        }
        else
        {
            eye_image.color = new Color(0.3f, 0.3f, 0.3f, 1.0f);
            //X_Push = false;
        }
    }

    // Use this for initialization
    void Awake()
    {
        GetUnityWindowHandle();

        if(exe_awake == null)
        {
            if (!process_flag)
            {
                //メインスレッドの確保
                main_thread = SynchronizationContext.Current;
                Old_Process_Start();
                process_flag = true;
                exe_awake = gameObject;
                DontDestroyOnLoad(gameObject);
                //SceneEvent
                SceneManager.activeSceneChanged += ChangedActiveScene;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    IEnumerator Gaze_DeviceNameCheck()
    {
        yield return new WaitForSeconds(0.5f);
        cmdprocess.StandardInput.WriteLine("EyeTracker_Use");


        while (true)
        {
            if (gazedevice_tmp == null)
                break;

            yield return new WaitForSeconds(0.5f);
            cmdprocess.StandardInput.WriteLine("EyeTracker_Use");
            //UnityEngine.Debug.Log("Input");
            if (gazedevice_tmp.text != "EyeTracker:")
                break;
        }
    }

    private void LateUpdate()
    {
        //tmp.text = process_name;
    }

    void Old_Process_Start()
    {
        cmd_process_change = false;
        UnityEngine.Debug.Log("Process_Start");

        cmdprocess = new Process();

        string path = "EyeMoTMouse.exe";

        cmdprocess.StartInfo.FileName = Application.dataPath + ("\\..\\EyeMoTMouse\\") + path;

        cmdprocess.StartInfo.Arguments = "30";

        //cmdprocess.StartInfo.CreateNoWindow = true; 

        cmdprocess.EnableRaisingEvents = true;

        cmdprocess.StartInfo.UseShellExecute = false;

        cmdprocess.StartInfo.WindowStyle = ProcessWindowStyle.Minimized;

        cmdprocess.StartInfo.RedirectStandardOutput = true;

        cmdprocess.StartInfo.RedirectStandardInput = true;

        cmdprocess.Exited += old_cmdprocess_Exited;

        // 標準出力イベント設定.
        cmdprocess.OutputDataReceived += OutputHandler;

        cmdprocess.Start();

        cmdprocess.BeginOutputReadLine();

        //process_name = cmdprocess.ProcessName;

        StartCoroutine(Gaze_DeviceNameCheck());
    }

    void Process_Start()
    {
        cmd_process_change = false;
        UnityEngine.Debug.Log("Process_Start");

        cmdprocess = new Process();

        string path = "EyeMoTMouse_TM5/EyeMoTMouse_TM5.exe";
        if (tm5_device_name == "NothingTM5")
        {
            path = "EyeMoTMouse_Tobii/EyeMoTMouse_Core.exe";
            //cmdprocess.Exited += cmdprocess_Exited;
        }
        else
        {
            cmdprocess.Exited += cmdprocess_Exited;
        }

        UnityEngine.Debug.Log("tm5_device_name:" + tm5_device_name);

        cmdprocess.StartInfo.FileName = Application.dataPath + ("/../EyeMoTMouse/") + path;

        //cmdprocess.StartInfo.Arguments = "30";

        //cmdprocess.StartInfo.CreateNoWindow = true; 

        cmdprocess.EnableRaisingEvents = true;

        cmdprocess.StartInfo.UseShellExecute = false;

        cmdprocess.StartInfo.WindowStyle = ProcessWindowStyle.Minimized;

        cmdprocess.StartInfo.RedirectStandardOutput = true;

        cmdprocess.StartInfo.RedirectStandardInput = true;

        // 標準出力イベント設定.
        cmdprocess.OutputDataReceived += OutputHandler;

        cmdprocess.Start();

        cmdprocess.BeginOutputReadLine();
        
    }


    static string tobii_device_name = "";
    static string tm5_device_name = "";
    static bool cmd_process_change = false;

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.X))
        {
            //notAwake = true;
            eye_button.onClick.Invoke();
        }
        if (Input.GetKeyDown(KeyCode.Return))
        {
            // if (cmdprocess.HasExited == false)
            // {
            //     cmdprocess.CloseMainWindow();
            //     cmdprocess.Dispose();
            //     cmdprocess = null;
            // }
        }
        //if (Input.GetKeyDown(KeyCode.H))
        //{
        //    if (cmdprocess.HasExited == false)
        //    {
        //        cmdprocess.CloseMainWindow();
        //        cmdprocess.Dispose();
        //        cmdprocess = null;
        //    }
        //}

        //if (Input.GetKeyDown(KeyCode.T))
        //{
        //    if (cmdprocess.HasExited == false)
        //    {
        //        cmdprocess.CloseMainWindow();
        //        cmdprocess.Dispose();
        //        cmdprocess = null;
        //    }
        //}

    }

    //gazemouseのコマンドラインに何か書き込まれたときに動作する//////////////////////////////////
    private void OutputHandler(object sender, System.Diagnostics.DataReceivedEventArgs args)
    {
        if (!string.IsNullOrEmpty(args.Data))
        {
            UnityEngine.Debug.Log("args.Data: " + args.Data); // 取得データ
            s = args.Data.Trim();　// 取得した文字列から空白文字や改行文字を切り落とす処理

            // 0: オン　1: オフ
            switch (s)
            {
                case "0":
                    {
                        UnityEngine.Debug.Log("Yes!");
                        return;
                    }
                case "1":
                    {
                        UnityEngine.Debug.Log("No!");
                        SetUnityWindowHandle();
                        return;
                    }
                case "StartUp":
                    {
                        cmdprocess.StandardInput.WriteLine("mouse_off");
                        SetUnityWindowHandle();
                        return;
                    }
            }

            //ドライバーの識別
            if (s.Contains("Use_"/*"MS:"*/))
            {
                //メインスレッドに処理を戻す
                main_thread.Post(_ =>
                {
                    try
                    {
                        UnityEngine.Debug.Log(s);
                        var d_name = s.Split('_');
                        if (gazedevice_tmp != null)
                            gazedevice_tmp.text = "EyeTracker:" + d_name[1];
                    }
                    catch(Exception e)
                    {
                        UnityEngine.Debug.Log(e);
                    }
                
                }, null);
                /*
                switch (d_name[1])
                {
                    case "TM5":
                        //TM5が存在するとき
                        tm5_device_name = d_name[1];
                        UnityEngine.Debug.Log("Gaze_Device:" + d_name[1]);
                        if (gazedevice_tmp != null)
                            gazedevice_tmp.text = "Gaze:" + d_name[1];
                        return;
                    case "NothingTM5":
                        tm5_device_name = d_name[1];
                        UnityEngine.Debug.Log("Gaze_Device:" + d_name[1]);
                        if (gazedevice_tmp != null)
                            gazedevice_tmp.text = "Gaze:" + d_name[1];
                        cmdprocess.StandardInput.WriteLine("exit");
                        return;
                    default:
                        //TobiiDriverが存在する、もしくはない場合
                        tobii_device_name = d_name[1];
                        if (gazedevice_tmp != null)
                            gazedevice_tmp.text = "Gaze:" + d_name[1];
                        UnityEngine.Debug.Log("Gaze_Device:" + d_name[1]);
                        return;
                
                }
                */
            }
        }
    }
    ////////////////////////////////////////////////////////////////////////////////////////////////
    void cmdprocess_Exited(object sender, System.EventArgs e)
    {
        //        UnityEngine.Debug.Log("Event!");
        //プロセスが終了するまで最大10秒待機する
        //cmdprocess.WaitForExit(3000);
        cmdprocess.Dispose();
        cmdprocess = null;
        cmd_process_change = true;
    }

    void old_cmdprocess_Exited(object sender, System.EventArgs e)
    {
        //        UnityEngine.Debug.Log("Event!");
        /*
        cmdprocess.WaitForExit(1000);
        cmdprocess.Kill();
        cmdprocess.Dispose();
        cmdprocess = null;
        */
    }

    private void FixedUpdate()
    {
        /*
        if (cmd_process_change)
        {
            Process_Start();
        }
        */
    }

    // public void OnApplicationQuit()
    //{
    //      if(cmdprocess.HasExited == false)
    //        {
    //    cmdprocess.CloseMainWindow();
    //      cmdprocess.Dispose();
    //        cmdprocess = null;
    //      }
    //    }

    private void OnApplicationQuit()
    {
        //cmdprocess.CloseMainWindow();
        if (cmdprocess != null)
        {
            cmdprocess.StandardInput.WriteLine("exit");
            //プロセスが終了するまで最大10秒待機する
            cmdprocess.WaitForExit(1500);
            cmdprocess.Kill();
            cmdprocess.Dispose();
            cmdprocess = null;
        }
    }


    /*
    void OnDestroy()
    {
        cmdprocess.CloseMainWindow();
        cmdprocess.Dispose();
        cmdprocess = null;
    }
    */

    private const string selectmode_ = "select_mode_enter";

    public void ClickedGazeBtn()
    {
        var scene = SceneManager.GetActiveScene();
        int num = scene.buildIndex;
        UnityEngine.Debug.Log("SceneManager.ActiveScene " + num.ToString());

        if (!X_Push)
        {
            eye_image.color = new Color(1f, 1f, 1f, 1.0f);
            cmdprocess.StandardInput.WriteLine("mouse_on");
            X_Push = true;
            /*
            //操作方法に注視を入れる
            switch (num)
            {
                case 0:
                    //titlescene
                    BayatGames.SaveGameFree.SaveGame.Save(selectmode_, 0);
                    break;
                case 1:
                    //vibemanstate
                    BayatGames.SaveGameFree.SaveGame.Save(selectmode_, 0);
                    FindObjectOfType<OnlinePortPanelStates>().SelectModeButton(0);
                    break;
                case 2:
                    //ratchandtimerscene
                    BayatGames.SaveGameFree.SaveGame.Save(selectmode_, 0);
                    FindObjectOfType<TimerSettingManager>().SelectModeButton(0);
                    break;
                case 3:
                    //groupsessionscene
                    BayatGames.SaveGameFree.SaveGame.Save(selectmode_, 0);
                    if(!PhotonNetwork.connected)
                        FindObjectOfType<GroupSessionLocal>().SelectModeChange(0);
                    else
                        FindObjectOfType<GroupSessionScene>().DwellModeButton();
                    break;
            }
            */
        }
        else if (X_Push)
        {
            eye_image.color = new Color(0.3f, 0.3f, 0.3f, 1.0f);
            cmdprocess.StandardInput.WriteLine("mouse_off");
            X_Push = false;
            /*
            switch (num)
            {
                case 0:
                    //titlescene
                    BayatGames.SaveGameFree.SaveGame.Save(selectmode_, 2);
                    //FindObjectOfType<TitleManager>().SystemSeOn();
                    break;
                case 1:
                    //vibemanstate
                    BayatGames.SaveGameFree.SaveGame.Save(selectmode_, 2);
                    FindObjectOfType<OnlinePortPanelStates>().SelectModeButton(2);
                    break;
                case 2:
                    //ratchandtimerscene
                    BayatGames.SaveGameFree.SaveGame.Save(selectmode_, 2);
                    FindObjectOfType<TimerSettingManager>().SelectModeButton(2);
                    break;
                case 3:
                    //groupsessionscene
                    BayatGames.SaveGameFree.SaveGame.Save(selectmode_, 2);
                    if (!PhotonNetwork.connected)
                        FindObjectOfType<GroupSessionLocal>().SelectModeChange(2);
                    else
                        FindObjectOfType<GroupSessionScene>().ClickModeButton();
                    break;
            }
            */
        }
    }

    #region<<Windows Handle>>

    #region Delegates

    protected delegate bool EnumThreadDelegate(IntPtr hWnd, IntPtr lParam);

    #endregion Delegates

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool EnumThreadWindows(int dwThreadId, EnumThreadDelegate lpfn, IntPtr lParam);

    [System.Runtime.InteropServices.DllImport("Kernel32.dll")]
    static extern int GetCurrentThreadId();

    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hWnd);

    [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "SetWindowPos")]
    public static extern IntPtr SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int x, int Y, int cx, int cy, int wFlags);
    [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "SetWindowText")]
    public static extern bool SetWindowText(System.IntPtr hwnd, System.String lpString);

    static IntPtr GetWindowHandle()
    {
        IntPtr returnHwnd = IntPtr.Zero;
        var threadId = GetCurrentThreadId();
        EnumThreadWindows(threadId,
            (hWnd, lParam) => {
                if (returnHwnd == IntPtr.Zero) returnHwnd = hWnd;
                return true;
            }, IntPtr.Zero);
        return returnHwnd;
    }

    static IntPtr unityWindowHandle;

    void GetUnityWindowHandle()
    {
        unityWindowHandle = GetWindowHandle();
    }

    void SetUnityWindowHandle()
    {
        //Thread.Sleep(1000);
        SetForegroundWindow(unityWindowHandle);
    }

    #endregion
}
