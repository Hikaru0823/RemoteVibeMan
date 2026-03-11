using UnityEngine;
//using Microsoft.VisualBasic;
using System.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Runtime.InteropServices;
//using System.Drawing;
using UnityEngine.SceneManagement;
using System.Threading;
using System.Threading.Tasks;
//using HeatMap_Calc;

public class GazeView : MonoBehaviour
{
    private const string app_path="/../YOUR_RECORD";

    // 20180412 追加　データリセット用
    public static bool Reset_Data;

    public static List<float> Eyepos_x;   //視線X座標
    public static List<float> Eyepos_y;   //視線Y座標
    List<float> GameTime = new List<float>();   //視線データ記録時のタイム
    private float timer;

    string filename, fileDate;
    int time;

    //public GameObject Canvas;
    int count;
    int countend;
    int countstop { get; set; }   //count停止用

    [SerializeField]
    private GameObject hm_canvas;
    [SerializeField]
    private GameObject line_canvas;

    private string playDate;
    private string playTime;

    //変更箇所
    public static int stagenum =0;
    //public GameObject PngNum;
    private int see = 0;
    public static List<string> PlayData = new List<string>();

    private bool debugBool;
    int heatmap_flag = 0;

#if UNITY_EDITOR && !UNITY_WEBPLAYER

    //public TextAsset presetCoordinatesFile;
    public bool usePresetCoordinates = false;
    [HideInInspector]
    public bool generatePresetCoordinates = false;
#endif

    public bool createPrimitive = false;

    private string panelNum;

    public new Camera camera;
    Vector3[] positionArray;//positon


    private void Awake()
    {
        countstop = 1;
        Reset_Data = false;
        camera = GameObject.Find("Main Camera").GetComponent<Camera>();
        hm_canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(Screen.width, Screen.height);
        line_canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(Screen.width, Screen.height);
    }

    void Start()
    {
        //スクリーンショット
        StartCoroutine(TakeScreenShot_Coroutine());
    }

    /// <summary>
    /// 初期化内容
    /// </summary>
    public void StartMethod()
    {
        //変更箇所
        playDate = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        playTime = DateTime.Now.ToString("");

        debugBool = false;
        heatmap_flag = 0;
        count = 0;
        timer = 0;
        countstop = 0;
        if(Eyepos_x != null)
        {
            Eyepos_x.Clear();
            Eyepos_y.Clear();
        }
        else
        {
            Eyepos_x = new List<float>();   //視線X座標
            Eyepos_y = new List<float>();   //視線Y座標
        }
    }

    /// <summary>
    /// ヒートマップの表示を消す
    /// </summary>
    public void ResetMethod()
    {
        hm_canvas.SetActive(false);
        line_canvas.SetActive(false);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //毎フレームのマウス座標を獲得
        if (countstop == 0)
        {
            timer += Time.deltaTime;
            GameTime.Add(timer);
            Eyepos_x.Add(Input.mousePosition.x);
            Eyepos_y.Add(Input.mousePosition.y);
            count++;
        }
    }

    //このメソッドを実行するとヒートマップを作成する
    public void HeatMapCrateing(bool which)
    {
        //StartCoroutine(CreateHeatMap());
        CreateHeatMap_Async(which);
    }

