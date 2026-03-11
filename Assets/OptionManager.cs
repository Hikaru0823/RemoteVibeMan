using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using BayatGames.SaveGameFree;
using System.Linq;
using IwasakiClass;
using TMPro;

public class OptionManager : MonoBehaviour
{
    const string CURSOR_ICON = "cursor_icon";
    const string CURSOR_SIZE = "cursor_size";

    public static string ImageFile_Name;
    public static List<ImageProfile> ImageFile_Profile_List;

    private static Color ON_COLOR = new Color(1f, 1f, 1f);
    private static Color OFF_COLOR = new Color(0.4f, 0.4f, 0.4f);
    private static int[] cursor_size_array = new int[5] { 48, 64, 96, 128, 160 };//new int[5]{ 16, 32, 64, 128, 256};
    static CursorImage select_cursor;
    static Texture2D copyTexture;

    [SerializeField]
    Button option_btn;
    [SerializeField]
    Button back_btn;
    [SerializeField]
    GameObject optioncanvas_obj;

    [SerializeField]
    private Button[] cursor_button;
    [SerializeField]
    private Texture2D[] cursor_image;
    private static CursorImage[] ci;
    [SerializeField]
    private Slider cursor_size_slider;

    [SerializeField]
    private TMPro.TMP_Dropdown imagefile_drp;

    [SerializeField]
    GameObject file_directory_obj;
    [SerializeField]
    Transform file_directory_parent;

    [SerializeField]
    AudioSource SE;
    [SerializeField]
    Button[] OptionTab_Button;
    [SerializeField]
    GameObject[] OptionTab_Panel;
    [SerializeField]
    Button defalt_Button;
    [SerializeField]
    GameObject defalt_dialog_Panel;

    //gazeTrace
    [SerializeField]
    TMP_Dropdown gazeTraceColor_Dropdown;
    [SerializeField]
    Slider gazeTraceTime_Slider;
    [SerializeField]
    Button[] gazeTraceTime_Btn;
    [SerializeField]
    TextMeshProUGUI gazeTraceTime_Text;
    [SerializeField]
    Slider gazeTraceWidth_Slider;
    [SerializeField]
    Button[] gazeTraceWidth_Btn;
    [SerializeField]
    TextMeshProUGUI gazeTraceWidth_Text;
    [SerializeField]
    Slider gazeTraceEnable_Slider;
    [SerializeField]
    Sprite spriteImage;
    public static float GazeTrace_Time;
    public static bool GazeTrace_Flag;
    public static Color GazeTrace_Color;
    public static float GazeTrace_Width;

    // Start is called before the first frame update
    void Start()
    {
        //ボタン設定
        option_btn.onClick.AddListener(delegate
        {
            optioncanvas_obj.GetComponent<Canvas>().enabled = (true);
        });
        back_btn.onClick.AddListener(delegate
        {
            optioncanvas_obj.GetComponent<Canvas>().enabled = (false);
        });

        //カーソルのボタン設定
        ci = new CursorImage[cursor_button.Length];
        for (int i = 0; i < cursor_button.Length; i++)
        {
            ci[i] = new CursorImage(cursor_button[i], cursor_image[i]);
        }
        cursor_size_slider.minValue = 0;
        cursor_size_slider.maxValue = cursor_size_array.Length-1;
        cursor_size_slider.value = XML_Profile_Manager.Load(CURSOR_SIZE, 2);
        cursor_size_slider.onValueChanged.AddListener(delegate
        {
            select_cursor.Cursor_Resize(cursor_size_array[(int)cursor_size_slider.value]);
            XML_Profile_Manager.Save(CURSOR_SIZE, (int)cursor_size_slider.value);
            Debug.Log((int)cursor_size_slider.value);
        });
        ci[XML_Profile_Manager.Load(CURSOR_ICON, 0)].Button_Click();

        //イメージを使うファイルを読み込む
        imagefile_drp.ClearOptions();
        var img_fi = new ImageFile(imagefile_drp);

        ImageFile_Profile_List = new List<ImageProfile>();
        foreach (var value in img_fi.file_name_path_dic)
        {
            var obj = Instantiate(file_directory_obj);
            obj.transform.SetParent(file_directory_parent, false);
            //Load
            bool use_flag = XML_Profile_Manager.Load<bool>(value.Key, true);
            var profile = new ImageProfile(use_flag, value.Key, value.Value);
            ImageFile_Profile_List.Add(profile);
            var toggle = obj.GetComponentInChildren<Toggle>();
            toggle.isOn = use_flag;
            toggle.onValueChanged.AddListener(delegate
            {
                profile.use_flag_change(toggle.isOn);
                //Save
                XML_Profile_Manager.Save(profile.name, profile.use_flag);
            }
            );
            obj.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = value.Key;
        }

        TabButton_Init();
        DefaltButton_Init();
        GazeTrace_Init();
    }

