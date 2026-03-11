// using UnityEngine;
// using System.Collections;
// using System;
// using UnityEngine.UI;
// #if !UNITY_WEBGL
// using System.IO.Ports;
// #endif
// using System.Threading;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;

// /// <summary>
// /// タイトル画面でのVibeMan接続管理クラス
// /// シリアルポートの検索、接続、バージョン判定を行う
// /// </summary>
// public class PortOnTitle : MonoBehaviour
// {
//     #region Serialized Fields - UI Components
//     [Header("UI Components")]
//     [SerializeField] private TMPro.TMP_Text VibeManEnabledText;
//     [SerializeField] private TMPro.TextMeshProUGUI bata_tmp;
//     [SerializeField] private TMPro.TMP_Dropdown drop_tmp;
//     [SerializeField] private GameObject serchvibeman_panel;
//     [SerializeField] private GameObject serialManager;
//     #endregion

//     #region Static Fields - Session State
//     private static bool once_run = false;
//     private static string _portname;
//     public static string vibeman_ver = "";
//     public static string vibeman_ver_panel = "";
//     #endregion

//     #region Private Fields - Serial Port Management
//     private SerialPort port = new SerialPort();
//     private string[] ports;
//     private string COMName;
//     private int StringCoumt;
//     private bool ThreadEndFlg = false;
//     private bool portDownFlag = false;
//     private int vibeFoundFlag;
//     private string debug_text;
//     #endregion

//     #region Private Fields - Search Progress
//     private int number = 0;
//     private int number_save = 0;
//     private int allnumber;
//     #endregion

//     #region Private Fields - Task Cancellation
//     private CancellationTokenSource tokenSource;
//     private bool notserch_flag;
//     #endregion

//     #region Unity Lifecycle Methods
//     void Awake()
//     {
//         InitializeOnAwake();
//     }

//     void Start()
//     {
//         InitializeOnStart();
//     }

//     void FixedUpdate()
//     {
//         UpdateSerialPortState();
//         UpdateVibeManFoundState();
//     }

//     void Update()
//     {
//         HandleUserInput();
//         UpdateSearchProgress();
//     }

//     void OnApplicationQuit()
//     {
//         Cleanup();
//     }
//     #endregion

//     #region Initialization Methods
//     /// <summary>
//     /// Awake時の初期化処理
//     /// </summary>
//     private void InitializeOnAwake()
//     {
//         notserch_flag = true;
//         SetComPort();

//         if (!once_run)
//         {
//             ResetVibeManState();
//             StartVibeManSearch();
//         }
//         else
//         {
//             RestorePreviousState();
//         }
//     }

//     /// <summary>
//     /// Start時の初期化処理
//     /// </summary>
//     private void InitializeOnStart()
//     {
//         portDownFlag = true;
//         ports = SerialPort.GetPortNames();
//     }

//     /// <summary>
//     /// VibeManの状態をリセット
//     /// </summary>
//     private void ResetVibeManState()
//     {
//         vibeman_ver = "";
//         COMName = "";
//         vibeFoundFlag = 0;
//     }

//     /// <summary>
//     /// 前回の接続状態を復元
//     /// </summary>
//     private void RestorePreviousState()
//     {
//         if (vibeman_ver_panel == "")
//             bata_tmp.text = "Not Found";
//         else
//             bata_tmp.text = vibeman_ver_panel + "ch版";

//         List<string> _p = SerialPort.GetPortNames().ToList();
//         int ind = _p.IndexOf(_portname);
//         drop_tmp.value = ind;

//         FindObjectOfType<TitleManager>()?.ReChangeList(vibeman_ver_panel);
//     }
//     #endregion

//     #region Update Methods
//     /// <summary>
//     /// シリアルポートの状態を更新
//     /// </summary>
//     private void UpdateSerialPortState()
//     {
//         if (SerialManager.COMSetflag && portDownFlag && ThreadEndFlg)
//         {
//             COMName = SerialManager.Decport.PortName.Substring(
//                 SerialManager.Decport.PortName.Length - 4, 4);
//             portDownFlag = false;
            
//             if (!GameObject.Find("SerialObject(Clone)"))
//             {
//                 Instantiate(serialManager, Vector3.zero, Quaternion.identity);
//             }
//         }
//     }

//     /// <summary>
//     /// VibeMan発見状態を更新
//     /// </summary>
//     private void UpdateVibeManFoundState()
//     {
//         if (vibeFoundFlag == 1)
//         {
//             VibeManStates.vibeEnabled = true;
//         }
//         else if (vibeFoundFlag == 2 && !VibeManStates.vibeEnabled)
//         {
//             VibeManStates.vibeEnabled = false;
//         }
//     }

