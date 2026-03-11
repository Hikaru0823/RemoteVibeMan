using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateDialog : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="title">タイトル</param>
    /// <param name="body">本文</param>
    /// <param name="no_button">Noボタンテキスト</param>
    /// <param name="yes_button">Yesボタンテキスト</param>
    public static void CreateDialog_Method(string title, string body, string no_button, string yes_button)
    {
        var res = (GameObject)Resources.Load("Dialog_Canvas");
        var resource = Instantiate(res);
        var texts = resource.GetComponentsInChildren<TMPro.TextMeshProUGUI>();
        var buttons = resource.GetComponentsInChildren<UnityEngine.UI.Button>();
        //タイトル
        texts[0].text = title;
        //本文
        texts[1].text = body;
        //Noボタン
        if (no_button == null)
            buttons[0].gameObject.SetActive(false);
        else
            buttons[0].GetComponentInChildren<TMPro.TextMeshProUGUI>().text = no_button;
        //Yesボタン
        if (yes_button == null)
            buttons[1].gameObject.SetActive(false);
        else
            buttons[1].GetComponentInChildren<TMPro.TextMeshProUGUI>().text = yes_button;
        //各ボタンに、処理を追加
        buttons[0].onClick.AddListener(() =>
        {
            Application.Quit();
            Destroy(resource);
        });
        buttons[1].onClick.AddListener(() =>
        {
            Application.Quit();
            Destroy(resource);
        });

    }
}