    private async void CreateHeatMap_Async(bool which)
    {
        //一秒分カットするかどうか
        if(which)
            countend = count - (int)(1f / 0.02f);
        else
            countend = count;
        Debug.Log("count" + count);
        Debug.Log("countend" + countend);
        countstop = 1;

        datacount = countend;//総データ数
        pos_calc = new int[Eyepos_x.Count, 2];
        resolution = new int[2];//解像度２次元
        resolution[0] = Screen.width;
        resolution[1] = Screen.height;
        //csvファイルへデータを吐き出す
        //Task.Run(() => EyeLog_Async());
        //Unityのやつ使うから一度こっち
        StartCoroutine(EyeLog());

        //pos_calcに値を代入
        for (i = 0; i < countend; i++)
        {
            pos_calc[i, 0] = (int)Eyepos_x[i];
            pos_calc[i, 1] = (int)Eyepos_y[i];
        }
        //ヒートマップのもとになるバイナリデータ作成
        await Task.Run(() => HeatMap_Calc_Method_Async());
        /*
        thread = new Thread(ThreadWork);
        thread.Start();
        */
        //ヒートマップの表示
        StartCoroutine(DelayMethod());
    }
    //csvファイルへデータを吐き出す
    private /*async*/ void EyeLog_Async()
    {
        //await Task.Run(() =>
        //{
        string path = Application.dataPath + app_path;
        if (!System.IO.Directory.Exists(path))
        {
            System.IO.Directory.CreateDirectory(path);
        }
        System.Text.Encoding utf8Enc = System.Text.Encoding.GetEncoding("UTF-8");
        StreamWriter sw;
        sw = new StreamWriter(path + "/" + playDate + ".csv", true, utf8Enc);
        //1行目
        sw.WriteLine("#" + "Date");
        //2行目
        sw.WriteLine(playDate);
        //3行目
        sw.Write("#" + "CreateCard");
        var GM = FindObjectOfType<GazeManager>();
        for (int i = 0; i < GM.px_time_list.Count; i++)
        {
            sw.Write(",");
            sw.Write("No." + (i + 1).ToString() + " px");
            sw.Write(",");
            sw.Write("No." + (i + 1).ToString() + " time");
        }
        sw.Write("\n");
        //4行目
        sw.Write(GM.px_time_list.Count);
        for (int i = 0; i < GM.px_time_list.Count; i++)
        {
            sw.Write(",");
            sw.Write(GM.px_time_list[i].x);
            sw.Write(",");
            sw.Write(GM.px_time_list[i].y);
        }
        sw.Write("\n");
        //5行目
        sw.WriteLine("#" + "Screen_X" + "," + "Screen_Y" + "," + "GazeDataCount");
        //6行目
        sw.WriteLine(resolution[0].ToString() + "," + resolution[1].ToString() + "," + datacount.ToString());
        //7行目
        sw.WriteLine("#" + "GameTime" + "," + "Gaze_X" + "," + "Gaze_Y");
        //8行目
        for (int j = 0; j < countend - 1; j++)
        {
            sw.Write(GameTime[j].ToString("f3"));
            sw.Write(",");
            sw.Write(Eyepos_x[j]);
            sw.Write(",");
            sw.Write(Eyepos_y[j]);
            sw.WriteLine("");
        }

        //}).ConfigureAwait(false);
    }
    private /*async*/ void HeatMap_Calc_Method_Async()
    {
        //await Task.Run(() =>
        //{
        var Heatmap_Calc_c = new HeatMap_Calc.Calc_Class();
        //変更箇所
        Heatmap_Calc_c.Calc(pos_calc, resolution, datacount, 30, true, false, false, playDate,"");
        Heatmap_Calc_c.Calc(pos_calc, resolution, datacount, 30, false, true, false, playDate,"");
        Heatmap_Calc_c.Calc(pos_calc, resolution, datacount, 30, false, false, true, playDate, "");
        heatmap_flag = 1;
        //}).ConfigureAwait(false);
    }

    #region<Ienumulator Method>

    int[,] pos_calc;
    ///	int[,] LUT;
    int[] resolution;
    int datacount;
    int i = 0;
    //csvファイルへデータを吐き出す
    IEnumerator EyeLog()
    {
        string path = Application.dataPath + app_path;
        if (!System.IO.Directory.Exists(path))
        {
            System.IO.Directory.CreateDirectory(path);
        }
        System.Text.Encoding utf8Enc = System.Text.Encoding.GetEncoding("UTF-8");
        StreamWriter sw;
        sw = new StreamWriter(path + "/" + playDate + ".csv", true, utf8Enc);
        //1行目
        sw.WriteLine("#" + "Date");
        //2行目
        sw.WriteLine(playDate);
        //3行目
        sw.Write("#" + "CreateCard");
        var GM = FindObjectOfType<GazeManager>();
        for (int i = 0; i < GM.px_time_list.Count; i++)
        {
            sw.Write(",");
            sw.Write("No." + (i+1).ToString() + " px");
            sw.Write(",");
            sw.Write("No."+(i+1).ToString() + " time");
        }
        sw.Write("\n");
        //4行目
        sw.Write(GM.px_time_list.Count);
        for(int i =0; i < GM.px_time_list.Count; i++)
        {
            sw.Write(",");
            sw.Write(GM.px_time_list[i].x);
            sw.Write(",");
            sw.Write(GM.px_time_list[i].y);
        }
        sw.Write("\n");
        //5行目
        sw.WriteLine("#" + "Screen_X" + "," + "Screen_Y" + "," + "GazeDataCount");
        //6行目
        sw.WriteLine(resolution[0].ToString() + "," + resolution[1].ToString() + "," + datacount.ToString());
        //7行目
        sw.WriteLine("#" + "GameTime" + "," + "Gaze_X" + "," + "Gaze_Y");
        //8行目
        for (int j = 0; j < countend - 1; j++)
        {
            sw.Write(GameTime[j].ToString("f3"));
            sw.Write(",");
            sw.Write(pos_calc[j, 0]);
            sw.Write(",");
            sw.Write(pos_calc[j, 1]);
            sw.WriteLine("");
        }
        sw.Flush();
        sw.Close();

        yield return null;
    }

