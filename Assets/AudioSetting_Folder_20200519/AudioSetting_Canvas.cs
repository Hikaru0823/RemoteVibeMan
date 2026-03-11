using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BayatGames.SaveGameFree;
using UnityEngine.Audio;

public class AudioSetting_Canvas : MonoBehaviour
{
    [SerializeField]
    private GameObject backbutton;
    [SerializeField]
    private GameObject audiosettingbutton;
    [SerializeField]
    private GameObject base_panel;
    [SerializeField]
    private GameObject[] volume_panels;//各パネル
    [SerializeField]
    private AudioMixer aud_mixer;
    [SerializeField]
    private Sprite[] vol_images;//スピーカーの画像
    [SerializeField]
    private string[] mix_name;//各ミキサーの名前

    private static AudioSetting[] audiosetting;
    private static Sprite[] volumeimages;
    private static AudioMixer audiomixer;
    private static string[] mixName_static;
    public static int num_static = 0;
    private bool complete = false;
    // Start is called before the first frame update
    //Startだとスライダーの値変更が実行されるので厄介
    void Start()
    {
        //base_panel.GetComponent<RectTransform>().sizeDelta = this.GetComponent<RectTransform>().sizeDelta * 0.8f;
        //base_panel.GetComponent<RectTransform>().localScale = new Vector3(1,1,1) * 0.8f;
        mixName_static = mix_name;

        volumeimages = vol_images;
        audiomixer = aud_mixer;
        int len = volume_panels.Length;
        audiosetting = new AudioSetting[len];
        

        for (int i = 0; i < len; i++)
            audiosetting[i] = new AudioSetting(volume_panels[i],i,mix_name[i]);


        complete = true;
        StartCoroutine(NumCheck());
        //StartCoroutine(playbgm());
    }

    IEnumerator playbgm()
    {
        yield return new WaitForSeconds(1f);
        audiomixer.GetFloat("BGM",out var value);
        Debug.Log("value :"+value);
        //FindObjectOfType<Selected_BGM>().defaltbgm_audiosource.Play();
    }

    IEnumerator NumCheck()
    {
        yield return new WaitForEndOfFrame();

        if (audiosetting[0].ap.mixer_mute)
        {
            if (audiosetting[1].ap.mixer_mute)
            {
                //BGM X SE X
                num_static = 3;
            }
            else
            {
                //BGM X SE O
                num_static = 1;
            }
        }
        else
        {
            if (audiosetting[1].ap.mixer_mute)
            {
                //BGM O SE X
                num_static = 2;
            }
            else
            {
                //BGM O SE O
                num_static = 0;
            }
        }

        yield return new WaitForEndOfFrame();
        BGM_SE_MuteManagement.MuteStateImageCheck();
    }

