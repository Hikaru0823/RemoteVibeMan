using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Xml;
using System.Xml.Linq;
using System.Linq;
using System.Xml.Serialization;
using System.IO;
using System.Text;
using System;

public class XMLManager : MonoBehaviour
{
    //private static string panelsetting_xml_path = "./panelsetting.xml";
    private static char split_char = ',';

    public class PanelSettingInfo
    {
        public string CreatePanelNumber { get; set; }
        public string[] ImageName { get; set; }
        public string[] WorkNumber { get; set; }
        public string[] ScaleNumber { get; set; }
        public string[] RotateNumber { get; set; }
        public string[] MoveNumber_X { get; set; }
        public string[] MoveNumber_Y { get; set; }
        public string[] OpacityNumber { get; set; }
        public string[] ParticleRejectFlag { get; set; }
        public string[] ParticleNumber { get; set; }
    }

    public class FieldSetting
    {
        /*
        public bool Interaction_flag
        {   get { return Interaction_flag; }
            set { Interaction_flag = value;}
        }
        */
        public bool Interaction_flag { get; set; }
        /*
        public int Interaction_num
        {
            get { return Interaction_num; }
            set { Interaction_num = value; }
        }
        */
        public int Interaction_num { get; set; }
        public int preset_num { get; set; }
        public int create_num { get; set; }
        //private string id_num { get { return ((preset_num * 10) + create_num).ToString();  } }
    }

    public class MixCardSetting
    {
        public string[] FourImageName { get; set; }
        public string[] FourNumber { get; set; }
        public string ImageName { get; set; }
        public int ScaleNumber { get; set; }
        public int OpacityNumber { get; set; }
        public float MoveNumber_X { get; set; }
        public float MoveNumber_Y { get; set; }
        public int Pin_Number { get; set; }
        public bool IntractionReject_Flag { get; set; }
        public int IntractionNumber { get; set; }
    }

    /// <summary>
    /// プロパティの名称を取得するメソッド
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="e"></param>
    /// <returns></returns>
    public static string GetName<T>(System.Linq.Expressions.Expression<Func<T>> e)
    {
        var member = (System.Linq.Expressions.MemberExpression)e.Body;
        return member.Member.Name;
    }

    private void Awake()
    {

        var xml_path = "./YOUR_RESOURCES" + "/XML";
        try
        {
            //作成確認
            if (!Directory.Exists(xml_path))
            {
                Directory.CreateDirectory(xml_path);
            }
        }
        finally
        {
            //作成できてない場合は、メッセージボックスを表示する
            if (!Directory.Exists(xml_path))
            {
                /*
                var flag = UnityEditor.EditorUtility.DisplayDialog("エラー", "プリセットの設定ファイルを作成できませんでした。", "ゲームを終了する");
                if(flag)
                    Application.Quit();
                */
                CreateDialog.CreateDialog_Method("エラー", "プリセットの設定ファイルを作成できませんでした。",null, "ゲームを終了する");
            }
        }

        var panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + "1" + ".xml";

        try
        {
            if (!File.Exists(panelsetting_xml_path))
            {
                //XMLをデフォルトに戻す
                for (int i = 1; i <= 10; i++)
                {
                    string p = i.ToString();
                    //StartCoroutine(WriteXML_PanelSetting(p, null, false));
                    NextXMLFirstWrite(p,true);
                }
            }
        }
        finally
        {
            //作成できてない場合は、メッセージボックスを表示する
            if (!Directory.Exists(xml_path))
            {
                CreateDialog.CreateDialog_Method("エラー", "プリセットの設定ファイルを作成できませんでした。", null, "ゲームを終了する");
                /*
                var flag = UnityEditor.EditorUtility.DisplayDialog("エラー", "プリセットの設定ファイルを作成できませんでした。", "ゲームを終了する");
                if (flag)
                    Application.Quit();
                */
            }
        }

        panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/online_panelsetting_" + 1 + ".xml";
        try
        {
            if (!File.Exists(panelsetting_xml_path))
            {
                //XMLをデフォルトに戻す
                for (int i = 1; i <= 10; i++)
                {
                    string p = i.ToString();
                    //StartCoroutine(WriteXML_PanelSetting(p, null, false));
                    NextXMLFirstWrite(p, false);
                }
            }
        }
        finally
        {
            //作成できてない場合は、メッセージボックスを表示する
            if (!Directory.Exists(xml_path))
            {
                CreateDialog.CreateDialog_Method("エラー", "プリセットの設定ファイルを作成できませんでした。", null, "ゲームを終了する");
                /*
                var flag = UnityEditor.EditorUtility.DisplayDialog("エラー", "プリセットの設定ファイルを作成できませんでした。", "ゲームを終了する");
                if (flag)
                    Application.Quit();
                */
            }
        }

        XML_MixCard_First();
        XML_BackGround_First();
        XML_ShotTime_First();
        
        
        //XML_OnlineCard_First();
    }

