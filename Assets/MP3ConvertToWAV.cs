using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class MP3ConvertToWAV : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(CheckAudioFile());
    }

    IEnumerator CheckAudioFile()
    {

        string directory_path = "./YOUR_RESOURCES/SOUND_BOX/";
        string a;
        if (System.IO.Directory.Exists(directory_path))
        {
            System.IO.DirectoryInfo di = new System.IO.DirectoryInfo(directory_path);
            var files = di.EnumerateFiles("*", System.IO.SearchOption.AllDirectories);
            Debug.Log("DirectoryCount : " + files.Count());
            Debug.Log("Heresss");
            foreach (var fi in files)
            {
                a = fi.Name;
                //拡張子の削除
                string[] p = fi.Name.Split('.');
                switch (p[1])
                {
                    case "wav":
                        break;
                    case "mp3":
                        yield return StartCoroutine(Convert_mp3_to_wav(directory_path + p[0]));
                        break;
                }
            }
        }
        else
        {
            Debug.Log("NotFiles : " + directory_path);
        }
    }


    /// <summary>
    /// mp3ファイルをmp4に変換する
    /// </summary>
    /// <param name="bgmPath"></param>
    /// <returns></returns>
    public static IEnumerator Convert_mp3_to_wav(string bgmPath)
    {
        NAudio.Wave.WaveFormat format = new NAudio.Wave.WaveFormat(44100, 16, 1);
        NAudio.Wave.Mp3FileReader reader = new NAudio.Wave.Mp3FileReader(bgmPath + ".mp3");
        //NAudio.MediaFoundation.MediaType mediaType = new NAudio.MediaFoundation.MediaType(format);
        using (NAudio.Wave.WaveFormatConversionStream stream = new NAudio.Wave.WaveFormatConversionStream(format, reader))
        {
            //encoder.Encode(bgmPath + name + ".wav", reader);
            NAudio.Wave.WaveFileWriter.CreateWaveFile(bgmPath + ".wav", stream);
            //Option_Manager.Create_wavFilePath_list.Add(bgmPath + name + ".wav"); // 作成したwavを終了時に消すために作った関数やけど使ってない
        }
        yield return null;
        //MP3ファイルは削除する
        try
        {
            System.IO.File.Delete(bgmPath + ".mp3");
        }
        catch (System.IO.IOException e)
        {
            Debug.Log(e);
        }
        yield return null;
    }
}
