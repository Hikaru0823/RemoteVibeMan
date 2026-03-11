using System;
using UnityEngine;
#if !UNITY_WEBGL
using System.IO.Ports;
#endif
using System.Threading;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public class VibemanState : MonoBehaviour
{
#if !UNITY_WEBGL
    public static SerialPort vibe_port;

    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(this);
    }


    //バイブマンに書き込む処理
    public static void Write_Messeage(string message)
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

    }

    private void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //バイブマンkidou
            Write_Messeage("9");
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
