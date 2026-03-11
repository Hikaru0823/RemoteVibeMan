using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OKDialog : MonoBehaviour
{
    [SerializeField]
    GameObject OKDialogWindow;
    [SerializeField]
    TextMeshProUGUI messageText;
    [SerializeField]
    Button okButton;

    
    public void OpenDialog(string message)
    {
        OKDialogWindow.SetActive(true);
        messageText.text = message;
        okButton.onClick.AddListener(() =>
        {
            OKDialogWindow.SetActive(false);
        });
    }

    public delegate void OnClickOKButton();

    public void OpenDialog(string message, OnClickOKButton onClickOKButton)
    {
        OKDialogWindow.SetActive(true);
        messageText.text = message;
        okButton.onClick.AddListener(() =>
        {
            onClickOKButton();
            OKDialogWindow.SetActive(false);
        });
    }
}
