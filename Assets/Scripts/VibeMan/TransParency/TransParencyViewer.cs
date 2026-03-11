using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TransParencyViewer : MonoBehaviour
{
    [SerializeField] private Image checkIcon;
    [SerializeField] private Image transImage;
    [SerializeField] private bool isCheckBox;
    public void setCheck(bool isCheck)
    {
        if(isCheckBox)
            checkIcon.enabled = isCheck;
        {
            if(isCheck)
                transImage.color = Color.white;
            else
                transImage.color = Color.gray;
        }
    }
}