//     /// <summary>
//     /// ユーザー入力を処理
//     /// </summary>
//     private void HandleUserInput()
//     {
//         // 再検索 (Fキー)
//         if (Input.GetKeyDown(KeyCode.F))
//         {
//             RestartSearch();
//         }

//         // テスト実行 (Tキー)
//         if (Input.GetKeyDown(KeyCode.T))
//         {
//             StartCoroutine(VibeManTest());
//         }
//     }

//     /// <summary>
//     /// 検索進捗を更新
//     /// </summary>
//     private void UpdateSearchProgress()
//     {
//         if (number_save != number)
//         {
//             number_save = number;
//             // 進捗表示の更新が必要な場合はここに追加
//         }
//     }
//     #endregion

//     #region COM Port Management
//     /// <summary>
//     /// COMポート一覧を設定
//     /// </summary>
//     public void SetComPort()
//     {
//         string[] _PortList = SerialPort.GetPortNames();
//         var _portlist = new List<string>(_PortList);
//         drop_tmp.ClearOptions();
//         drop_tmp.AddOptions(_portlist);
//     }

//     /// <summary>
//     /// COMポート変更時の処理
//     /// </summary>
//     public void ChangeComPort()
//     {
//         if (!notserch_flag)
//         {
//             CloseCurrentPort();
            
//             List<string> _portList = SerialPort.GetPortNames().ToList();
//             var text = drop_tmp.options[drop_tmp.value].text.Split('*');
//             var index = _portList.IndexOf(text[0]);
            
//             Debug.Log("index: " + index);
//             ComIsVibeman(_portList[index]);
//         }
//     }

//     /// <summary>
//     /// 現在のポートを閉じる
//     /// </summary>
//     private void CloseCurrentPort()
//     {
//         if (SerialManager.Decport != null)
//         {
//             SerialManager.SerialClose();
//         }
//     }

//     /// <summary>
//     /// ドロップダウン値変更時の処理
//     /// </summary>
//     public void OnValueChanged()
//     {
//         if (ThreadEndFlg && !SerialManager.COMSetflag)
//         {
//             SerialManager.comPortStr = COMName;
//             SerialManager.Decport = new SerialPort("\\\\.\\" + COMName, 9600);
//             SerialManager.COMSetflag = true;
//         }
//     }
//     #endregion

//     #region Search Control
//     /// <summary>
//     /// 検索フラグを無効化
//     /// </summary>
//     public void NotSerchFlag()
//     {
//         CancelCurrentSearch();
//         notserch_flag = false;
//     }

//     /// <summary>
//     /// 検索を開始
//     /// </summary>
//     private void StartVibeManSearch()
//     {
//         tokenSource = new CancellationTokenSource();
//         var cancelToken = tokenSource.Token;
//         VibeManSerch(cancelToken);
//     }

//     /// <summary>
//     /// 検索を再開
//     /// </summary>
//     private void RestartSearch()
//     {
//         once_run = false;
//         vibeFoundFlag = 0;
        
//         CancelCurrentSearch();
//         StartVibeManSearch();
//     }

//     /// <summary>
//     /// 現在の検索をキャンセル
//     /// </summary>
//     private void CancelCurrentSearch()
//     {
//         if (tokenSource != null)
//         {
//             tokenSource.Cancel();
//             tokenSource.Dispose();
//             tokenSource = null;
//         }
//     }
//     #endregion

//     #region VibeMan Detection - Single Port
//     /// <summary>
//     /// 指定されたCOMポートがVibeManかどうかを確認
//     /// </summary>
//     private async void ComIsVibeman(string _portName)
//     {
//         ShowSearchPanel();
        
//         var result = await CheckVibeManPort(_portName);
        
//         UpdateUIAfterCheck(result);
//         HideSearchPanel();
//     }

//     /// <summary>
//     /// ポートをチェック
//     /// </summary>
//     private async Task<VibeManCheckResult> CheckVibeManPort(string _portName)
//     {
//         var result = new VibeManCheckResult();
//         var port = new SerialPort("\\\\.\\" + _portName, 9600, Parity.None, 8, StopBits.One);

//         try
//         {
//             ConfigurePort(port);
//             port.Open();
            
//             await Task.Delay(2000);
            
//             result = await ReadVibeManResponse(port, _portName);
//         }
//         catch (Exception e)
//         {
//             Debug.Log("Exception: " + e);
//             result.IsVibeMan = false;
//             result.ErrorMessage = e.Message;
//         }
//         finally
//         {
//             CleanupPort(port);
//         }

