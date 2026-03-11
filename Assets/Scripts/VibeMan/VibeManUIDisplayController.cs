using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VibeManUIDisplayController : MonoBehaviour
{
    [SerializeField] private Button mixCard_AddButto;

    public void mixCardAddButton_SetActive(bool is_actvie)
    {
        Color on_Color = new Color(1, 1, 1, 1);
        Color off_Color = new Color(0.5f, 0.5f, 0.5f, 1.0f);

        mixCard_AddButto.interactable = is_actvie;
        if (is_actvie)
        {
            mixCard_AddButto.GetComponent<Image>().color = on_Color;
            mixCard_AddButto.GetComponentInChildren<TextMeshProUGUI>().color = on_Color;
        }
        else
        {
            mixCard_AddButto.GetComponent<Image>().color = off_Color;
            mixCard_AddButto.GetComponentInChildren<TextMeshProUGUI>().color = off_Color;
        }
    }
}
