using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;

public class PanelSetting_OnEnableCheck : MonoBehaviour
{
    public List<GameObject> setting_set_obj_list { private get; set; }

    private void OnEnable()
    {
        UnityEngine.Debug.Log("SettingEnable");

        foreach(var obj in setting_set_obj_list)
        {
            obj.SetActive(true);
        }
    }

    private void OnDisable()
    {
        UnityEngine.Debug.Log("SettingDisable");
        foreach (var obj in setting_set_obj_list)
        {
            obj.SetActive(false);
        }

    }
}
