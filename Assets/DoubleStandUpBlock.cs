using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 二重起動防止
/// </summary>
public class DoubleStandUpBlock : MonoBehaviour
{
    private const string mutex_name = "EyeMoT_BoxApp";
    // Start is called before the first frame update
    void Awake()
    {
        string processName = System.Diagnostics.Process.GetCurrentProcess().ProcessName;

        if (System.Diagnostics.Process.GetProcessesByName(processName).GetUpperBound(0) > 0)
        {
            Debug.Log("同じアプリがすでに起動しています.");
            Application.Quit();
        }
    }
}
