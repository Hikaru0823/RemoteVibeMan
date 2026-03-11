using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using System.Text;
using System.Linq.Expressions;
using System;
using System.IO;

public class IniFileManager : MonoBehaviour
{
    //使用できなかった。
    //iniファイルより値を取り出せなかった。


    //private static string INIFile_Path = "./Assets/StreamingAssets/RemoteVibeman.ini";
    private static string INIFile_Path = "./RemoteVibeman.ini";


    public class PanelSettingInfo
    {
        public string CreatePanelNumber { get; set; }
        public string[] ImageName  { get; set; }
        public string[] WorkNumber { get; set; }
        public string[] ScaleNumber { get; set; }
        public string[] RotateNumber { get; set; }
        public string[] MoveNumber_X { get; set; }
        public string[] MoveNumber_Y { get; set; }
    }

    /// <summary>
    /// iniファイル読み込み用のAPI呼び出し
    /// </summary>
    /// <param name="lpApplicationName"></param>
    /// <param name="lpKeyName"></param>
    /// <param name="lpDefault"></param>
    /// <param name="lpReturnedstring"></param>
    /// <param name="nSize"></param>
    /// <param name="lpFileName"></param>
    /// <returns></returns>
    [DllImport("kernel32.dll")]
    private static extern int GetPrivateProfileString(
    string lpApplicationName,
    string lpKeyName,
    string lpDefault,
    StringBuilder lpReturnedstring,
    uint nSize,
    string lpFileName
        );

    /// <summary>
    /// iniファイル読み込みラッパー
    /// </summary>
    /// <param name="path"></param>
    /// <param name="section"></param>
    /// <param name="key"></param>
    /// <returns></returns>
    public static string GetIniValue(string section, string key)
    {
        StringBuilder sb = new StringBuilder(512);
        GetPrivateProfileString(section, key, string.Empty, sb, Convert.ToUInt32(sb.Capacity), INIFile_Path);
        return sb.ToString();
    }

    /// <summary>
    /// iniファイルへ書き込み
    /// </summary>
    /// <param name="lpAppName"></param>
    /// <param name="lpKeyName"></param>
    /// <param name="lpDefault"></param>
    /// <param name="lpString"></param>
    /// <param name="lpFileName"></param>
    /// <returns></returns>
    [DllImport("kernel32.dll")]
    private static extern int WritePrivateProfileString(
    string lpAppName,
    string lpKeyName,
    string lpDefault,
    string lpString,
    string lpFileName
        );

    /// <summary>
    /// iniファイル書き込みラッパー
    /// </summary>
    /// <param name="writesectionnumber"></param>
    /// <param name="key"></param>
    /// <param name="value"></param>
    public static void SetIniValue(string writesectionnumber, PanelSettingInfo psi)
    {
        var sectionname = "[section_" + writesectionnumber + "]";
        char split_string = ',';
        WritePrivateProfileString(sectionname, GetName(() => psi.CreatePanelNumber), string.Empty, psi.CreatePanelNumber, INIFile_Path);
        WritePrivateProfileString(sectionname, GetName(() => psi.ImageName), string.Empty, string.Join(split_string.ToString(),psi.ImageName), INIFile_Path);
        WritePrivateProfileString(sectionname, GetName(() => psi.WorkNumber), string.Empty, string.Join(split_string.ToString(), psi.WorkNumber), INIFile_Path);
        WritePrivateProfileString(sectionname, GetName(() => psi.ScaleNumber), string.Empty, string.Join(split_string.ToString(), psi.ScaleNumber), INIFile_Path);
        WritePrivateProfileString(sectionname, GetName(() => psi.RotateNumber), string.Empty, string.Join(split_string.ToString(), psi.RotateNumber), INIFile_Path);
        WritePrivateProfileString(sectionname, GetName(() => psi.MoveNumber_X), string.Empty, string.Join(split_string.ToString(), psi.MoveNumber_X), INIFile_Path);
        WritePrivateProfileString(sectionname, GetName(() => psi.MoveNumber_Y), string.Empty, string.Join(split_string.ToString(), psi.MoveNumber_Y), INIFile_Path);
    }

    /// <summary>
    /// プロパティの名称を取得するメソッド
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="e"></param>
    /// <returns></returns>
    public static string GetName<T>(Expression<Func<T>> e)
    {
        var member = (MemberExpression)e.Body;
        return member.Member.Name;
    }


    /// <summary>
    /// iniファイルから、設定値を読み込んでプロパティに代入する
    /// </summary>
    /// <returns></returns>
    public static IEnumerator GetPanelSettingValue(string readsectionnumber)
    {

        if (File.Exists(INIFile_Path))
        {
            Debug.Log("INI_EXIST");
        }
        else
        {
            Debug.Log("Missing_INI_File : " + INIFile_Path);
        }


        var sectionname = "[section_" + readsectionnumber + "]";
        //var sectionname = "[section_00]";
        Debug.Log("readsectionnumber" + string.Format(sectionname));
        char split_string = ',';
        var set = new PanelSettingInfo();

        yield return set.CreatePanelNumber = GetIniValue(string.Format(sectionname), "CreatePanelNumber");
        yield return set.ImageName = GetIniValue(string.Format(sectionname), GetName(() => set.ImageName)).Split(split_string);
        yield return set.WorkNumber = GetIniValue(string.Format(sectionname), GetName(() => set.WorkNumber)).Split(split_string);
        yield return set.ScaleNumber = GetIniValue(string.Format(sectionname), GetName(() => set.ScaleNumber)).Split(split_string);
        yield return set.RotateNumber = GetIniValue(string.Format(sectionname), GetName(() => set.RotateNumber)).Split(split_string);
        yield return set.MoveNumber_X = GetIniValue(string.Format(sectionname), GetName(() => set.MoveNumber_X)).Split(split_string);
        yield return set.MoveNumber_Y = GetIniValue(string.Format(sectionname), GetName(() => set.MoveNumber_Y)).Split(split_string);

        Debug.Log("CreatePanelNumber: " + GetIniValue(string.Format(sectionname), "CreatePanelNumber"));

        foreach (var p in set.ImageName)
        {
            Debug.Log("ImageName:" + p);
        }
        foreach (var p in set.WorkNumber)
        {
            Debug.Log("WorkNumber:" + p);
        }
        foreach (var p in set.ScaleNumber)
        {
            Debug.Log("ScaleNumber:" + p);
        }
        foreach (var p in set.RotateNumber)
        {
            Debug.Log("RotateNumber:" + p);
        }
        foreach (var p in set.MoveNumber_X)
        {
            Debug.Log("MoveNumber_X:" + p);
        }
        foreach (var p in set.MoveNumber_Y)
        {
            Debug.Log("MoveNumber_Y:" + p);
        }

        yield return set;

    }




}
