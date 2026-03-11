#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public class LicenceAcseptProfileMaker : IPreprocessBuildWithReport, IPostprocessBuildWithReport
{
    const string LicenceAcceptName = "LicenceAccept";
    static string LicencePath = Application.streamingAssetsPath + "\\" + LicenceAcceptName + ".txt";
    private string baseVersion;
    private string baseLuminVersionName;
    private BuildTarget baseTarget;
    /// �r���h�O����
    public void OnPreprocessBuild(BuildReport _report)
    {
        Application.logMessageReceived += OnBuildError;
        baseVersion = PlayerSettings.bundleVersion;
        //�o�[�W�����ɓ��t��t�^����
        //PlayerSettings.bundleVersion = $"{baseVersion}.{date}";
        //�r���h����ۑ�����
        Debug.Log(LicencePath);
        try
        {
            if (!Directory.Exists(Application.streamingAssetsPath))
            {
                Directory.CreateDirectory(Application.streamingAssetsPath);
            }
            var sw = new StreamWriter(LicencePath, false, System.Text.Encoding.UTF8);
            sw.WriteLine("No");
            sw.Flush();
            sw.Close();
        }
        catch (Exception e)
        {
            Debug.Log(e);
        }
        //BayatGames.SaveGameFree.SaveGame.Save(BUILD_DATE_KEY, $"{date}");

        baseTarget = _report.summary.platform;
        /*
        //MagicLeap��Lumin.versionName���X�V
        if (baseTarget == BuildTarget.Lumin)
        {
            baseLuminVersionName = PlayerSettings.Lumin.versionName;
            PlayerSettings.Lumin.versionName = PlayerSettings.bundleVersion;
        }
        */
    }

    /// �r���h�㏈��
    public void OnPostprocessBuild(BuildReport _report)
    {
        Restore();
    }


    private void OnBuildError(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Error)
        {
            Restore();
        }
    }

    //Rollback
    private void Restore()
    {
        Application.logMessageReceived -= OnBuildError;
        /*
        //�o�[�W���������ɖ߂�
        PlayerSettings.bundleVersion = baseVersion;

        if (baseTarget == BuildTarget.Lumin)
        {
            PlayerSettings.Lumin.versionName = baseLuminVersionName;
        }
        */
        AssetDatabase.SaveAssets();
    }

    // �J�����[�h���H
    private bool isDevelopment(BuildReport report)
    {
        return (report.summary.options & BuildOptions.Development) != 0;
    }

    ///  ���s��
    ///  MagicLeap�ɂ����āAversionName�𓮓I�ɐݒ肷�邽�߂�
    ///  MagicLeapManifestBuildProcessor����Ɏ��s����������-1��ݒ肷��
    public int callbackOrder { get { return -1; } }
}

#endif