    IEnumerator HeatMap_Calc_Method()
    {
        var Heatmap_Calc_c = new HeatMap_Calc.Calc_Class();
        //変更箇所
        Heatmap_Calc_c.Calc(pos_calc, resolution, datacount, 30, true, false, false, playDate, "");
        Heatmap_Calc_c.Calc(pos_calc, resolution, datacount, 30, false, true, false, playDate, "");
        Heatmap_Calc_c.Calc(pos_calc, resolution, datacount, 30, false, false, true, playDate, ""); heatmap_flag = 1;
        yield return null;
    }

    #endregion<Ienumulator >

    IEnumerator DelayMethod()
    {
        Texture2D heatmapImage = ReadPng(Application.dataPath + app_path + "/" + playDate + "_HM.png");
        Texture2D lineImage = ReadPng(Application.dataPath + app_path + "/" + playDate + "_Line.png");
        Sprite texture_sprite = Sprite.Create(heatmapImage, new Rect(0, 0, heatmapImage.width, heatmapImage.height), Vector2.zero);
        Sprite line_sprite = Sprite.Create(lineImage, new Rect(0, 0, lineImage.width, lineImage.height), Vector2.zero);

        hm_canvas.SetActive(true);
        line_canvas.SetActive(true);
        hm_canvas.GetComponent<Image>().sprite = texture_sprite;
        line_canvas.GetComponent<Image>().sprite = line_sprite;

        ConbineSSAndHM_Method();

        yield return null;
    }

    //バイナリデータから画像を作る処理
    #region
    public static Texture2D ReadPng(string path)
    {
        byte[] readBinary = ReadPngFile(path);

        int pos = 16; // 16バイトから開始

        int width = 0;
        for (int i = 0; i < 4; i++)
        {
            width = width * 256 + readBinary[pos++];
        }

        int height = 0;
        for (int i = 0; i < 4; i++)
        {
            height = height * 256 + readBinary[pos++];
        }

        Texture2D texture = new Texture2D(width, height);
        texture.LoadImage(readBinary);
        return texture;
    }

    static byte[] ReadPngFile(string path)
    {
        var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
        var bin = new BinaryReader(fileStream);
        byte[] values = bin.ReadBytes((int)bin.BaseStream.Length);
        bin.Close();
        return values;
    }

    /*
    static Texture ReadTexture(string path, int width, int height)
    {
        byte[] readBinary = ReadPngFile(path);

        Texture2D texture = new Texture2D(width, height);
        texture.LoadImage(readBinary);

        return texture;
    }
    */
    #endregion

    //HM+背景
    #region<<ScreenShot Method>>

    const string gazeViewSceenShot_1SecondPath = ".\\YOUR_RECORD\\";
    /// <summary>
    /// スクリーンショットを撮影
    /// </summary>
    /// <returns></returns>
    IEnumerator TakeScreenShot_Coroutine()
    {
        yield return new WaitForSeconds(1f);
        string path = gazeViewSceenShot_1SecondPath;
        if (!System.IO.Directory.Exists(path))
        {
            System.IO.Directory.CreateDirectory(path);
        }

        //変更箇所
        playDate = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        playTime = DateTime.Now.ToString("");

        gazeViewSceenShot_1Second = gazeViewSceenShot_1SecondPath  + playDate + ".png";
        ScreenCapture.CaptureScreenshot("..\\YOUR_RECORD\\" + playDate + ".png");
    }

    const string conbineSSAndHMPath = ".\\YOUR_RECORD\\";
    string gazeViewSceenShot_1Second;
    /// <summary>
    /// スクリーンショットとヒートマップを合成
    /// </summary>
    void ConbineSSAndHM_Method()
    {
        #if !UNITY_WEBGL
        var bmp1 = new System.Drawing.Bitmap(gazeViewSceenShot_1Second);
        var bmp2 = new System.Drawing.Bitmap(Application.dataPath + "/../YOUR_RECORD/" + playDate + "_HM.png");
        var g = System.Drawing.Graphics.FromImage(bmp1);
        Debug.Log("bmp1::" + bmp1.Width + ",," + bmp1.Height);
        Debug.Log("bmp2::" + bmp2.Width + ",," + bmp2.Height);
        g.DrawImage(bmp2, 0, 0, bmp2.Width, bmp2.Height);
        g.Dispose();
        bmp1.Save(conbineSSAndHMPath + playDate + "_SS_HM" + ".png", System.Drawing.Imaging.ImageFormat.Png);
        bmp1.Dispose();
        bmp2.Dispose();
        #endif
    }

    #endregion
}
