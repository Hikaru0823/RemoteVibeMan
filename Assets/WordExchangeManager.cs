using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Linq;

public class WordExchangeManager : MonoBehaviour
{
    //平仮名とローマ字変換を実現するためのスクリプト

    //海外用の変換テーブル
    private static Dictionary<string, string> SpecialTable;
    private static List<string> aiueo;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(StartManager());    
    }

    IEnumerator StartManager()
    {
        yield return StartCoroutine(LoadHiraganaTable());

        foreach(var s in SpecialTable)
        {
            Debug.Log("SpacialTable: key-> " + s.Key + " s.value-> " + s.Value);
        }
    }

    /// <summary>
    /// 平仮名変換テーブルのダウンロード
    /// </summary>
    /// <returns></returns>
    IEnumerator LoadHiraganaTable()
    {
        SpecialTable = new Dictionary<string, string>();
        aiueo = new List<string>();

        var path = Application.dataPath + "/StreamingAssets/SpecialTable.txt";
        var sr = new StreamReader(path);
        int step = 0;

        List<string> key = new List<string>();
        while (!sr.EndOfStream)
        {
            string line = sr.ReadLine();
            if (step == 0)//日本語読み込み
            {
                string[] data = line.Split(',');
                key = data.ToList();
                step = 1;
            }
            else//valueの設定
            {
                if (key.Count > 3)
                {
                    string[] value = line.Split(',');
                    if (value.Length > 2)//あいうえお
                    {
                        for (int k = 0; k < key.Count; k++)
                        {
                            aiueo.Add(value[k]);
                            SpecialTable.Add(key[k], value[k]);
                        }
                    }
                    else//それ以外
                    {
                        for (int k = 0; k < key.Count; k++)
                        {
                            string combine = value[0] + aiueo[k];
                            SpecialTable.Add(key[k], combine);
                        }
                    }
                }
                else if (key.Count > 2)//やゆよ
                {
                    string[] value = line.Split(',');
                    for (int k = 0; k < key.Count; k++)
                    {
                        string combine = value[0] + aiueo[(2 * k)];
                        SpecialTable.Add(key[k], combine);
                    }
                }
                else if (key.Count > 1)//わを
                {
                    string[] value = line.Split(',');
                    for (int k = 0; k < key.Count; k++)
                    {
                        string combine = value[0] + aiueo[(4 * k)];
                        SpecialTable.Add(key[k], combine);
                    }
                }
                else//ん,っ
                {
                    string[] value = line.Split(',');
                    if (value[0] == "n")//ん
                    {
                        string combine = value[0] + value[0];
                        SpecialTable.Add(key[0], combine);
                    }
                    else
                    {
                        string combine = value[0] + aiueo[2];
                        SpecialTable.Add(key[0], combine);
                    }

                }
                step = 0;
            }
        }

        sr.Close();
        sr.Dispose();

        var sp = new Dictionary<string,string>(SpecialTable);
        SpecialTable.Clear();
        foreach(var k in sp)
        {
            SpecialTable.Add(k.Value, k.Key);
        }

        yield return null;
    }

    /// <summary>
    /// 英語をひらがなに変換する
    /// </summary>
    /// <param name="text">文字列</param>
    /// <returns></returns>
    public static string Exchange_EnglishToHiragana(string text)
    {
        string new_text = "";
        int text_length = text.Length;

        int first_index = 0;
        for(int t = 1; t <= text_length; t++)
        {
            string word = text.Substring(first_index,t-first_index);
            Debug.Log("word->" + first_index + ":" +  t + " :" + word);

            if (SpecialTable.ContainsKey(word))
            {
                new_text += SpecialTable[word];
                first_index = t;
            }
            else
            {
                if(word.Length >= 3)
                {
                    first_index = first_index + 1;
                    t = first_index;
                }
            }
        }
        return new_text;
    }


}