    public class ImageProfile
    {
        public bool use_flag { get; private set; }
        public string name { get; private set; }
        public string path { get; private set; }

        public ImageProfile(bool use_flag, string name, string path)
        {
            this.use_flag = use_flag;
            this.name = name;
            this.path = path;

            Debug.Log("Name_" + name + " : " + "Path_" + path);
        }

        public void use_flag_change(bool value)
        {
            use_flag = value;
        }
    }

    /// <summary>
    /// カーソルの設定クラス
    /// </summary>
    public class CursorImage
    {
        public Image btn_img { get; private set; }
        Image cursor_img;
        Texture2D csr;

        public CursorImage(Button btn,Texture2D csr)
        {
            btn_img = btn.GetComponent<Image>();
            btn_img.color = OFF_COLOR;
            cursor_img = btn.GetComponentInChildren<Image>();
            this.csr = csr; 
            btn.onClick.AddListener(delegate
            {
                Button_Click();
            });
        }

        public void Button_Click()
        {
            if(btn_img.color == ON_COLOR)
            {
                btn_img.color = OFF_COLOR;
            }
            else
            {
                foreach (var c in ci)
                {
                    c.btn_img.color = OFF_COLOR;
                }

                btn_img.color = ON_COLOR;
                //Cursor_Check(csr);
                select_cursor = this;
                var list = ci.ToList();
                XML_Profile_Manager.Save(CURSOR_ICON, list.IndexOf(this));
                Cursor_Resize(cursor_size_array[XML_Profile_Manager.Load(CURSOR_SIZE, 2)]);
            }
        }

        private void Cursor_Check(Texture2D tex)
        {
            var w = tex.width;
            var h = tex.height;
            var hotspot = new Vector2(w/2,h/2);
            Debug.Log("hotspot: " + hotspot);

            Cursor.SetCursor(tex,hotspot,CursorMode.ForceSoftware);
        }

        public void Cursor_Resize(int size)
        {
            copyTexture = new Texture2D(csr.width, csr.height);
            copyTexture.SetPixels(csr.GetPixels());
            copyTexture.Apply();

            Debug.Log("o_cur:" + copyTexture.width + "," + copyTexture.height);
            //補完してして指定サイズに拡大or縮小
            //TextureScale.Bilinear(csr, size, size);
            //補完せずにして指定サイズに拡大or縮小
            TextureScale.Point(copyTexture, size, size);
            Debug.Log("n_cur:" + copyTexture.width + "," + copyTexture.height);

            Cursor_Check(copyTexture);
        }

    }

    /// <summary>
    /// イメージのファイルを読み込む
    /// </summary>
    public class ImageFile
    {
        
        const string save = "ImageFileName";
        const string defalt = "Defalt";
        const string file_path = ".\\YOUR_RESOURCES";
        List<string> reject_file = new List<string>(){ "BGM", "SOUND_BOX", "XML" , "JUKE_BOX" };
        public Dictionary<string, string> file_name_path_dic { get; private set; }

        TMPro.TMP_Dropdown drp;

        public ImageFile(TMPro.TMP_Dropdown drp)
        {
            this.drp = drp;
            this.file_name_path_dic = ImageFile_Load();
            /*
            drp.AddOptions(list);
            drp.onValueChanged.AddListener(delegate
            {
                Drp_Change();
            });
            drp.value = list.IndexOf(SaveGame.Load(save, defalt));
            */
        }