//         return result;
//     }

//     /// <summary>
//     /// ポートを設定
//     /// </summary>
//     private void ConfigurePort(SerialPort port)
//     {
//         port.Handshake = Handshake.None;
//         port.ReadTimeout = 2000;
//         port.WriteTimeout = 500;
//         port.RtsEnable = true;
//         port.DtrEnable = true;
//         port.NewLine = "\n";
//     }

//     /// <summary>
//     /// VibeManからの応答を読み取る
//     /// </summary>
//     private async Task<VibeManCheckResult> ReadVibeManResponse(SerialPort port, string portName)
//     {
//         var result = new VibeManCheckResult();
        
//         port.WriteLine("areyouvibeman");
//         Debug.Log("write");
        
//         for (int attempt = 0; attempt < 2; attempt++)
//         {
//             try
//             {
//                 var response = port.ReadLine();
//                 debug_text = response;
                
//                 if (ParseVibeManResponse(response, out string version))
//                 {
//                     result.IsVibeMan = true;
//                     result.PortName = portName;
//                     result.Version = version;
//                     result.Port = port;
                    
//                     SerialManager.Decport = port;
//                     port.ReadTimeout = 1;
//                     vibeFoundFlag = 1;
//                     vibeman_ver = "β2";
                    
//                     return result;
//                 }
//             }
//             catch (TimeoutException)
//             {
//                 Debug.Log($"Read attempt {attempt + 1} timeout");
//             }
//         }
        
//         result.IsVibeMan = false;
//         return result;
//     }

//     /// <summary>
//     /// VibeManの応答を解析
//     /// </summary>
//     private bool ParseVibeManResponse(string response, out string version)
//     {
//         version = "1";
//         var parts = response.Split('-');
        
//         if (parts[0] == "iamvibeman2")
//         {
//             if (parts.Length > 1)
//             {
//                 if (parts[1].Contains("04"))
//                     version = "4";
//                 else if (parts[1].Contains("08"))
//                     version = "8";
//             }
//             vibeman_ver_panel = version;
//             return true;
//         }
        
//         return false;
//     }

//     /// <summary>
//     /// ポートをクリーンアップ
//     /// </summary>
//     private void CleanupPort(SerialPort port)
//     {
//         try
//         {
//             port.DiscardInBuffer();
//             port.DiscardOutBuffer();
//         }
//         catch (Exception e)
//         {
//             Debug.Log("Cleanup error: " + e.Message);
//         }
//     }

//     /// <summary>
//     /// チェック後のUI更新
//     /// </summary>
//     private void UpdateUIAfterCheck(VibeManCheckResult result)
//     {
//         VibeManEnabledText.text = "read serial string: " + debug_text;
        
//         if (result.IsVibeMan)
//         {
//             bata_tmp.text = result.Version + "ch版";
            
//             List<string> portList = SerialPort.GetPortNames().ToList();
//             int index = portList.IndexOf(result.PortName);
//             drop_tmp.value = index;
            
//             Debug.Log("SetVibeManPort: " + vibeman_ver);
//             FindObjectOfType<TitleManager>()?.ReChangeList(result.Version);
//         }
//         else
//         {
//             bata_tmp.text = "Not Found";
//         }
        
//         notserch_flag = true;
//         once_run = true;
//     }
//     #endregion

//     #region VibeMan Detection - All Ports
//     /// <summary>
//     /// 全てのCOMポートからVibeManを検索
//     /// </summary>
//     private async void VibeManSerch(CancellationToken cancelToken)
//     {
//         CloseCurrentPort();
//         PrepareSearch();
        
//         var portList = SerialPort.GetPortNames().ToList();
//         allnumber = portList.Count;
//         number = 0;
//         _portname = "NotFound_VibeMan";
        
//         try
//         {
//             await SearchAllPorts(portList, cancelToken);
//         }
//         catch (OperationCanceledException)
//         {
//             Debug.Log("Search canceled");
//         }
//         finally
//         {
//             FinalizeSearch();
//         }
//     }

//     /// <summary>
//     /// 検索準備
//     /// </summary>
//     private void PrepareSearch()
//     {
//         Image_Rotation.START_ROTATION_FLAG = true;
//         ShowSearchPanel();
//     }

//     /// <summary>
//     /// 全ポートを検索
//     /// </summary>
//     private async Task SearchAllPorts(List<string> portList, CancellationToken cancelToken)
//     {
//         var mainThread = SynchronizationContext.Current;
        
