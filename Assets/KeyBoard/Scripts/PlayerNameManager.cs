using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BayatGames.SaveGameFree;
using System;

public class PlayerNameManager : MonoBehaviour
{
    private const string NAMEKEY = "PlayerName";

    // 名前入力用
    public static List<string> NameList { get; private set; }
    public static List<GameObject> WordPadList;

    [SerializeField]
    private TMPro.TMP_Text playerNameText;
    [SerializeField]
    private TMPro.TMP_Text InputNameText;

    private int count;

    // Start is called before the first frame update
    private void Awake()
    {
        NameList = new List<string>();
        WordPadList = new List<GameObject>();
        string s = SaveGame.Load(NAMEKEY, "");
        playerNameText.text = s;
        InputNameText.text = s;
        //VariableScripts.MyName = s; // 自分の名前として使う関数に代入
        for (int i = 0; i < s.Length; i++)
        {
            NameList.Add(s.Substring(i, 1));
        }
        count = NameList.Count;
        //Debug.Log("My Name : " + VariableScripts.MyName.ToString());
    }

    // Update is called once per frame
    void Update()
    {
        if (count != NameList.Count)
        {
            string s = "";
            foreach (string x in NameList)
            {
                s += x;
            }
            InputNameText.text = s;
            count = NameList.Count;
        }
    }

    public void SetInputfield(string value)
    {
        NameList.Clear();
        for (int i = 0; i < value.Length; i++)
        {
            NameList.Add(value.Substring(i, 1));
        }
        InputNameText.text = value;
    }
}