    /// <summary>
    /// 外部からミキサーを操作する
    /// </summary>
    public static void MixerChange()
    {
        string audioprofile = "AUDIO_PROFILE_";
        float value = 0f;
        float _value = 0f;

        if (num_static == 0)
        {
            //BGM X SE O
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 0)
            {
                audiosetting[0].ap.flag_change(false);
                audiosetting[1].ap.flag_change(true);
                audiosetting[0].Slider_Mute();
                audiosetting[1].Slider_Mute();
            }
            else
            {
                #region
                //BGM なし
                var ap = SaveGame.Load<AudioProfile>(audioprofile + mixName_static[0]);
                ap.flag_change(true);

                float set_value;
                set_value = value / 100;
                var pos = Mathf.Sqrt(set_value);
                float db = (pos * 80f) - 80f; //[0,1]→[-80,0]
                Debug.Log("set_value" + set_value);
                //ミキサーの値を変更する
                var b = audiomixer.SetFloat(ap.mixer_name, db);
                if (b)
                {
                    Debug.Log("set_Float:" + b);
                    //return;
                }
                else
                {
                    Debug.Log("set_Float:" + b);
                    b = audiomixer.SetFloat(ap.mixer_name, db);
                    Debug.Log("re_set_Float:" + b);
                }

                SaveGame.Save(audioprofile + ap.mixer_name, ap);


                //SE あり
                var _ap = SaveGame.Load<AudioProfile>(audioprofile + mixName_static[1]);
                _value = _ap.mixer_volume;
                _ap.flag_change(false);

                float _set_value;
                _set_value = _value / 100;
                var _pos = Mathf.Sqrt(_set_value);
                float _db = (_pos * 80f) - 80f; //[0,1]→[-80,0]
                Debug.Log("set_value" + _set_value);
                //ミキサーの値を変更する
                var _b = audiomixer.SetFloat(_ap.mixer_name, _db);
                if (_b)
                {
                    Debug.Log("set_Float:" + _b);
                    //return;
                }
                else
                {
                    Debug.Log("set_Float:" + _b);
                    _b = audiomixer.SetFloat(_ap.mixer_name, _db);
                    Debug.Log("re_set_Float:" + _b);
                }

                SaveGame.Save(audioprofile + _ap.mixer_name, _ap);
                #endregion
            }

            num_static = 1;
        }
        else if (num_static == 1)
        {
            //BGM O SE X
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 0)
            {
                audiosetting[0].ap.flag_change(true);
                audiosetting[1].ap.flag_change(false);
                audiosetting[0].Slider_Mute();
                audiosetting[1].Slider_Mute();
            }
            else
            {
                #region
                //BGM あり
                var ap = SaveGame.Load<AudioProfile>(audioprofile + mixName_static[0]);
                value = ap.mixer_volume;
                ap.flag_change(false);

                float set_value;
                set_value = value / 100;
                var pos = Mathf.Sqrt(set_value);
                float db = (pos * 80f) - 80f; //[0,1]→[-80,0]
                Debug.Log("set_value" + set_value);
                //ミキサーの値を変更する
                var b = audiomixer.SetFloat(ap.mixer_name, db);
                if (b)
                {
                    Debug.Log("set_Float:" + b);
                    //return;
                }
                else
                {
                    Debug.Log("set_Float:" + b);
                    b = audiomixer.SetFloat(ap.mixer_name, db);
                    Debug.Log("re_set_Float:" + b);
                }

                SaveGame.Save(audioprofile + ap.mixer_name, ap);


                //SE なし
                var _ap = SaveGame.Load<AudioProfile>(audioprofile + mixName_static[1]);
                _value = 0f;
                _ap.flag_change(true);

                float _set_value;
                _set_value = _value / 100;
                var _pos = Mathf.Sqrt(_set_value);
                float _db = (_pos * 80f) - 80f; //[0,1]→[-80,0]
                Debug.Log("set_value" + _set_value);
                //ミキサーの値を変更する
                var _b = audiomixer.SetFloat(_ap.mixer_name, _db);
                if (_b)
                {
                    Debug.Log("set_Float:" + _b);
                    //return;
                }
                else
                {
                    Debug.Log("set_Float:" + _b);
                    _b = audiomixer.SetFloat(_ap.mixer_name, _db);
                    Debug.Log("re_set_Float:" + _b);
                }

                SaveGame.Save(audioprofile + _ap.mixer_name, _ap);
                #endregion
            }
            num_static = 2;
        }
        else if (num_static == 2)
        {
            //BGM X SE X
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 0)
            {
                audiosetting[0].ap.flag_change(false);
                audiosetting[1].ap.flag_change(false);
                audiosetting[0].Slider_Mute();
                audiosetting[1].Slider_Mute();
            }
            else
            {
                #region
                //BGM なし
                var ap = SaveGame.Load<AudioProfile>(audioprofile + mixName_static[0]);
                value = 0f;
                ap.flag_change(true);

                float set_value;
                set_value = value / 100;
                var pos = Mathf.Sqrt(set_value);
                float db = (pos * 80f) - 80f; //[0,1]→[-80,0]
                Debug.Log("set_value" + set_value);
                //ミキサーの値を変更する
                var b = audiomixer.SetFloat(ap.mixer_name, db);
                if (b)
                {
                    Debug.Log("set_Float:" + b);
                    //return;
                }
                else
                {
                    Debug.Log("set_Float:" + b);
                    b = audiomixer.SetFloat(ap.mixer_name, db);
                    Debug.Log("re_set_Float:" + b);
                }

                SaveGame.Save(audioprofile + ap.mixer_name, ap);


                //SE なし
                var _ap = SaveGame.Load<AudioProfile>(audioprofile + mixName_static[1]);
                _value = 0f;
                _ap.flag_change(true);

                float _set_value;
                _set_value = _value / 100;
                var _pos = Mathf.Sqrt(_set_value);
                float _db = (_pos * 80f) - 80f; //[0,1]→[-80,0]
                Debug.Log("set_value" + _set_value);
                //ミキサーの値を変更する
                var _b = audiomixer.SetFloat(_ap.mixer_name, _db);
                if (_b)
                {
                    Debug.Log("set_Float:" + _b);
                    //return;
                }
                else
                {
                    Debug.Log("set_Float:" + _b);
                    _b = audiomixer.SetFloat(_ap.mixer_name, _db);
                    Debug.Log("re_set_Float:" + _b);
                }

                SaveGame.Save(audioprofile + _ap.mixer_name, _ap);
                #endregion
            }
            num_static = 3;
        }
        else if (num_static == 3)
        {
            //BGM O SE O
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 0)
            {
                audiosetting[0].ap.flag_change(true);
                audiosetting[1].ap.flag_change(true);
                audiosetting[0].Slider_Mute();
                audiosetting[1].Slider_Mute();
            }
            else
            {
                #region
                //BGM あり
                var ap = SaveGame.Load<AudioProfile>(audioprofile + mixName_static[0]);
                value = ap.mixer_volume;
                ap.flag_change(false);

                float set_value;
                set_value = value / 100;
                var pos = Mathf.Sqrt(set_value);
                float db = (pos * 80f) - 80f; //[0,1]→[-80,0]
                Debug.Log("set_value" + set_value);
                //ミキサーの値を変更する
                var b = audiomixer.SetFloat(ap.mixer_name, db);
                if (b)
                {
                    Debug.Log("set_Float:" + b);
                    //return;
                }
                else
                {
                    Debug.Log("set_Float:" + b);
                    b = audiomixer.SetFloat(ap.mixer_name, db);
                    Debug.Log("re_set_Float:" + b);
                }

                SaveGame.Save(audioprofile + ap.mixer_name, ap);


                //SE なし
                var _ap = SaveGame.Load<AudioProfile>(audioprofile + mixName_static[1]);
                _value = _ap.mixer_volume;
                _ap.flag_change(false);

                float _set_value;
                _set_value = _value / 100;
                var _pos = Mathf.Sqrt(_set_value);
                float _db = (_pos * 80f) - 80f; //[0,1]→[-80,0]
                Debug.Log("set_value" + _set_value);
                //ミキサーの値を変更する
                var _b = audiomixer.SetFloat(_ap.mixer_name, _db);
                if (_b)
                {
                    Debug.Log("set_Float:" + _b);
                    //return;
                }
                else
                {
                    Debug.Log("set_Float:" + _b);
                    _b = audiomixer.SetFloat(_ap.mixer_name, _db);
                    Debug.Log("re_set_Float:" + _b);
                }

                SaveGame.Save(audioprofile + _ap.mixer_name, _ap);
                #endregion
            }
            num_static = 0;
        }

        Debug.Log("num_static::" + num_static);

    }

    public void ValueChange(int num)
    {
        if (complete)
        {
            Debug.Log("here");
            Debug.Log(audiosetting.Length);
            audiosetting[num].Slider_ValueChange();
        }
    }

    public void ValueDown_Button(int num)
    {
        audiosetting[num].Slider_ValueChange_Button(false);
    }

    public void ValueUp_Button(int num)
    {
        audiosetting[num].Slider_ValueChange_Button(true);
    }

    public void MuteButton(int num)
    {
        audiosetting[num].Slider_Mute();
    }

    //タイトルで呼び出す
    public void BackButton_Push()
    {
        base_panel.SetActive(false);
        backbutton.SetActive(false);
        audiosettingbutton.SetActive(true);
        StartCoroutine(NumCheck());
    }
    //ゲーム画面で呼び出す
    public void BackButton2_Push()
    {
        base_panel.SetActive(false);
        backbutton.SetActive(false);
        audiosettingbutton.SetActive(false);
    }
    //タイトルで呼び出す
    public void AudioSettingButton_Push()
    {
        base_panel.SetActive(true);
        backbutton.SetActive(true);
        audiosettingbutton.SetActive(false);
    }
    //ゲーム画面で呼び出す
    public void AudioSettingButton2_Push()
    {
        base_panel.SetActive(true);
        backbutton.SetActive(false);
        audiosettingbutton.SetActive(false);
    }

    class AudioSetting : AudioSetting_Canvas
    {
        const string audioprofile = "AUDIO_PROFILE_";
        private Slider slider { get; set; }
        private TextMeshProUGUI text_tmp { get; set; }
        private Image volume_image { get; set; }
        public AudioProfile ap { get; set; }
        public int my_number { get; private set; }
        //private float slider_value { get; set; }

        //コンストラクト
        public AudioSetting(GameObject object_, int number, string name_ap)
        {
            //各オブジェクトをプロパティに突っ込む
            slider = object_.GetComponentInChildren<Slider>();
            //text_tmp = object_.GetComponentInChildren<TextMeshProUGUI>();
            text_tmp = object_.GetComponentsInChildren<TextMeshProUGUI>()[1];
            volume_image = object_.GetComponentsInChildren<Image>()[1];
            my_number = number;

            //スライダーに値を入れる
            if (SaveGame.Load<AudioProfile>(audioprofile + name_ap) == null)
            {
                ap = new AudioProfile(name_ap, slider.value, false);
                SaveGame.Save(audioprofile + ap.mixer_name, ap);
            }
            else
            {
                ap = SaveGame.Load<AudioProfile>(audioprofile + name_ap);
                slider.value = ap.mixer_volume;
            }

            if (ap.mixer_mute)
            {
                slider.value = 0f;
            }

            VolumeImage_Change(slider.value);
        }

        //スライダーの値が変更されたとき
        public void Slider_ValueChange()
        {
            Debug.Log("Slider_Change");
            if (!ap.mixer_mute)
                ap.volume_change(slider.value);
            SaveGame.Save(audioprofile + ap.mixer_name, ap);
            VolumeImage_Change(slider.value);
        }

        //スライダーの値を変更するボタン
        public void Slider_ValueChange_Button(bool up)
        {
            if (up)
            {
                slider.value += 10f;
            }
            else
            {
                slider.value -= 10f;
            }
        }

        //ミュートボタン
        public void Slider_Mute()
        {
            Debug.Log("Mute_" + ap.mixer_mute);
            if (!ap.mixer_mute)
            {
                ap.flag_change(true);
                slider.value = 0f;
            }
            else
            {
                ap.flag_change(false);
                slider.value = ap.mixer_volume;
            }
            SaveGame.Save(audioprofile + ap.mixer_name, ap);
            VolumeImage_Change(slider.value);
        }

        public void VolumeImage_Change(float value)
        {
            //テキストの表示切替
            text_tmp.text = value.ToString("F0");
            //イラスト切替
            if (value > 66.6f)
            {
                volume_image.sprite = volumeimages[3];
                if (ap.mixer_mute)
                    ap.flag_change(false);
            }
            else if(value > 33.3f)
            {
                volume_image.sprite = volumeimages[2];
                if (ap.mixer_mute)
                    ap.flag_change(false);
            }
            else if (value >= 0.8f)
            {
                volume_image.sprite = volumeimages[1];
                if (ap.mixer_mute)
                    ap.flag_change(false);
            }
            else
            {
                volume_image.sprite = volumeimages[0];
            }
            //ミキサーの値を変更する
            MixerValue_Change();
        }

        public void MixerValue_Change()
        {
            float set_value;
            set_value = slider.value/100;
            var pos = Mathf.Sqrt(set_value);
            float db = (pos * 80f) - 80f; //[0,1]→[-80,0]
            Debug.Log("set_value" + set_value);

            //ミキサーの値を変更する
            var b = audiomixer.SetFloat(ap.mixer_name, db);
            if (b)
            {
                Debug.Log("set_Float:" + b);
                return;
            }
            else
            {
                Debug.Log("set_Float:" + b);
                b = audiomixer.SetFloat(ap.mixer_name, db);
                Debug.Log("re_set_Float:" + b);
            }
        }


    }

    class AudioProfile
    {
        public string mixer_name { get; private set; }
        public float mixer_volume { get; private set; }
        public bool mixer_mute { get; private set; }

        public AudioProfile(string mixer_name)
        {
            this.mixer_name = mixer_name;
        }

        public AudioProfile(string mixer_name, float mixer_volume, bool mixer_mute)
        {
            this.mixer_name = mixer_name;
            this.mixer_volume = mixer_volume;
            this.mixer_mute = mixer_mute;
        }

        public void volume_change(float value)
        {
            mixer_volume = value;
        }

        public void flag_change(bool value)
        {
            mixer_mute = value;
        }
    }
}
