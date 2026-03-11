using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using System.Xml.Serialization;
using System.IO;
using System;
using UnityEngine;

namespace IwasakiClass
{
    /// <summary>
    /// XMLの規約として、先頭の名前は数字で始めることができない
    /// 従って、first_nameによってその規約を回避している
    /// </summary>
    public class XML_Profile_Manager : MonoBehaviour
    {
        static char split_char = ',';
        static string xml_directory_path = ".\\YOUR_RESOURCES\\XML\\";
        static string xml_file_name = "SaveData.xml";
        static string first_name = "f_";

        static bool file_exist_check_flag = false;

        static XDocument xml_docment;

        public static void Save(string key, object obj)
        {
            XML_File_Check();
            var encode = new Encode(key, obj);
            XML_Element_Write(encode);
        }
        /*
        public static T Load<T>(string key)
        {
            var decode = new Decode(key);
            return XML_Element_Read<T>(decode);
        }
        */
        public static T Load<T>(string key, T defalt)
        {
            var decode = new Decode(key);
            return XML_Element_Read<T>(decode, defalt);
        }

        static void XML_Element_Write(Encode enc)
        {
            var xml_types = xml_docment.Elements().ToList();
            Debug.Log(xml_types.Count());
            Debug.Log(enc.type_name);
            //データ型がある場合
            var el1 = xml_docment.Element("XML_Data_File").Elements().Where(x => x.Name == enc.type_name);
            if (el1.Count() == 0)
            {
                //新しく定義する変数の場合
                var element = new XElement(enc.type_name,
                    new XElement(first_name + enc.key,
                        new XElement("data", enc.data)
                    )
                );
                xml_docment.Element("XML_Data_File").Add(element);
            }
            else
            {
                var el2 = xml_docment.Element("XML_Data_File").Element(enc.type_name).Elements().Where(x => x.Name == first_name + enc.key);
                Debug.Log("el2_" + first_name + enc.key + "_" + el2.Count());
                if (el2.Count() == 0)
                {
                    //新しく定義する変数の場合
                    var element = new XElement(first_name + enc.key,
                        new XElement("data", enc.data)
                    );
                    /*
                    var element = new XElement(enc.type_name,
                        new XElement(enc.key,
                            new XElement("data", enc.data)
                        )
                    );
                    */
                    /*
                    var element = new XElement(enc.key, 
                        new XElement("type", enc.type_name),
                        new XElement("data",enc.data)
                    );
                    */
                    xml_docment.Element("XML_Data_File").Element(enc.type_name).Add(element);
                }
                else
                {
                    xml_docment.Element("XML_Data_File").Element(enc.type_name).Elements(first_name + enc.key).ElementAt(0).Value = enc.data;
                }
            }

            xml_docment.Save(xml_directory_path + xml_file_name);
        }

        static T XML_Element_Read<T>(Decode dec, T defalt)
        {
            Debug.Log("Load_" + defalt.GetType().Name);
            try
            {
                var element = xml_docment.Element("XML_Data_File").Element(defalt.GetType().Name).Elements(first_name + dec.key);
                if(element.Count() != 0)
                {
                    Debug.Log("element.ElementAt(0).Value_" + element.ElementAt(0).Value);
                    dec.data = element.ElementAt(0).Value;
                    var value = dec.decoding<T>();
                    return value;
                }
                else
                {
                    Debug.Log("Null Data");
                    Save(dec.key, defalt);
                    return defalt;
                }
            }
            catch (NullReferenceException e)
            {
                Debug.Log("Null Data");
                Save(dec.key, defalt);
                return defalt;
            }
        }

        /// <summary>
        /// XMLのファイルが存在するかを確認する
        /// </summary>
        static void XML_File_Check()
        {

            if (!file_exist_check_flag)
            {
                if (!Directory.Exists(xml_directory_path))
                {
                    try
                    {
                        Directory.CreateDirectory(xml_directory_path);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }
                }

                if (!File.Exists(xml_directory_path + xml_file_name))
                {
                    try
                    {
                        var xdoc = new XDocument(new XDeclaration("1.0", "utf-8", null)
                            , new XElement("XML_Data_File"
                                , new XComment("----xxxx----")
                            )
                        );
                        xdoc.Save(xml_directory_path + xml_file_name);
                        xml_docment = xdoc;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }
                }
                else
                {
                    xml_docment = XDocument.Load(xml_directory_path + xml_file_name);
                }

                file_exist_check_flag = true;
            }
        }

        class code
        {
            public string key { get; internal set; }
            public string type_name { get; internal set; }
            public string data { get; internal set; }
        }

        class Encode : code
        {
            public Encode(string key, object obj)
            {
                this.key = key;
                this.type_name = obj.GetType().Name;
                encodeing(obj);
            }

            /// <summary>
            /// エンコードする
            /// </summary>
            /// <param name="obj"></param>
            void encodeing(object obj)
            {
                data = obj.ToString();
            }
        }

        class Decode : code
        {
            public Decode(string key/*, string type_name*/)
            {
                this.key = key;
                //this.type_name = type_name;
            }

            /// <summary>
            /// デコードする
            /// </summary>
            public T decoding<T>()
            {
                return (T)Convert.ChangeType(this.data, typeof(T)/*typecode*/);
            }
        }

    }
}