    #region
    /// <summary>
    /// XMLに書き込む
    /// </summary>
    /// <param name="xml_path"></param>
    /// <param name="set"></param>
    public static IEnumerator WriteXML_PanelSetting(string xml_path, PanelSettingInfo set, bool defalt)
    {

        string panelsetting_xml_path;
        if (defalt)
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/DefaltData" + "/panelsetting_" + xml_path + ".xml";
        }
        else
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/panelsetting_" + xml_path + ".xml";
        }


        Debug.Log(panelsetting_xml_path);

        //var writer = XmlWriter.Create(panelsetting_xml_path);
        if (set == null)
        {
            set = new PanelSettingInfo();
            set.CreatePanelNumber = "3";
            set.ImageName = new string[4] { "ボタン", "ボタン", "ボタン", "ボタン" };
            set.WorkNumber = new string[4] { "0", "0", "0", "0" };
            set.ScaleNumber = new string[4] { "2", "2", "2", "2" };
            set.RotateNumber = new string[4] { "0", "0", "0", "0" };
            set.MoveNumber_X = new string[4] { "0", "0", "0", "0" };
            set.MoveNumber_Y = new string[4] { "0", "0", "0", "0" };

        }

        var xml_serializer = new XmlSerializer(typeof(PanelSettingInfo));

        var sw = new StreamWriter(panelsetting_xml_path, false, Encoding.UTF8);

        xml_serializer.Serialize(sw, set);

        sw.Flush();
        sw.Close();
        sw.Dispose();        

        yield return "XML_Writing_OK";

    }

    /// <summary>
    /// XMLを読み込む
    /// </summary>
    /// <param name="xml_path"></param>
    /// <param name="set"></param>
    public static IEnumerator ReadXML_PanelSetting(string xml_path, bool defalt)
    {
        string panelsetting_xml_path;
        if (defalt)
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/DefaltData" + "/panelsetting_" + xml_path + ".xml";
        }
        else
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/panelsetting_" + xml_path + ".xml";
        }


        if (System.IO.File.Exists(panelsetting_xml_path))
        {
            Debug.Log("Exist" + panelsetting_xml_path);

            var xml_serializer = new XmlSerializer(typeof(PanelSettingInfo));
            StreamReader sr;
            yield return sr = new StreamReader(panelsetting_xml_path, Encoding.UTF8);
            PanelSettingInfo set;
            yield return set = (PanelSettingInfo)xml_serializer.Deserialize(sr);

            sr.Close();
            sr.Dispose();

            yield return set;
        }
        else
        {
            yield return null;
        }
    }

    #endregion

    private void NextXMLFirstWrite(string xml_path, bool local)
    {
        string preset_name = "プリセット_";
        if (xml_path != "10")
            preset_name = preset_name + "0" + xml_path;
        else
            preset_name = preset_name + xml_path;
        string panelsetting_xml_path = "";
        if (local)
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + xml_path + ".xml";
        }
        else
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/online_panelsetting_" + xml_path + ".xml";
        }

        var xdoc = XMLDocment_Profile(preset_name);

        xdoc.Save(panelsetting_xml_path);
    }

    private XDocument XMLDocment_Profile(string preset_name)
    {
        var xdoc = new XDocument(new XDeclaration("1.0", "utf-8", null)
            , new XComment("PresetData")
            , new XElement(
                "DataPreSet"
                , new XElement(
                    "CreatePanelNumber"
                    , new XAttribute("id", "0")
                    , new XElement("ImageName", "ボタン")
                    , new XElement("WorkNumber", "0")
                    , new XElement("ScaleNumber", "2")
                    , new XElement("RotateNumber", "0")
                    , new XElement("MoveNumber_X", "0")
                    , new XElement("MoveNumber_Y", "0")
                    , new XElement("OpacityNumber", "0")
                    , new XElement("Name", preset_name)
                    , new XElement("IntractionRejectFlag", "false")
                    , new XElement("IntractionNumber", "0")
                )
                , new XElement(
                    "CreatePanelNumber"
                    , new XAttribute("id", "1")
                    , new XElement("ImageName", "ボタン,ボタン")
                    , new XElement("WorkNumber", "0,0")
                    , new XElement("ScaleNumber", "2,2")
                    , new XElement("RotateNumber", "0,0")
                    , new XElement("MoveNumber_X", "0,0")
                    , new XElement("MoveNumber_Y", "0,0")
                    , new XElement("OpacityNumber", "0,0")
                    , new XElement("Name", preset_name)
                    , new XElement("IntractionRejectFlag", "false,false")
                    , new XElement("IntractionNumber", "0,0")
                )
                , new XElement(
                    "CreatePanelNumber"
                    , new XAttribute("id", "2")
                    , new XElement("ImageName", "ボタン,ボタン,ボタン")
                    , new XElement("WorkNumber", "0,0,0")
                    , new XElement("ScaleNumber", "2,2,2")
                    , new XElement("RotateNumber", "0,0,0")
                    , new XElement("MoveNumber_X", "0,0,0")
                    , new XElement("MoveNumber_Y", "0,0,0")
                    , new XElement("OpacityNumber", "0,0,0")
                    , new XElement("Name", preset_name)
                    , new XElement("IntractionRejectFlag", "false,false,false")
                    , new XElement("IntractionNumber", "0,0,0")
                )
                , new XElement(
                    "CreatePanelNumber"
                    , new XAttribute("id", "3")
                    , new XElement("ImageName", "ボタン,ボタン,ボタン,ボタン")
                    , new XElement("WorkNumber", "0,0,0,0")
                    , new XElement("ScaleNumber", "2,2,2,2")
                    , new XElement("RotateNumber", "0,0,0,0")
                    , new XElement("MoveNumber_X", "0,0,0,0")
                    , new XElement("MoveNumber_Y", "0,0,0,0")
                    , new XElement("OpacityNumber", "0,0,0,0")
                    , new XElement("Name", preset_name)
                    , new XElement("IntractionRejectFlag", "false,false,false,false")
                    , new XElement("IntractionNumber", "0,0,0,0")
                )
                , new XElement(
                    "CreatePanelNumber"
                    , new XAttribute("id", "4")
                    , new XElement("ImageName", "ボタン,ボタン,ボタン,ボタン,ボタン,ボタン")
                    , new XElement("WorkNumber", "0,0,0,0,0,0")
                    , new XElement("ScaleNumber", "2,2,2,2,2,2")
                    , new XElement("RotateNumber", "0,0,0,0,0,0")
                    , new XElement("MoveNumber_X", "0,0,0,0,0,0")
                    , new XElement("MoveNumber_Y", "0,0,0,0,0,0")
                    , new XElement("OpacityNumber", "0,0,0,0,0,0")
                    , new XElement("Name", preset_name)
                    , new XElement("IntractionRejectFlag", "false,false,false,false,false,false")
                    , new XElement("IntractionNumber", "0,0,0,0,0,0")
                )
                , new XElement(
                    "CreatePanelNumber"
                    , new XAttribute("id", "5")
                    , new XElement("ImageName", "ボタン,ボタン,ボタン,ボタン,ボタン,ボタン,ボタン,ボタン")
                    , new XElement("WorkNumber", "0,0,0,0,0,0,0,0")
                    , new XElement("ScaleNumber", "2,2,2,2,2,2,2,2")
                    , new XElement("RotateNumber", "0,0,0,0,0,0,0,0")
                    , new XElement("MoveNumber_X", "0,0,0,0,0,0,0,0")
                    , new XElement("MoveNumber_Y", "0,0,0,0,0,0,0,0")
                    , new XElement("OpacityNumber", "0,0,0,0,0,0,0,0")
                    , new XElement("Name", preset_name)
                    , new XElement("IntractionRejectFlag", "false,false,false,false,false,false,false,false")
                    , new XElement("IntractionNumber", "0,0,0,0,0,0,0,0")
                )
            )
        );

        return xdoc;
    }

    public static IEnumerator NextXMLWrite(string xml_path, PanelSettingInfo set, string create_num, bool local)
    {
        string split_string = ",";
        string panelsetting_xml_path = "";
        if (local)
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + xml_path + ".xml";
        }
        else
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/online_panelsetting_" + xml_path + ".xml";
        }
        var xml = XDocument.Load(panelsetting_xml_path);
        var data_element = xml.Element("DataPreSet");
        //個別要素抽出
        var element = data_element.Elements("CreatePanelNumber").Where(x => x.Attribute("id").Value == create_num).Elements();//Select(x => x.Attribute("id").Value == create_num);//Where(x => x.Attribute("id").Value == create_num);
        //どの要素を変更するか
        element.ElementAt(0).Value = string.Join(split_string, set.ImageName);
        element.ElementAt(1).Value = string.Join(split_string, set.WorkNumber);
        element.ElementAt(2).Value = string.Join(split_string, set.ScaleNumber);
        element.ElementAt(3).Value = string.Join(split_string, set.RotateNumber);
        element.ElementAt(4).Value = string.Join(split_string, set.MoveNumber_X);
        element.ElementAt(5).Value = string.Join(split_string, set.MoveNumber_Y);
        element.ElementAt(6).Value = string.Join(split_string, set.OpacityNumber);
        //element.ElementAt(7).Value = プリセットの名前、別メソッドにあり。
        element.ElementAt(8).Value = string.Join(split_string, set.ParticleRejectFlag);
        element.ElementAt(9).Value = string.Join(split_string, set.ParticleNumber);
        //element.ElementAt(10).Value = 背景の名前、別メソッドにあり。
        //保存
        xml.Save(panelsetting_xml_path);

        yield return "XML_Writing_OK_--" + local;
    }

    public static IEnumerator NextXMLRead(string xml_path, string create_num, bool local)
    {
        string panelsetting_xml_path = "";
        if (local)
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + xml_path + ".xml";
        }
        else
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/online_panelsetting_" + xml_path + ".xml";
        }

        if (System.IO.File.Exists(panelsetting_xml_path))
        {
            Debug.Log("Exist" + panelsetting_xml_path);
            var xml = XDocument.Load(panelsetting_xml_path);
            var data_element = xml.Element("DataPreSet");
            Debug.Log(create_num);
            //個別要素抽出
            var elements = data_element.Elements("CreatePanelNumber").Where(x => x.Attribute("id").Value == create_num);//Select(x => x.Attribute("id").Value == create_num);//Where(x => x.Attribute("id").Value == create_num);
            var element = elements.Elements();

            foreach (var e in element)
            {
                Debug.Log(e);
            }

            //var elements = data_element.Attribute(create_num);

            PanelSettingInfo set = new PanelSettingInfo();
            yield return set.CreatePanelNumber = create_num;
            yield return set.ImageName = ((string)element.ElementAt(0)).Split(',');
            yield return set.WorkNumber = ((string)element.ElementAt(1)).Split(',');
            yield return set.ScaleNumber = ((string)element.ElementAt(2)).Split(',');
            yield return set.RotateNumber = ((string)element.ElementAt(3)).Split(',');
            yield return set.MoveNumber_X = ((string)element.ElementAt(4)).Split(',');
            yield return set.MoveNumber_Y = ((string)element.ElementAt(5)).Split(',');
            yield return set.OpacityNumber = ((string)element.ElementAt(6)).Split(',');
            //element.ElementAt(7).Value = プリセットの名前、別メソッドにあり。
            Debug.Log(element.Count());
            //なかった時に追記する処理
            if(element.Count() == 8)
            {
                string value = "false";
                int length = set.OpacityNumber.Length-1;
                for(int i = 0; i < length; i++)
                {
                    value = value + ",false";
                }
                var elem = new XElement("IntractionRejectFlag", value);
                elements.First().Add(elem);
                yield return set.ParticleRejectFlag = value.Split(',');
                value = "0";
                for (int i = 0; i < length; i++)
                {
                    value = value + ",0";
                }
                elem = new XElement("IntractionNumber", value);
                elements.First().Add(elem);
                yield return set.ParticleNumber = value.Split(',');
                xml.Save(panelsetting_xml_path);
                Debug.Log("None");
            }
            else
            {
                yield return set.ParticleRejectFlag = ((string)element.ElementAt(8)).Split(',');
                yield return set.ParticleNumber = ((string)element.ElementAt(9)).Split(',');
            }

            yield return set;
        }
        else
        {
            yield return null;
        }
    }

    /// <summary>
    /// XMLのドロップダウンの名前を確認する
    /// </summary>
    /// <returns></returns>
    public static IEnumerator NextXML_PreSetNameRead_First(string create_num, bool local)
    {
        var preset_name_string = new List<string>(10) { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10" };
        var dir_path = "./YOUR_RESOURCES" + "/XML";
        var presetname_list = new List<string>();
        if (Directory.Exists(dir_path))
        {
            //var di = new DirectoryInfo(dir_path);
            //var serch_extention = new string[1] { "xml" };
            //var files = di.EnumerateFiles("new", SearchOption.TopDirectoryOnly).ToList();
            //int len = files.Count();
            //Debug.Log("len:" + len);
            for (int i = 0; i < 10; i++)
            {
                string panelsetting_xml_path = "";
                if (local)
                {
                    panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + (i+1) + ".xml";
                }
                else
                {
                    panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/online_panelsetting_" + (i + 1) + ".xml";
                }
                var xml = XDocument.Load(panelsetting_xml_path);
                var data_element = xml.Element("DataPreSet");
                //個別要素抽出
                var element = data_element.Elements("CreatePanelNumber").Where(x => x.Attribute("id").Value == create_num).Elements();
                bool f = false;
                foreach(var l in element)
                {
                    if (l.ToString().Contains("<Name>"))
                    {
                        f = true;
                        Debug.Log("Exist_Name");
                    }
                }
                if (!f)
                {
                    //Nameがない人用
                    var elem = new XElement("Name","プリセット_" + preset_name_string[i]);
                    element.First().Add(elem);
                    presetname_list.Add(preset_name_string[i]);
                    xml.Save(panelsetting_xml_path);
                    Debug.Log("None");
                }
                else
                {
                    //個別要素抽出
                    if ((string)element.ElementAt(7) == "")
                    {
                        presetname_list.Add("プリセット_" + preset_name_string[i]);
                    }
                    else
                    {
                        presetname_list.Add((string)element.ElementAt(7));
                    }
                }
                //Debug.Log("name:" + files[i].Name + "preset_name:" + (string)element.ElementAt(0));
            }
            yield return presetname_list;
        }
        else
        {
            yield return null;
        }
    }

    /// <summary>
    /// プリセットの名前を変更する
    /// </summary>
    /// <param name="xml_path"></param>
    /// <param name="create_num"></param>
    /// <param name="preset_name"></param>
    /// <returns></returns>
    public static IEnumerator NextXML_PreSetNameWrite(string xml_path, string preset_name, string create_num, bool local)
    {
        string panelsetting_xml_path = "";
        if (local)
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + xml_path + ".xml";
        }
        else
        {
            panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/online_panelsetting_" + xml_path + ".xml";
        }
        var xml = XDocument.Load(panelsetting_xml_path);
        var data_element = xml.Element("DataPreSet");
        //個別要素抽出
        var element = data_element.Elements("CreatePanelNumber").Where(x => x.Attribute("id").Value == create_num).Elements();
        //どの要素を変更するか
        element.ElementAt(7).Value = preset_name;
        //保存
        xml.Save(panelsetting_xml_path);

        yield return preset_name;
    }

    /*
    /// <summary>
    /// XMLの背景の名前を確認する
    /// </summary>
    /// <returns></returns>
    public static IEnumerator NextXML_BackGroundNameRead_First(string preset_num ,string create_num)
    {
        Debug.Log("Check_" + preset_num + "_" + create_num);
        var dir_path = "./YOUR_RESOURCES" + "/XML";
        var presetname_list = new List<string>();
        var name = "デフォルト";
        if (Directory.Exists(dir_path))
        {
            var panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + preset_num + ".xml";
            var xml = XDocument.Load(panelsetting_xml_path);
            var data_element = xml.Element("DataPreSet");
            //個別要素抽出
            var element = data_element.Elements("CreatePanelNumber").Where(x => x.Attribute("id").Value == create_num).Elements();
            bool f = false;
            foreach (var l in element)
            {
                if (l.ToString().Contains("<BackGroundName>"))
                {
                    f = true;
                    Debug.Log("Exist_Name");
                }
            }
            if (!f)
            {
                try
                {   
                    //Nameがない人用
                    var elem = new XElement("BackGroundName", "デフォルト");
                    element.First().Add(elem);
                    xml.Save(panelsetting_xml_path);
                    Debug.Log("None");
                }
                catch(Exception e)
                {
                    Debug.Log(e);
                }
            }
            else
            {
                name = (string)element.ElementAt(10);
            }

            yield return name;
        }
        else
        {
            yield return name;
        }
    }

    /// <summary>
    /// 背景の名前を変更する
    /// </summary>
    /// <param name="xml_path"></param>
    /// <param name="create_num"></param>
    /// <param name="preset_name"></param>
    /// <returns></returns>
    public static IEnumerator NextXML_BackGroundNameWrite(string preset_num, string create_num, string background_name)
    {
        var panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + preset_num+ ".xml";
        var xml = XDocument.Load(panelsetting_xml_path);
        var data_element = xml.Element("DataPreSet");
        //個別要素抽出
        var element = data_element.Elements("CreatePanelNumber").Where(x => x.Attribute("id").Value == create_num).Elements();

        bool f = false;
        foreach (var l in element)
        {
            if (l.ToString().Contains("<BackGroundName>"))
            {
                f = true;
                Debug.Log("Exist_Name");
            }
        }
        if (!f)
        {
            try
            {
                //Nameがない人用
                var elem = new XElement("BackGroundName", "デフォルト");
                element.First().Add(elem);
                xml.Save(panelsetting_xml_path);
                Debug.Log("None");
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }
        else
        {
            //どの要素を変更するか
            element.ElementAt(10).Value = background_name;
            //保存
            xml.Save(panelsetting_xml_path);
        }

        yield return null;
    }
    */

    public static IEnumerator XML_Copy_Exchange(string copy_1, string copy_2, bool local)
    {
        string result="";
        var copy_1_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + copy_1 + ".xml";
        var copy_2_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + copy_2 + ".xml";
        if(!local)
        {
            copy_1_path = "./YOUR_RESOURCES" + "/XML" + "/online_panelsetting_" + copy_1 + ".xml";
            copy_2_path = "./YOUR_RESOURCES" + "/XML" + "/online_panelsetting_" + copy_2 + ".xml";
        }
        Debug.Log("copy_1_path: " + copy_1_path);
        Debug.Log("copy_1_path: " + copy_2_path);
        var copy_onetime_path = "./YOUR_RESOURCES" + "/XML" + "/new_panelsetting_" + "onetime" + ".xml";
        if (File.Exists(copy_1_path))
        {
            try
            {
                File.Copy(copy_1_path, copy_onetime_path);
            }
            catch(Exception e)
            {
                result = "Error";
            }
            finally
            {
                if (File.Exists(copy_2_path))
                {
                    try
                    {
                        File.Delete(copy_1_path);
                    }
                    catch (Exception e)
                    {
                        result = "Error";
                    }
                    finally
                    {
                        try
                        {
                            File.Copy(copy_2_path, copy_1_path);
                        }
                        catch (Exception e)
                        {
                            result = "Error";
                        }
                        finally
                        {
                            if (File.Exists(copy_2_path))
                            {
                                try
                                {
                                    File.Delete(copy_2_path);
                                }
                                catch (Exception e)
                                {
                                    result = "Error";
                                }
                                finally
                                {
                                    try
                                    {
                                        File.Copy(copy_onetime_path, copy_2_path);
                                    }
                                    catch (Exception e)
                                    {
                                        result = "Error";
                                    }
                                    finally
                                    {
                                        try
                                        {
                                            File.Delete(copy_onetime_path);
                                        }
                                        catch (Exception e)
                                        {
                                            result = "Error";
                                        }
                                        finally
                                        {
                                            result = "Complete";
                                        }
                                    }
                                }
                            }
                        }                
                    }
                }
            }
        }
        yield return result;
    }

    #region<FieldSetting>
    private static string fieldsetting_save_path = "./YOUR_RESOURCES" + "/XML" + "/field_settings.xml";
    public static FieldSetting _fildsetting;
    public static IEnumerator XML_FieldSetting_First(int preset_num, int create_num)
    {
        int id_num = (preset_num * 10) + create_num;
        Debug.Log("id_num:"+id_num);
        _fildsetting = new FieldSetting();
        _fildsetting.create_num = create_num;
        _fildsetting.preset_num = preset_num;

        if (!File.Exists(fieldsetting_save_path))
        {
            //新規作成
            var xdoc = new XDocument(new XDeclaration("1.0", "utf-8", null)
                , new XComment("Preset_FildData")
                , new XElement(
                    "SettingPreSet"
                    , new XElement(
                         "Intraction"
                        , new XAttribute("id", id_num.ToString())
                        , new XElement("Interaction_flag", false)
                        , new XElement("Interaction_num", 0)
                    )
                )
            );

            xdoc.Save(fieldsetting_save_path);
            //class
            _fildsetting.Interaction_flag = false;
            _fildsetting.Interaction_num = 0;
        }
        else
        {
            var xdoc = XDocument.Load(fieldsetting_save_path);
            var elements = xdoc.Elements("SettingPreSet");
            var attribute = elements.Elements("Intraction").Where(x => x.Attribute("id").Value == id_num.ToString());
            Debug.Log("attribute:" + attribute.Count());
            if (attribute.Count() == 0)
            {
                //新規追記
                var doc = new XElement(
                            "Intraction"
                                , new XAttribute("id", id_num.ToString())
                                , new XElement("Interaction_flag", false)
                                , new XElement("Interaction_num", 0)
                    );

                //xdoc.Add(doc);
                xdoc.Elements().First().Add(doc);
                xdoc.Save(fieldsetting_save_path);
                //class
                _fildsetting.Interaction_flag = false;
                _fildsetting.Interaction_num = 0;
            }
            else
            {
                //読み込み
                var values = attribute.Elements();
                //class
                _fildsetting.Interaction_flag = System.Convert.ToBoolean(values.ElementAt(0).Value);
                _fildsetting.Interaction_num = int.Parse(values.ElementAt(1).Value);
            }
        }

        yield return null;
    }

    public static void XML_FieldSetting_Write()
    {
        Debug.Log("XML_FieldSetting_Write");
        int id_num = (_fildsetting.preset_num * 10) + _fildsetting.create_num;
        var xdoc = XDocument.Load(fieldsetting_save_path);
        var elements = xdoc.Elements("SettingPreSet");
        var attribute = elements.Elements("Intraction").Where(x => x.Attribute("id").Value == id_num.ToString());
        //読み込み
        var values = attribute.Elements();
        values.ElementAt(0).Value = _fildsetting.Interaction_flag.ToString();
        values.ElementAt(1).Value = _fildsetting.Interaction_num.ToString();

        xdoc.Save(fieldsetting_save_path);
    }

    #endregion

    #region<MixCardSetting>
    private static string mixcard_save_path="./YOUR_RESOURCES" + "/XML" + "/mixcard_settings.xml";
    private static void XML_MixCard_First()
    {

        //すでに存在しているかを確認する
        if (!File.Exists(mixcard_save_path))
        {
            var xdoc = new XDocument(new XDeclaration("1.0", "utf-8", null)
                , new XElement("MixCard"
                    , new XComment("MixCard_Data")
                    , new XElement(
                        "Mix"
                        , new XComment("DataSample_XML")
                        , new XAttribute("id", "99")
                        , new XElement("Data"
                            , new XAttribute("num", "99")
                            , new XElement("FourImage", "")
                            , new XElement("FourNum", "")
                            , new XElement("SelectImage", "")
                            , new XElement("SelectScale", "")
                            , new XElement("SelectOpacity", "")
                            , new XElement("MoveNumber_X", "")
                            , new XElement("MoveNumber_Y", "")
                            , new XElement("Pin_Number", "")
                            , new XElement("IntractionReject_Flag", "")
                            , new XElement("IntractionNumber", "")
                        )
                    )
                )
            );

            xdoc.Save(mixcard_save_path);
        }

    }

    /// <summary>
    /// 新規追記
    /// </summary>
    /// <param name="preset_num"></param>
    /// <param name="create_num"></param>
    /// <param name="mixcard_num"></param>
    /// <param name="mixcard"></param>
    public static MixCardSetting XML_MixCard_AddWrite(int preset_num, int create_num, int mixcard_num, MixCardSetting mixcard)
    {
        var xdoc = XDocument.Load(mixcard_save_path);
        int id_num = (preset_num * 10) + create_num;
        //カード番号に重複があるか確認する
        var num_key_list = new List<string>(); 
        var elements = xdoc.Element("MixCard").Elements("Mix").Where(x => x.Attribute("id").Value == id_num.ToString());
        var attributes = elements.Elements("Data");
        foreach(var e in attributes)
        {
            Debug.Log("e.Attribute(num).Value" + e.Attribute("num").Value);
            num_key_list.Add(e.Attribute("num").Value);
        }
        if (num_key_list.Contains(mixcard_num.ToString()))
        {
            int k = 4;
            while (true)
            {
                k++;
                if (!num_key_list.Contains(k.ToString()))
                {
                    mixcard_num = k;
                    break;
                }
            }
        }
        //----------------------------------
        if (elements.Count() == 0)
        {
            var ele = new XElement("Mix"
            , new XAttribute("id", (preset_num * 10 + create_num).ToString())
            , new XElement("Data"
                , new XAttribute("num", mixcard_num.ToString())
                , new XElement("FourImage", "null,null,null,null")
                , new XElement("FourNum", "9,9,9,9")
                , new XElement("SelectImage", "Mix")
                , new XElement("SelectScale", 2)
                , new XElement("SelectOpacity", 0)
                , new XElement("MoveNumber_X", 0)
                , new XElement("MoveNumber_Y", 0)
                , new XElement("Pin_Number", mixcard_num)
                , new XElement("IntractionReject_Flag", false)
                , new XElement("IntractionNumber", 0)
                )
            );
            xdoc.Elements().First().Add(ele);
        }
        else
        {
            var ele = new XElement("Data"
                , new XAttribute("num", mixcard_num.ToString())
                , new XElement("FourImage", "null,null,null,null")
                , new XElement("FourNum", "9,9,9,9")
                , new XElement("SelectImage", "Mix")
                , new XElement("SelectScale", 2)
                , new XElement("SelectOpacity", 0)
                , new XElement("MoveNumber_X", 0)
                , new XElement("MoveNumber_Y", 0)
                , new XElement("Pin_Number", mixcard_num)
                , new XElement("IntractionReject_Flag", false)
                , new XElement("IntractionNumber", 0)
            );
            elements.First().Add(ele);
        }



        xdoc.Save(mixcard_save_path);

        mixcard.FourImageName = new string[4] { "null", "null" , "null", "null"};
        mixcard.FourNumber = new string[4] { "9", "9", "9", "9" };
        mixcard.ImageName = "Mix";
        mixcard.ScaleNumber = 2;
        mixcard.OpacityNumber = 0;
        mixcard.MoveNumber_X = 0;
        mixcard.MoveNumber_Y = 0;
        mixcard.Pin_Number = mixcard_num;
        mixcard.IntractionReject_Flag = false;
        mixcard.IntractionNumber = 0;

        return mixcard;
    }
    /// <summary>
    /// 上書き
    /// </summary>
    /// <param name="preset_num"></param>
    /// <param name="create_num"></param>
    /// <param name="mixcard_num"></param>
    /// <param name="mixcard"></param>
    public static void XML_MixCard_Write(int preset_num, int create_num, int mixcard_num, MixCardSetting mixcard)
    {
        var xdoc = XDocument.Load(mixcard_save_path);
        int id_num = (preset_num * 10) + create_num;
        //個別要素抽出
        Debug.Log("id_num.ToString()" + id_num.ToString());

        var elements = xdoc.Element("MixCard").Elements("Mix").Where(x => x.Attribute("id").Value == (id_num.ToString()));
        var element = elements.Elements("Data").Where(x => x.Attribute("num").Value == mixcard_num.ToString()).Elements();
        //var element = elements.Elements("_" + mixcard_num.ToString());

        Debug.Log("id_num" + id_num);
        Debug.Log("elements.Count() " + elements.Count());
        Debug.Log("element.Count() " + element.Count());
        Debug.Log("element(0).Value() " + element.ElementAt(0).Value);

        element.ElementAt(0).Value = string.Join(",",mixcard.FourImageName);
        element.ElementAt(1).Value = string.Join(",", mixcard.FourNumber);
        element.ElementAt(2).Value = mixcard.ImageName;
        element.ElementAt(3).Value = mixcard.ScaleNumber.ToString();
        element.ElementAt(4).Value = mixcard.OpacityNumber.ToString();
        element.ElementAt(5).Value = mixcard.MoveNumber_X.ToString();
        element.ElementAt(6).Value = mixcard.MoveNumber_Y.ToString();
        element.ElementAt(7).Value = mixcard.Pin_Number.ToString();
        element.ElementAt(8).Value = mixcard.IntractionReject_Flag.ToString();
        element.ElementAt(9).Value = mixcard.IntractionNumber.ToString();
        xdoc.Save(mixcard_save_path);

    }
    /// <summary>
    /// 読み込み
    /// </summary>
    /// <param name="preset_num"></param>
    /// <param name="create_num"></param>
    /// <param name="mixcard_num"></param>
    /// <param name="mixcard"></param>
    /// <returns></returns>
    public static List<MixCardSetting> XML_MixCard_Read(int preset_num, int create_num)
    {
        Debug.Log("XML_MixCard_Read");

        var xdoc = XDocument.Load(mixcard_save_path);
        int id_num = (preset_num * 10) + create_num;
        Debug.Log("id_num " + id_num);
        //個別要素抽出
        var Elements = xdoc.Element("MixCard").Elements("Mix").Where(x => x.Attribute("id").Value == (id_num.ToString()));
        var elements = Elements.Elements("Data");

        Debug.Log("elements.Count() " + elements.Count());
        var mixcard_list = new List<MixCardSetting>();
        //全てのmixカード要素を取り出す
        foreach (var element in elements)
        {
            var values = element.Elements();
            var mixcard = new MixCardSetting();
            Debug.Log("values(0).Value() " + values.ElementAt(0));
            mixcard.FourImageName = ((string)values.ElementAt(0)).Split(',');
            mixcard.FourNumber = ((string)values.ElementAt(1)).Split(',');
            mixcard.ImageName = (string)values.ElementAt(2);
            mixcard.ScaleNumber = (int)values.ElementAt(3);
            mixcard.OpacityNumber = (int)values.ElementAt(4);
            mixcard.MoveNumber_X = (float)values.ElementAt(5);
            mixcard.MoveNumber_Y = (float)values.ElementAt(6);
            mixcard.Pin_Number = (int)values.ElementAt(7);
            mixcard.IntractionReject_Flag = System.Convert.ToBoolean((string)values.ElementAt(8));
            mixcard.IntractionNumber = (int)values.ElementAt(9);
            mixcard_list.Add(mixcard);
        }
        return mixcard_list;
    }

    public static void XML_MixCard_Remove(int preset_num , int create_num, int mixcard_num)
    {
        Debug.Log("XML_MixCard_Remove");
        int id_num = (preset_num * 10) + create_num;
        var xdoc = XDocument.Load(mixcard_save_path);
        var elements = xdoc.Element("MixCard").Elements("Mix").Where(x => x.Attribute("id").Value == (id_num.ToString()));
        var element = elements.Elements("Data").Where(x => x.Attribute("num").Value == mixcard_num.ToString());
        element.Remove();

        xdoc.Save(mixcard_save_path);
    }

    #endregion

    #region<BackGroundSetting>
    private static string background_save_path = "./YOUR_RESOURCES" + "/XML" + "/background_settings.xml";
    private static void XML_BackGround_First()
    {

        //すでに存在しているかを確認する
        if (!File.Exists(background_save_path))
        {
            var xdoc = new XDocument(new XDeclaration("1.0", "utf-8", null)
                , new XElement("BackGround"
                    , new XElement(
                        "BackGround_Data"
                       , new XAttribute("id", "99")
                       , new XElement("BackGroundName", "デフォルト")
                    )
                )
            );
            xdoc.Save(background_save_path);
        }

    }

    /// <summary>
    /// 上書き
    /// </summary>
    /// <param name="preset_num"></param>
    /// <param name="create_num"></param>
    /// <param name="mixcard_num"></param>
    /// <param name="mixcard"></param>
    public static void XML_BackGround_Write(int preset_num, int create_num, string background_name)
    {
        var xdoc = XDocument.Load(background_save_path);
        int id_num = (preset_num * 10) + create_num;
        //個別要素抽出
        Debug.Log("id_num.ToString()" + id_num.ToString());

        var Element = xdoc.Element("BackGround");
        var elements = Element.Elements("BackGround_Data").Where(x => x.Attribute("id").Value == (id_num.ToString()));
        /*
        Debug.Log("pp:"+elements.Count());
        Debug.Log("pp:" + elements.ElementAt(0));
        Debug.Log("pp:" + elements.Elements("BackGroundName"));
        Debug.Log("pp:" + elements.Elements("BackGroundName").ElementAt(0));
        */
        elements.Elements("BackGroundName").ElementAt(0).Value = background_name;
        xdoc.Save(background_save_path);

    }
    /// <summary>
    /// 読み込み
    /// </summary>
    /// <param name="preset_num"></param>
    /// <param name="create_num"></param>
    /// <param name="mixcard_num"></param>
    /// <param name="mixcard"></param>
    /// <returns></returns>
    public static string XML_BackGround_Read(int preset_num, int create_num)
    {
        Debug.Log("XML_MixCard_Read");
        var xdoc = XDocument.Load(background_save_path);
        int id_num = (preset_num * 10) + create_num;
        Debug.Log("id_num " + id_num);
        //個別要素抽出
        var Elements = xdoc.Element("BackGround").Elements("BackGround_Data").Where(x => x.Attribute("id").Value == (id_num.ToString()));
        bool f = false;
        foreach (var l in Elements)
        {
            if (l.ToString().Contains("<BackGroundName>"))
            {
                f = true;
                Debug.Log("Exist_Name");
            }
        }
        if (f)
        {
            Debug.Log("Read_0");
            Debug.Log("elements.Count() " + Elements.Count());
            Debug.Log("(string)Elements.ElementAt(0).Value:" + (string)Elements.ElementAt(0).Value);
            return (string)Elements.ElementAt(0).Value;
        }
        else
        {
            Debug.Log("Read_1");
            var e = xdoc.Elements("BackGround");
            var elem = new XElement(
                        "BackGround_Data"
                        , new XAttribute("id", id_num.ToString())
                        , new XElement("BackGroundName", "デフォルト")
                    );
            e.First().Add(elem);
            xdoc.Save(background_save_path);
            return "デフォルト";
        }
    }
    #endregion

    #region<OnlineXMLSetting>
    /*
    static string online_panelsetting_xml_path = "./YOUR_RESOURCES" + "/XML" + "/online_panelsetting_" + ".xml";
    private void XML_OnlineCard_First()
    {
        try
        {
            if (!File.Exists(online_panelsetting_xml_path))
            {
                var xdoc = XMLDocment_Profile("オンライン");
                xdoc.Save(background_save_path);
            }
        }
        catch(Exception e)
        {
            Debug.Log(e);
        }
    }
    */

    #endregion

    #region<ShotTimeSetting>
    private static string shotTime_save_path = "./YOUR_RESOURCES" + "/XML" + "/shotTime_settings.xml";
    private static void XML_ShotTime_First()
    {

        //すでに存在しているかを確認する
        if (!File.Exists(shotTime_save_path))
        {
            var xdoc = new XDocument(new XDeclaration("1.0", "utf-8", null)
                , new XElement("ShotTime"
                    , new XElement(
                        "ShotTime_Data"
                       , new XAttribute("id", "99")
                       , new XElement("ShotTimeValue", "0.5")
                    )
                )
            );
            xdoc.Save(shotTime_save_path);
        }

    }

    /// <summary>
    /// 上書き
    /// </summary>
    /// <param name="preset_num"></param>
    /// <param name="create_num"></param>
    public static void XML_ShotTime_Write(int preset_num, string shotTime)
    {
        var xdoc = XDocument.Load(shotTime_save_path);
        int id_num = preset_num;
        //個別要素抽出
        Debug.Log("id_num.ToString()" + id_num.ToString());

        var Element = xdoc.Element("ShotTime");
        var elements = Element.Elements("ShotTime_Data").Where(x => x.Attribute("id").Value == (id_num.ToString()));

        elements.Elements("ShotTimeValue").ElementAt(0).Value = shotTime;
        xdoc.Save(shotTime_save_path);

    }
    /// <summary>
    /// 読み込み
    /// </summary>
    /// <param name="preset_num"></param>
    /// <param name="create_num"></param>
    /// <returns></returns>
    public static string XML_ShotTime_Read(int preset_num)
    {
        var xdoc = XDocument.Load(shotTime_save_path);
        int id_num = preset_num;
        Debug.Log("id_num " + id_num);
        //個別要素抽出
        var Elements = xdoc.Element("ShotTime").Elements("ShotTime_Data").Where(x => x.Attribute("id").Value == (id_num.ToString()));
        bool f = false;
        foreach (var l in Elements)
        {
            if (l.ToString().Contains("<ShotTimeValue>"))
            {
                f = true;
                Debug.Log("Exist_Name");
            }
        }
        if (f)
        {
            Debug.Log("Read_0");
            Debug.Log("elements.Count() " + Elements.Count());
            Debug.Log("(string)Elements.ElementAt(0).Value:" + (string)Elements.ElementAt(0).Value);
            return (string)Elements.ElementAt(0).Value;
        }
        else
        {
            Debug.Log("Read_1");
            var e = xdoc.Elements("ShotTime");
            var elem = new XElement(
                        "ShotTime_Data"
                        , new XAttribute("id", id_num.ToString())
                        , new XElement("ShotTimeValue", "0.5")
                    );
            e.First().Add(elem);
            xdoc.Save(shotTime_save_path);
            return "0.5";
        }
    }
    #endregion


}
