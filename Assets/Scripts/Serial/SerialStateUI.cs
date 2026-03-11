using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SerialStateUI : MonoBehaviour
{
    [SerializeField] Image Image;
    [SerializeField] Color ActiveColor = Color.green;
    [SerializeField] Color InactiveColor = Color.red;
    [SerializeField] Color DisableColor = Color.black;
    private VibeManPortInfo PortInfo;
    private Coroutine coroutine;

    void Start()
    {
        SetDisable();
    }

    public void StartCheckState(VibeManPortInfo portInfo)
    {
        PortInfo = portInfo;
        if(coroutine != null)
            StopCoroutine(coroutine);
        coroutine = StartCoroutine(VibeManStateCheckRoutine());
    }
    
    public void StopCheckState()
    {
        if(coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }
    }

    private IEnumerator VibeManStateCheckRoutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(2);
            
            if(PortInfo == null || PortInfo.Port == null)
            {
                SetDisable();
            }
            else if(PortInfo.Port.IsOpen)
            {
                // ポートが開いている場合、実際に書き込めるかテスト
                try
                {
                    // バッファをクリア（軽量な動作）
                    PortInfo.Port.DiscardOutBuffer();
                    SetState(true);
                }
                catch (Exception)
                {
                    // 書き込みできない場合は非アクティブ
                    SetState(false);
                }
            }
            else
            {
                SetState(false);
            }
        }
    }

    public void SetDisable()
    {
        Image.color = DisableColor;
    }

    public void SetState(bool isActive)
    {
        if(isActive)
        {
            Image.color = ActiveColor;
        }
        else
        {
            Image.color = InactiveColor;
        }
    }
}
