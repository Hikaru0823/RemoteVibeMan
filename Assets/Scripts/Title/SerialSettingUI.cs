using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SerialSettingUI : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private TMPro.TMP_Text allPortTexts;
    [SerializeField] private TMPro.TMP_Text secondPortTexts;
    [SerializeField] private TMPro.TMP_Dropdown firstPortDropdown;
    [SerializeField] private GameObject searchVibeManPanel;
    private int selectedIdx = 0;

    void Start()
    {
        if(!SerialManager.Instance.isOneAwake)
        {
            SearchVibeManPorts();
        }
        else
        {
            AttacheToUI(new List<VibeManPortInfo>(SerialManager.sortedPorts));
        }
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            SearchVibeManPorts();
        }
    }

    async public void SearchVibeManPorts()
    {
        var ports = await SerialManager.Instance.FindAllVibeManPorts();
        AttacheToUI(ports);
    }

    void AttacheToUI(List<VibeManPortInfo> ports)
    {
        allPortTexts.text = string.Join(", ", System.Array.ConvertAll(SerialManager.sortedPorts, port => port.PortName));
        firstPortDropdown.ClearOptions();
        List<string> options = new List<string>();
        foreach (var port in ports)
        {
            options.Add(port.PortName);
        }
        firstPortDropdown.AddOptions(options);
        if(ports.Count > 1)
        {
            secondPortTexts.text = SerialManager.sortedPorts[1].PortName;
            if(selectedIdx != 0)
                PortSwap(0, selectedIdx);
        }
        else
        {
            secondPortTexts.text = "-";
        }
    }

    void PortSwap(int fromIdx, int toIdx)
    {
        SerialManager.Instance.PortSwap(fromIdx, toIdx);
        secondPortTexts.text = SerialManager.sortedPorts[fromIdx].PortName;
    }

    public void OnChangeDropdown_FirstPort(int index)
    {
        if(selectedIdx == index)
        {
            return;
        }
        PortSwap(selectedIdx, index);
        selectedIdx = index;
    }

    public void OnClick_TestButton(int idx)
    {
        SerialManager.Instance.PlayTest(idx);
    }
}
