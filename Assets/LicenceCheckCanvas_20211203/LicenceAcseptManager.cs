using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LicenceAcseptManager : MonoBehaviour
{
    const string LicenceAcceptName = "LicenceAccept";
    static string LicencePath = Application.streamingAssetsPath + "\\" + LicenceAcceptName + ".txt";

    [SerializeField]
    Canvas LicenceCanvas;
    [SerializeField]
    Button Y_Btn;
    [SerializeField]
    Button N_Btn;
    [SerializeField]
    AudioSource selectSE;

    private void Awake()
    {
        Y_Btn.onClick.AddListener(() =>
        {
            #if !UNITY_WEBGL
            var sw = new System.IO.StreamWriter(LicencePath, false);
            sw.WriteLine("OK");
            sw.WriteLine("Date:" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss"));
            //sw.WriteLine("Screen:" + Screen.width + "x" + Screen.height);
            sw.WriteLine("UserName:" + Environment.UserName);
            sw.WriteLine("Host:" + Environment.MachineName);
            sw.WriteLine("OS:"+ SystemInfo.operatingSystem.ToString());
            sw.WriteLine("CPU:"+ SystemInfo.processorType.ToString());
            sw.WriteLine("GPU:"+ SystemInfo.graphicsDeviceName.ToString());
            sw.WriteLine("GPU_API:"+ SystemInfo.graphicsDeviceType.ToString());
            sw.WriteLine("Memory:"+ SystemInfo.systemMemorySize + "MB");
            sw.Close();
            #endif
            LicenceCanvas.enabled = false;
            selectSE.Play();

        });
        N_Btn.onClick.AddListener(() =>
        {
            #if !UNITY_WEBGL
            var sw = new System.IO.StreamWriter(LicencePath, false);
            sw.WriteLine("No");
            sw.Close();
            #endif
            Application.Quit();
            selectSE.Play();

        });

        #if !UNITY_WEBGL
        if (System.IO.File.Exists(LicencePath))
        {
            var sr = new System.IO.StreamReader(LicencePath);
            var str = sr.ReadLine();
            if (str != "OK")
            {
                LicenceCanvas.enabled = true;
            }
            else
            {
                LicenceCanvas.enabled = false;
            }
        }
        else
        {
            LicenceCanvas.enabled = true;
        }
        #endif
    }

}