        Dictionary<string, string> ImageFile_Load()
        {

            //var list = new List<string>();
            //list.Add(defalt);
            var dic = new Dictionary<string, string>();
            dic.Add(defalt, file_path);
            var files = Directory.EnumerateDirectories(file_path);
            foreach(var fi in files)
            {
                var name = fi.Split('\\');
                if (!reject_file.Contains(name[(name.Length-1)]))
                {
                    //list.Add(name[(name.Length - 1)]);
                    dic.Add(name[(name.Length - 1)], file_path + "\\" + name[(name.Length - 1)]);
                    LoadSubDirectry(file_path + "\\" + name[(name.Length - 1)], dic);
                }
            }
            return dic;
        }

        void LoadSubDirectry(string path , Dictionary<string, string> dic)
        {
            var files = Directory.EnumerateDirectories(path);
            foreach (var fi in files)
            {
                var name = fi.Split('\\');
                if (!reject_file.Contains(name[(name.Length - 1)]))
                {
                    //list.Add(name[(name.Length - 1)]);
                    dic.Add(name[(name.Length - 1)], path + "\\" + name[(name.Length - 1)]);
                    LoadSubDirectry(path + "\\" + name[(name.Length - 1)], dic);
                }
            }
        }

        void Drp_Change()
        {
            if (drp.captionText.text != defalt)
                ImageFile_Name = drp.captionText.text;
            else
                ImageFile_Name = "";

            SaveGame.Save(save, drp.captionText.text);
        }


    }


    #region<<OptionUI>>
    void TabButton_Init()
    {
        var on_color = new Color(0f, 0f, 0f);
        var off_color = new Color(0.75f, 0.75f, 0.75f);

        for (int i = 0; i < OptionTab_Button.Length; i++)
        {
            int _k = i;
            OptionTab_Button[i].onClick.AddListener(() =>
            {
                for (int j = 0; j < OptionTab_Panel.Length; j++)
                {
                    if (j == _k)
                    {
                        OptionTab_Button[j].GetComponent<Image>().color = on_color;
                        OptionTab_Panel[j].SetActive(true);
                    }
                    else
                    {
                        OptionTab_Button[j].GetComponent<Image>().color = off_color;
                        OptionTab_Panel[j].SetActive(false);
                    }
                }
                Debug.Log("_k:" + _k);
                SE.Play();
            });

        }

        int k = 0;
        for (int j = 0; j < OptionTab_Panel.Length; j++)
        {
            if (j == k)
            {
                OptionTab_Button[j].GetComponent<Image>().color = on_color;
                OptionTab_Panel[j].SetActive(true);
            }
            else
            {
                OptionTab_Button[j].GetComponent<Image>().color = off_color;
                OptionTab_Panel[j].SetActive(false);
            }
        }
    }

    void DefaltButton_Init()
    {
        defalt_Button.onClick.AddListener(() =>
        {
            defalt_dialog_Panel.SetActive(true);
            SE.Play();
        });

        var btn = defalt_dialog_Panel.GetComponentsInChildren<Button>();
        btn[0].onClick.AddListener(() =>
        {
            defalt_dialog_Panel.SetActive(false);
            SE.Play();
        });
        btn[1].onClick.AddListener(() =>
        {
            Reset_of_Number();
            defalt_dialog_Panel.SetActive(false);
            SE.Play();
        });
    }

    void Reset_of_Number()
    {
        cursor_size_slider.value = 2;
        ci[0].Button_Click();
    }

    #endregion

    #region<<Gaze Trace>>

