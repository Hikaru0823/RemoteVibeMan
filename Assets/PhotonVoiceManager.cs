using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhotonVoiceManager : MonoBehaviour
{

    private GameObject photonvoice;
    private PhotonVoiceRecorder rec;

    private float volumeBeforeMute;

    [SerializeField]
    private UnityEngine.UI.Image image_mike;
    [SerializeField]
    private UnityEngine.UI.Image image_speaker;
    [SerializeField]
    private UnityEngine.UI.Image[] image_mike_button_image;
    [SerializeField]
    private UnityEngine.UI.Image[] image_speaker_button_image;
    [SerializeField]
    private Sprite[] image_sprite;

    private Color on_color = new Color(1f, 1f, 1f);
    private Color off_color = new Color(0.3f,0.3f,0.3f);

    private void Awake()
    {
        if (!PhotonNetwork.connected)
        {
            this.enabled = false;
        }
    }

    private void Start()
    {
        StartCoroutine(Voice());
    }

    private IEnumerator Voice()
    {
        yield return photonvoice = PhotonNetwork.Instantiate("PhotonVoiceObject_Prefab", transform.position, transform.rotation, 0);
        yield return null;

        rec = photonvoice.GetComponent<PhotonVoiceRecorder>();

        //VoiceDItection(話しているときに録音するようにする)
        rec.Detect = false;
        rec.Transmit = false;
        rec.DebugEchoMode = false;

        volumeBeforeMute = 1f;

        //AudioListener.volume = 0f;
        //rec.enabled = false;

        //色変更
        MikeMute_Button(false);
        SpeakerMute_Button(true);
    }

    /// <summary>
    /// 使用
    /// </summary>
    /// <param name="which"></param>
    public void MikeMute_Button(bool which)
    {
        rec.enabled = which;
        //色変更
        if (rec.enabled)
        {
            image_mike.color = on_color;
            if (image_mike_button_image != null)
            {
                image_mike_button_image[0].sprite = image_sprite[0];
                image_mike_button_image[1].sprite = image_sprite[1];
            }
        }
        else
        {
            image_mike.color = off_color;
            if (image_mike_button_image != null)
            {
                image_mike_button_image[1].sprite = image_sprite[0];
                image_mike_button_image[0].sprite = image_sprite[1];
            }
        }
    }


    /// <summary>
    /// 使用
    /// </summary>
    /// <param name="which"></param>
    public void SpeakerMute_Button(bool which)
    {
        if (which)
        {
            AudioListener.volume = volumeBeforeMute;
            volumeBeforeMute = 0f;
        }
        else
        {
            volumeBeforeMute = AudioListener.volume;
            AudioListener.volume = 0f;
        }

        if (which)
        {
            image_speaker.color = on_color;
            if (image_speaker_button_image != null)
            {
                image_speaker_button_image[0].sprite = image_sprite[0];
                image_speaker_button_image[1].sprite = image_sprite[1];
            }
        }
        else
        {
            image_speaker.color = off_color;
            if (image_speaker_button_image != null)
            {
                image_speaker_button_image[1].sprite = image_sprite[0];
                image_speaker_button_image[0].sprite = image_sprite[1];
            }
        }
    }

}
