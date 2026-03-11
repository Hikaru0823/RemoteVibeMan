using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BayatGames.SaveGameFree;

public class EnableSlider_Management : MonoBehaviour
{
    public int value { get; private set; }

    [SerializeField]
    Slider enable_Slider;
    [SerializeField]
    TextMeshProUGUI enable_Txt;

    string name = "";

    // Start is called before the first frame update
    void Start()
    {
        enable_Slider.minValue = 0;
        enable_Slider.maxValue = 1;
        enable_Slider.wholeNumbers = true;
    }

    public void Slider_Init(string name)
    {
        this.name = name;
        this.value = SaveGame.Load<int>(this.name, 0);
        enable_Slider.value = value;
        if (this.value == 1)
        {
            //Cahnge ON
            enable_Txt.text = "On";
        }
        else
        {
            //Cahnge OFF
            enable_Txt.text = "Off";
        }
    }

    public void Slider_ValueChange()
    {
        if (enable_Slider.value == 1)
        {
            //Cahnge ON
            //this.value = 1;
            enable_Txt.text = "On";
        }
        else
        {
            //Cahnge OFF
            //this.value = 0;
            enable_Txt.text = "Off";
        }
        this.value = (int)enable_Slider.value;
        SaveGame.Save(this.name, this.value);

        Debug.Log("Enable slider Value Change");
    }

}
