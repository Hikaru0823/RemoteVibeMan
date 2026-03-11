using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BayatGames.SaveGameFree;

public class EyeMoTMouse_Sensitivity : MonoBehaviour
{
    string changevalue = "sensitivity_value";
    Color color_on = new Color(1f, 127f/255f, 80f/255f);
    Color color_off = new Color(255f,255f,255f);

    Exe_Awake EA;
    [SerializeField]
    GameObject basepanel;
    [SerializeField]
    bool image_flag;
    [SerializeField]
    bool slider_flag;
    [SerializeField]
    UnityEngine.UI.Image[] images;
    [SerializeField]
    UnityEngine.UI.Slider slider;

    private void Start()
    {
        int num = SaveGame.Load(changevalue, 2);
        EA = FindObjectOfType<Exe_Awake>();
        if (image_flag)
        {
            SmoothingValue_Check(num);
        }
        if (slider_flag)
        {
            slider.value = num;
        }

        if(basepanel != null)
            basepanel.SetActive(false);
    }

    private void Update()
    {
        if (basepanel != null)
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                if (basepanel.activeSelf)
                    basepanel.SetActive(false);
                else
                    basepanel.SetActive(true);
            }
        }

    }

    //平滑化の値の同期
    public void SmoothingValue_Check(int num)
    {
        string cmdLine = "TotalChange" + ":" + num;
        Exe_Awake.cmdprocess.StandardInput.WriteLine(cmdLine);
        for (int i = 0; i < images.Length; i++)
        {
            if (i == num)
                images[i].color = color_on;
            else
                images[i].color = color_off;
        }
        SaveGame.Save(changevalue, num);
    }

    public void SmoothingValue_Check_Slider()
    {
        int num = (int)slider.value;
        string cmdLine = "TotalChange" + ":" + num;
        Exe_Awake.cmdprocess.StandardInput.WriteLine(cmdLine);
        SaveGame.Save(changevalue, num);
    }


    public void BackButton()
    {
        if (basepanel != null)
            basepanel.SetActive(false);
    }


}
