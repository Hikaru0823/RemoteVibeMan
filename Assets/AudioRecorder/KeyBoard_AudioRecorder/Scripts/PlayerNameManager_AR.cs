using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class PlayerNameManager_AR : MonoBehaviour
{

    // 名前入力用
    public static List<char> NameList;
    public static List<GameObject> WordPadList;

    [SerializeField]
    private TMPro.TMP_InputField InputNameText;

    private int count;

    // Start is called before the first frame update
    public void Awake()
    {
        NameList = new List<char>();
        WordPadList = new List<GameObject>();
        InputNameText.text = "";
        count = NameList.Count;
        //Debug.Log("My Name : " + VariableScripts.MyName.ToString());
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(count != NameList.Count)
        {
            string s = "";
            foreach(var x in NameList)
            {
                s += x;
            }
            InputNameText.text = s;
            count = NameList.Count;
        }
    }

    public void InputFildTextChange()
    {
        NameList = InputNameText.text.ToList();
        //Debug.Log(InputNameText.caretPosition);
        InputNameText.caretPosition = NameList.Count;
    }

    public void ClickedExchangeButton_EnglishToHiragana()
    {
        string text = InputNameText.text;
        string exchange_text = WordExchangeManager.Exchange_EnglishToHiragana(text);
        var char_array = exchange_text.ToCharArray();
        NameList.Clear();
        NameList.AddRange(char_array);
        count = NameList.Count;
        InputNameText.text = exchange_text;
    }
}
