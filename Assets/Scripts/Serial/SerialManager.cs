#if !UNITY_WEBGL
using UnityEngine;
using System.Collections;
using System.IO.Ports;
using System.Threading;
using System;
using UnityEngine.UI;
using UnityEngine.Profiling;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class SerialManager: MonoBehaviour
{
    #region "SingleTon"
    private static SerialManager instance;
    public static SerialManager Instance
    {
        get
        {
            if (instance == null)
            {
                SetupInstance();
            }
            return instance;
        }
    }
    
    private async void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private static void SetupInstance()
    {
        instance = FindObjectOfType<SerialManager>();
    
        if (instance == null)
        {
            GameObject gameObj = new GameObject();
            gameObj.name = "SerialManager";
            instance = gameObj.AddComponent<SerialManager>();
            DontDestroyOnLoad(gameObj);
        }
    }
    #endregion

    public GameObject HidePanel;
    public static VibeManPortInfo[] sortedPorts{ get; private set; }
    public static VibeManPortInfo[] CurrentPorts{ get; private set; }
    public bool canControl = true;
    public bool isOneAwake = false;

    public static void Write(string message)
    {
        try
        {
            // messageを":"で分割
            string[] parts = message.Split(':');
            
            // 2番目の要素が存在し、数値に変換できるかチェック
            if (parts.Length >= 2 && int.TryParse(parts[1], out int value))
            {
                // 2以上の場合、どのポートに書き込むかを計算
                // 2-5: index 0, 6-9: index 1, 10-13: index 2, ...
                if (value >= 2)
                {
                    int portIndex = (value - 2) / 4;
                    
                    // CurrentPortsが存在し、計算されたインデックスが範囲内かチェック
                    if (CurrentPorts != null && portIndex < CurrentPorts.Length)
                    {
                        SerialPort targetPort = CurrentPorts[portIndex].Port;
                        
                        try
                        {
                            if (!targetPort.IsOpen)
                            {
                                targetPort.Open();
                            }
                            message = parts[0] + ":" + (value - portIndex * 4) + ":" + parts[2] + "\n";
                            targetPort.Write(message);
                        }
                        catch (System.Exception e)
                        {
                            Debug.Log($"Error writing to port {portIndex}: {e}");
                        }
                        
                        return;
                    }
                    else
                    {
                        Debug.Log($"Port index {portIndex} is out of range or CurrentPorts is null");
                    }
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.Log("Error in Write method: " + e);
        }
    }

    /// <summary>
    /// ポートのリセットを行う
    /// </summary>
    public void PortReset()
    {
        if(CurrentPorts != null)
        {
            try
            {
                CloseAllCurrentPorts();
            }
            finally
            {
                OpenAllCurrentPorts();
            }
        }
    }

    /// <summary>
    /// ポートの入れ替えを行う
    /// </summary>
    public void PortSwap(int indexA, int indexB)
    {
        if(CurrentPorts != null)
        {
            try
            {
                var portA = CurrentPorts[indexA];
                var portB = CurrentPorts[indexB];
                CurrentPorts[indexA] = portB;
                CurrentPorts[indexB] = portA;
                SerialStateManager.Instance.OnConnectedToPort(CurrentPorts);
            }
            catch(Exception e)
            {
                Debug.Log("PortSwap Error: " + e);
            }
        }
    }

    public void PlayTest(int idx)
    {
        for(int i = 0; i < 4; i++)
        {
            Write($"8:{2 + idx * 4 + i}:1000\n");
        }
    }

    /// <summary>
    /// 全ポートからVibeManを検索し、CurrentPortsに格納する
    /// </summary>
    public async Task<List<VibeManPortInfo>> FindAllVibeManPorts()
    {
        if (HidePanel.activeInHierarchy) return null;
        isOneAwake = true;
        HidePanel.SetActive(true);
        // 既存のCurrentPortsをクリーンアップ
        CloseAllCurrentPorts();
        
        string[] portNames = SerialPort.GetPortNames();
        List<VibeManPortInfo> foundPorts = new List<VibeManPortInfo>();
        
        Debug.Log($"検索開始: {portNames.Length}個のポートをスキャン");
        
        // 各ポートを検査
        foreach (string portName in portNames)
        {
            var result = await CheckPortForVibeMan(portName);
            if (result.IsVibeMan)
            {
                foundPorts.Add(result);
                Debug.Log($"VibeMan発見: {portName}");
            }
        }
        
        // ポート名でソート（COM1, COM2, ... の順）
        foundPorts.Sort((a, b) => ComparePortNames(a.PortName, b.PortName));
        
        // CurrentPortsに格納
        sortedPorts = foundPorts.ToArray();
        CurrentPorts = foundPorts.ToArray();
        SerialStateManager.Instance.OnConnectedToPort(CurrentPorts);
        
        Debug.Log($"検索完了: {CurrentPorts.Length}個のVibeManを検出");
        HidePanel.SetActive(false);
        return foundPorts;
    }
    
    /// <summary>
    /// 指定されたポートがVibeManかどうかを確認
    /// </summary>
    private async Task<VibeManPortInfo> CheckPortForVibeMan(string portName)
    {
        SerialPort port = null;
        var result = new VibeManPortInfo { PortName = portName };
        
        try
        {
            // ポートを開く
            port = new SerialPort("\\\\.\\" + portName, 9600, Parity.None, 8, StopBits.One);
            ConfigurePort(port);
            port.Open();
            
            // ポートが安定するまで待機
            await Task.Delay(2000);
            
            // バッファをクリア
            port.DiscardInBuffer();
            port.DiscardOutBuffer();
            
            // コマンド送信
            port.WriteLine("areyouvibeman");
            Debug.Log($"{portName}: コマンド送信完了");
            
            // 応答を2回読み取る
            string response1 = null;
            string response2 = null;
            
            try
            {
                response1 = await ReadLineWithTimeout(port, 2000);
                Debug.Log($"{portName}: 1回目の応答 = {response1}");
            }
            catch (TimeoutException)
            {
                Debug.Log($"{portName}: 1回目の応答タイムアウト");
            }
            
            try
            {
                response2 = await ReadLineWithTimeout(port, 2000);
                Debug.Log($"{portName}: 2回目の応答 = {response2}");
            }
            catch (TimeoutException)
            {
                Debug.Log($"{portName}: 2回目の応答タイムアウト");
            }
            
            // 2回目の応答をチェック
            if (response2 != null && response2.Contains("iamvibeman2"))
            {
                result.IsVibeMan = true;
                result.Port = port;
                result.Version = ParseVibeManVersion(response2);
                Debug.Log($"{portName}: VibeMan検出成功 (バージョン: {result.Version})");
                
                // ポートの読み取りタイムアウトを短く設定
                port.ReadTimeout = 1;
            }
            else
            {
                // VibeManではない場合はポートを閉じる
                if (port != null && port.IsOpen)
                {
                    port.Close();
                    port.Dispose();
                }
                result.IsVibeMan = false;
            }
        }
        catch (Exception e)
        {
            Debug.Log($"{portName}: エラー = {e.Message}");
            result.IsVibeMan = false;
            
            // エラー時はポートを閉じる
            if (port != null && port.IsOpen)
            {
                try
                {
                    port.Close();
                    port.Dispose();
                }
                catch { }
            }
        }
        
        return result;
    }
    
    /// <summary>
    /// タイムアウト付きでReadLineを実行
    /// </summary>
    private async Task<string> ReadLineWithTimeout(SerialPort port, int timeoutMs)
    {
        return await Task.Run(() =>
        {
            try
            {
                port.ReadTimeout = timeoutMs;
                return port.ReadLine();
            }
            catch (TimeoutException)
            {
                throw;
            }
        });
    }
    
    /// <summary>
    /// ポートを設定
    /// </summary>
    private void ConfigurePort(SerialPort port)
    {
        port.Handshake = Handshake.None;
        port.ReadTimeout = 2000;
        port.WriteTimeout = 500;
        port.RtsEnable = true;
        port.DtrEnable = true;
        port.NewLine = "\n";
    }
    
    /// <summary>
    /// VibeManのバージョンを解析
    /// </summary>
    private string ParseVibeManVersion(string response)
    {
        // "iamvibeman2-04" や "iamvibeman2-08" などの形式を想定
        var parts = response.Split('-');
        if (parts.Length > 1)
        {
            if (parts[1].Contains("04"))
                return "4";
            else if (parts[1].Contains("08"))
                return "8";
        }
        return "1";
    }
    
    /// <summary>
    /// ポート名を比較（COM1, COM2, ... の順）
    /// </summary>
    private int ComparePortNames(string port1, string port2)
    {
        // "COM3" -> 3 のように数値部分を抽出
        int num1 = ExtractPortNumber(port1);
        int num2 = ExtractPortNumber(port2);
        return num1.CompareTo(num2);
    }
    
    /// <summary>
    /// ポート名から数値を抽出
    /// </summary>
    private int ExtractPortNumber(string portName)
    {
        string numStr = new string(portName.Where(char.IsDigit).ToArray());
        return int.TryParse(numStr, out int num) ? num : int.MaxValue;
    }
    
    /// <summary>
    /// CurrentPortsの全ポートを開く
    /// </summary>
    public void OpenAllCurrentPorts()
    {
        if (CurrentPorts != null)
        {
            foreach (var port in CurrentPorts)
            {
                try
                {
                    if (port != null && !port.Port.IsOpen)
                    {
                        port.Port.Open();
                    }
                }
                catch (Exception e)
                {
                    Debug.Log($"ポートオープンエラー: {e.Message}");
                }
            }
        }
    }

    /// <summary>
    /// CurrentPortsの全ポートを閉じる
    /// </summary>
    public void CloseAllCurrentPorts()
    {
        if (CurrentPorts != null)
        {
            foreach (var port in CurrentPorts)
            {
                try
                {
                    if (port != null && port.Port.IsOpen)
                    {
                        port.Port.Close();
                        port.Port.Dispose();
                    }
                }
                catch (Exception e)
                {
                    Debug.Log($"ポートクローズエラー: {e.Message}");
                }
            }
        }
        CurrentPorts = null;
    }
    private void OnApplicationQuit()
    {
        // 全てのCurrentPortsを閉じる
        CloseAllCurrentPorts();
    }
}

    /// <summary>
    /// VibeManポート情報を保持するクラス
    /// </summary>
    public class VibeManPortInfo
    {
        public string PortName { get; set; }
        public bool IsVibeMan { get; set; }
        public SerialPort Port { get; set; }
        public string Version { get; set; }
    }
#endif