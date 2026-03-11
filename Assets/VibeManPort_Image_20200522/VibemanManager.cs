using System;
using UnityEngine;
#if !UNITY_WEBGL
using System.IO.Ports;
#endif
using System.Threading;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public class VibemanManager : MonoBehaviour
{
    #if !UNITY_WEBGL
    //[SerializeField]
    //private TMPro.TMP_Dropdown dropdown_tmp;
    [SerializeField]
    private TMPro.TextMeshProUGUI text_tmp;

    private static SerialPort vibe_port;
    private int StringCoumt; //","の数
    private int vibeFoundFlag;

    //(1)
    private int number = 0;
    private int number_save = 0;
    private int allnumber;
    //(1)
    private static string _portname;
    private static int _portnum;

    private static bool once_run = false;

    //private SynchronizationContext main_thread;

    void Start()
    {
        if (!once_run)
        {
            once_run = true;
            vibe_port = new SerialPort();
            VibeManSerch_Button();
            //ゲーム中に使用するオブジェクトをインスタンス    
            var VibeMan_Stats = Instantiate(vibeman_states, transform.position, transform.rotation);
        }
        else
        {
            SetVibeManPort();
        }
    }
    /*
    private void SerialPort_Open()
    {
        try
        {
            if (!vibe_port.IsOpen)
            {//シリアルポートOpen
                vibe_port.Open();
            }
        }
        catch (Exception e)
        {
            Debug.Log("error:" + e);
            return;
        }
    }

    private void SerialPort_Close()
    {
        try
        {
            if (vibe_port.IsOpen)
            {
                vibe_port.Close();
                vibe_port.Dispose();
            }
        }
        catch (Exception e)
        {
            Debug.Log("error:" + e);
            return;
        }
    }
    */
    public void VibeManSerch_Button()
    {

        vibeFoundFlag = 0;
        VibeManSerch();
    }

    private async void VibeManSerch()
    {
        Image_Rotation.START_ROTATION_FLAG = true;
        //メインスレッドの確保
        var main_thread = SynchronizationContext.Current;
        //テキストの変更
        text_tmp.text = "Serching";
        text_tmp.color = new Color(1f, 1f, 1f, 1f);

        Debug.Log("Run");
        //シリアルポート上の名前を取得
        var _portList = new List<string>();
        _portList.AddRange(SerialPort.GetPortNames());
        //ドロップダウンに名前を入れる
        //dropdown_tmp.ClearOptions();
        //dropdown_tmp.AddOptions(_portList);
        //何番目まで計測したか数える
        allnumber = _portList.Count;
        number = 0;

        _portname = "NotFound_VibeMan";
        //開いていたら閉じる
        if (vibe_port.IsOpen)
            vibe_port.Close();

        await Task.Run(() => {

            foreach (string _portName in _portList)
            {

                //dropdown_tmp.value = number;
                //_portname = _portName;


                if (vibeFoundFlag == 0)
                {
                    try
                    {
                        //各値については、デバイスマネージャーのプロパティを参照
                        var port = new SerialPort("\\\\.\\" + _portName, 9600, Parity.None, 8, StopBits.One);
                        //port = new SerialPort("\\\\.\\" + _portName, 9600);
                        port.Handshake = Handshake.None;
                        port.ReadTimeout = 2000;
                        port.RtsEnable = true;
                        port.DtrEnable = true;
                        StringCoumt = 0;
                        port.Open();


                        for (int i = 0; i < 255; i++)
                        {
                            //バイブマン側から','が送られてくるので、それで判別する
                            if ((char)port.ReadByte() == ',')
                            {
                                StringCoumt++;
                            }
                            if (StringCoumt == 5)
                            {
                                //--------------VibeMan発見-----------------
                                Debug.Log("Arduino Find");
                                vibe_port = port;
                                port.ReadTimeout = 1;
                                vibeFoundFlag = 1;
                                port.DiscardInBuffer();
                                _portname = _portName;
                                _portnum = number;
                                return;
                            }
                        }

                        port.Close();

                    }
                    catch (Exception e)
                    {
                        //print(e);
                        Debug.Log("Exception" + e);
                        Debug.Log("Arduino Not Find");
                        //vibeFoundFlag = 2;
                    }
                    finally
                    {

                        Debug.Log("_portName" + _portName);
                    }

                }

                number++;

            }

        }).ConfigureAwait(false);//falseでメインスレッドに戻らない



        //メインスレッドに処理を戻す
        main_thread.Post(_ =>
        {
            if (_portname != "NotFound_VibeMan")
            {
                Debug.Log("SetVibeManPort");
                SetVibeManPort();
            }
            else
            {
                text_tmp.text = "Not Found...";
                text_tmp.color = new Color(1f, 1f, 1f, 1f);
            }

        }, null);

        Image_Rotation.START_ROTATION_FLAG = false;
    }

    /*
    //バイブマンに書き込む処理
    public static IEnumerator Write_Messeage(string message)
    {
        try
        {
            vibe_port.Write(message);
        }
        catch (Exception e)
        {
            Debug.Log("Error" + e);
        }
        finally
        {
        }

        yield return null;
    }
    */

    [SerializeField]
    GameObject vibeman_states;
    private static GameObject VibeMan_Stats;
    public void SetVibeManPort()
    {
        //text_tmp.text = "Found!";
        text_tmp.text = _portname;
        text_tmp.color = new Color(255f / 255f, 218f / 255f, 69f / 255f, 1f);
        //ドロップダウンに値をセット
        //dropdown_tmp.value = _portnum;
        Debug.Log("SetSerialPort");
        VibemanState.vibe_port = vibe_port;
    }

    void FixedUpdate()
    {

        //Debug.Log("vibefoundFlag : " + vibeFoundFlag.ToString());
        if (Input.GetKeyUp(KeyCode.F))
        {
            //バイブマンを探す
            VibeManSerch_Button();
        }
        /*
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //バイブマンkidou
            StartCoroutine(Write_Messeage("9"));
        }
        */
        if (number_save != number)
        {
            //全体の何番目まで認識したか--(1)
            number_save = number;
            //VibeManEnabledText.text = "Searching..." + _portname + " (" + number + "/" + allnumber + ")";
            //--(1)
        }
    }

    private void OnApplicationQuit()
    {
        try
        {
            if (vibe_port.IsOpen)
            {
                vibe_port.Close();
                vibe_port.Dispose();
            }
        }
        catch (Exception e)
        {
            Debug.Log("error:" + e);
            return;
        }
    }
    #endif
}