    void GazeTrace_Init()
    {
        var enableKey = "gazeTraceEnable_Key";
        var timeKey = "gazeTraceTime_Key";
        var widthKey = "gazeTraceWidth_Key";
        var colorKey = "gazeTraceColor_Key";

        var array = new string[8] { "Black", "Red", "Yellow" ,
                                    "Magenta", "Green", "Cyan",
                                    "Blue", "White"};
        var color = new Color[8] { new Color(0,0,0), new Color(1,0,0), new Color(1,1,0),
                                    new Color(1,0,1), new Color(0,1,0), new Color(0,1,1),
                                    new Color(0,0,1), new Color(1,1,1)};

        //Enable
        var en = gazeTraceEnable_Slider.GetComponent<EnableSlider_Management>();
        gazeTraceEnable_Slider.onValueChanged.AddListener(delegate
        {
            if (gazeTraceEnable_Slider.value == 0)
            {
                GazeTrace_Flag = false;
            }
            else
            {
                GazeTrace_Flag = true;
            }
            Debug.Log("GazeTraace_Flag::" + GazeTrace_Flag);
            FindObjectOfType<GazeLinkLine_Create>().StateReset_Method();
        });
        en.Slider_Init(enableKey);

        //Time
        gazeTraceTime_Slider.minValue = 1;
        gazeTraceTime_Slider.maxValue = 10;
        gazeTraceTime_Slider.onValueChanged.AddListener(delegate
        {
            GazeTrace_Time = gazeTraceTime_Slider.value;
            gazeTraceTime_Text.text = GazeTrace_Time.ToString() + "s";
            SaveGame.Save(timeKey, gazeTraceTime_Slider.value);
            FindObjectOfType<GazeLinkLine_Create>().StateReset_Method();
        });
        gazeTraceTime_Btn[0].onClick.AddListener(() =>
        {
            gazeTraceTime_Slider.value = gazeTraceTime_Slider.value - 1;
            SE.Play();
        });
        gazeTraceTime_Btn[1].onClick.AddListener(() =>
        {
            gazeTraceTime_Slider.value = gazeTraceTime_Slider.value + 1;
            SE.Play();
        });

        //Width
        gazeTraceWidth_Slider.minValue = 1;
        gazeTraceWidth_Slider.maxValue = 20;
        gazeTraceWidth_Slider.onValueChanged.AddListener(delegate
        {
            GazeTrace_Width = gazeTraceWidth_Slider.value;
            SaveGame.Save(widthKey, gazeTraceWidth_Slider.value);
            gazeTraceWidth_Text.text = GazeTrace_Width.ToString() + "px";
            FindObjectOfType<GazeLinkLine_Create>().StateReset_Method();
        });
        gazeTraceWidth_Btn[0].onClick.AddListener(() =>
        {
            gazeTraceWidth_Slider.value = gazeTraceWidth_Slider.value - 1;
            SE.Play();
        });
        gazeTraceWidth_Btn[1].onClick.AddListener(() =>
        {
            gazeTraceWidth_Slider.value = gazeTraceWidth_Slider.value + 1;
            SE.Play();
        });

        //Color
        gazeTraceColor_Dropdown.ClearOptions();
        var ops = new List<TMP_Dropdown.OptionData>();
        for (int i = 0; i < array.Length; i++)
        {
            ops.Add(new TMP_Dropdown.OptionData(array[i], spriteImage));
        }
        gazeTraceColor_Dropdown.AddOptions(ops);
        gazeTraceColor_Dropdown.onValueChanged.AddListener(delegate
        {
            GazeTrace_Color = color[gazeTraceColor_Dropdown.value];
            SaveGame.Save(colorKey, gazeTraceColor_Dropdown.value);
            FindObjectOfType<GazeLinkLine_Create>().StateReset_Method();
            gazeTraceColor_Dropdown.captionImage.color = color[gazeTraceColor_Dropdown.value];
        });

        gazeTraceEnable_Slider.value = SaveGame.Load<int>(enableKey, 0);//0=false,1=true
        gazeTraceTime_Slider.value = SaveGame.Load<float>(timeKey, 3);
        gazeTraceWidth_Slider.value = SaveGame.Load<float>(widthKey, 5);
        gazeTraceColor_Dropdown.value = SaveGame.Load<int>(colorKey, 0);

        gazeTraceColor_Dropdown.captionImage.color = color[gazeTraceColor_Dropdown.value];
        GazeTrace_Time = gazeTraceTime_Slider.value;
        GazeTrace_Width = gazeTraceWidth_Slider.value;
    }

    public void GazeTraceEnbleSlider_Change()
    {
        if (gazeTraceEnable_Slider.value == 0)
        {
            gazeTraceEnable_Slider.value = 1;
            //GazeTraceEnable_Method();
        }
        else
        {
            gazeTraceEnable_Slider.value = 0;
            //GazeTraceEnable_Method();
        }

        Debug.Log("gazeTraceEnable_Slider.value::" + gazeTraceEnable_Slider.value);
    }

    #endregion
}