//         await Task.Run(async () =>
//         {
//             foreach (string portName in portList)
//             {
//                 cancelToken.ThrowIfCancellationRequested();
                
//                 if (vibeFoundFlag == 0)
//                 {
//                     var port = new SerialPort("\\\\.\\" + portName, 9600, Parity.None, 8, StopBits.One);
                    
//                     try
//                     {
//                         ConfigurePort(port);
//                         port.Open();
//                         await Task.Delay(2000);
                        
//                         var result = await ReadVibeManResponse(port, portName);
                        
//                         if (result.IsVibeMan)
//                         {
//                             _portname = portName;
//                             return;
//                         }
//                     }
//                     catch (Exception e)
//                     {
//                         Debug.Log($"Port {portName} check failed: " + e.Message);
//                     }
//                     finally
//                     {
//                         if (vibeFoundFlag == 0 && port.IsOpen)
//                         {
//                             port.Close();
//                             port.Dispose();
//                         }
//                     }
//                 }
                
//                 number++;
//             }
//         }, cancelToken).ConfigureAwait(false);
        
//         // メインスレッドに戻してUI更新
//         mainThread.Post(_ => UpdateUIAfterSearch(), null);
//     }

//     /// <summary>
//     /// 検索後のUI更新
//     /// </summary>
//     private void UpdateUIAfterSearch()
//     {
//         HideSearchPanel();
//         VibeManEnabledText.text = "read serial string: " + debug_text;
        
//         if (_portname != "NotFound_VibeMan")
//         {
//             bata_tmp.text = vibeman_ver_panel + "ch版";
            
//             List<string> portList = SerialPort.GetPortNames().ToList();
//             int index = portList.IndexOf(_portname);
//             drop_tmp.value = index;
            
//             Debug.Log("SetVibeManPort: " + vibeman_ver);
//             //SerialStateManager.Instance?.OnConnectedToPort(SerialManager.Decport);
//             FindObjectOfType<TitleManager>()?.ReChangeList(vibeman_ver_panel);
//         }
//         else
//         {
//             bata_tmp.text = "Not Found";
//         }
//     }

//     /// <summary>
//     /// 検索を完了
//     /// </summary>
//     private void FinalizeSearch()
//     {
//         once_run = true;
//         Image_Rotation.START_ROTATION_FLAG = false;
        
//         if (tokenSource != null)
//         {
//             tokenSource.Dispose();
//             tokenSource = null;
//         }
//     }
//     #endregion

//     #region UI Control
//     private void ShowSearchPanel()
//     {
//         if (serchvibeman_panel != null)
//             serchvibeman_panel.SetActive(true);
//     }

//     private void HideSearchPanel()
//     {
//         if (serchvibeman_panel != null)
//             serchvibeman_panel.SetActive(false);
//     }
//     #endregion

//     #region Test Methods
//     /// <summary>
//     /// VibeManの動作確認
//     /// </summary>
//     IEnumerator VibeManTest()
//     {
//         Debug.Log("vibeman_ver: " + vibeman_ver);
//         Debug.Log("vibeman_ver_panel: " + vibeman_ver_panel);
        
//         if (vibeman_ver != "β2")
//             yield break;
        
//         int pins = int.Parse(vibeman_ver_panel.Replace("0", ""));
//         int startIndex = 2;
        
//         for (int cycle = 0; cycle < 2; cycle++)
//         {
//             for (int pin = 0; pin < pins; pin++)
//             {
//                 string command = $"7:{startIndex + pin}\n";
//                 SerialManager.Write(command);
//                 yield return new WaitForSeconds(0.5f);
//             }
//         }
//     }
//     #endregion

//     #region Cleanup
//     /// <summary>
//     /// アプリケーション終了時のクリーンアップ
//     /// </summary>
//     private void Cleanup()
//     {
//         CancelCurrentSearch();
        
//         try
//         {
//             if (SerialManager.Decport != null && SerialManager.Decport.IsOpen)
//             {
//                 SerialManager.Decport.Close();
//                 SerialManager.Decport.Dispose();
//             }
//         }
//         catch (Exception e)
//         {
//             Debug.Log("Cleanup error: " + e);
//         }
//     }
//     #endregion

//     #region Helper Classes
//     /// <summary>
//     /// VibeManチェック結果を保持するクラス
//     /// </summary>
//     private class VibeManCheckResult
//     {
//         public bool IsVibeMan { get; set; }
//         public string PortName { get; set; }
//         public string Version { get; set; }
//         public SerialPort Port { get; set; }
//         public string ErrorMessage { get; set; }
//     }
//     #endregion
// }