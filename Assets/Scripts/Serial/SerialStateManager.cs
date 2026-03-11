using System.Collections;
using System.Collections.Generic;
using System.IO.Ports;
using UnityEngine;
using UnityEngine.UI;
using System;
using System.Security.Cryptography;
using UnityEngine.SceneManagement;

public class SerialStateManager : MonoBehaviour
{
    #region "SingleTon"
    public static SerialStateManager Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion

    [SerializeField] private SerialStateUI serialStateUI;
    [SerializeField] private Transform uiParent;

    private List<SerialStateUI> serialStateUIs = new List<SerialStateUI>();


    public void OnConnectedToPort(VibeManPortInfo[] ports)
    {
        // 既存のUIをクリア
        foreach(var ui in serialStateUIs)
        {
            ui.StopCheckState();
            Destroy(ui.gameObject);
        }
        serialStateUIs.Clear();

        foreach(var port in ports)
        {
            var ui = Instantiate(serialStateUI, uiParent);
            ui.StartCheckState(port);
            serialStateUIs.Add(ui);
        }
    }

    public void SetPosition(Vector2 position, Vector2 anchorMin, Vector2 anchorMax)
    {
        RectTransform rectTransform = uiParent.GetComponent<RectTransform>();
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        rectTransform.anchoredPosition = position;
    }
}
