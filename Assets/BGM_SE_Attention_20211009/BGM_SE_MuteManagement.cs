using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BGM_SE_MuteManagement : MonoBehaviour
{
    [SerializeField]
    AudioSource selectSE;
    [SerializeField]
    Button muteState_Button;
    [SerializeField]
    Sprite[] muteState_Sprite;

    static AudioSource staticSlectSE_AudioSource;
    static Image staticMuteState_Image;
    static Sprite[] staticmuteState_Sprite;

    // Start is called before the first frame update
    IEnumerator Start()
    {
        muteState_Button.onClick.AddListener(() =>
        {
            StartCoroutine(MuteStateChange());
        });
        staticSlectSE_AudioSource = selectSE;
        staticMuteState_Image = muteState_Button.GetComponent<Image>();
        staticmuteState_Sprite = muteState_Sprite;
        
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(0.1f);
        yield return new WaitForEndOfFrame();
        MuteStateImageCheck();
    }

    public static IEnumerator MuteStateChange()
    {
        staticSlectSE_AudioSource.Play();
        AudioSetting_Canvas.MixerChange();
        //yield return null;
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        MuteStateImageCheck();
    }

    public static void MuteStateImageCheck()
    {
        staticMuteState_Image.sprite = staticmuteState_Sprite[AudioSetting_Canvas.num_static];
        Debug.Log("AudioSetting_Canvas.num_static::" + AudioSetting_Canvas.num_static);
    }
}
