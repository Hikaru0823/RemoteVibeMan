using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MouseMoveDisplayer : MonoBehaviour
{
    [SerializeField] private GameObject MouseInput_Gauge;
    [SerializeField] private Image moveGauge;
    [SerializeField] private TextMeshProUGUI text_Threshold_Value;
    [SerializeField] private Image Filter_Image;

    public void SetActive(bool is_active)
    {
        MouseInput_Gauge.SetActive(is_active);
        moveGauge.fillAmount = 0;
        Filter_Image.enabled = !is_active;
    }

    public void SetValue(float value)
    {
        float set_value = Mathf.Clamp01(value);
        moveGauge.fillAmount = set_value;
    }

    public void Set_Threshold_Value(int threshold_value)
    {
        text_Threshold_Value.text = threshold_value.ToString();
    }
}
