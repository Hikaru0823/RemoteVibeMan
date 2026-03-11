using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetBGM : MonoBehaviour
{
    private static AudioSource audiosource;

    // Start is called before the first frame update
    public void Awake()
    {
        audiosource = GetComponent<AudioSource>();
        AudioChange();

        if(audiosource.clip != null)
            AudioPlay();
    }

    public void AudioChange()
    {
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        int enviroment = scene.buildIndex;

        switch (enviroment)
        {
            case 0:
                //title
                break;
            case 1:
                //Online
                enviroment = 3;
                break;
            case 2:
                //Racth & Timer
                enviroment = 1;
                break;
            case 3:
                //Local
                if (!PhotonNetwork.connected)
                    enviroment = 2;
                else
                    enviroment = 4;
                break;
        }

        audiosource.clip = Selected_BGM.SetAudioClip(enviroment);
        if (audiosource.clip == null)
            Debug.Log("Audio_null");
    }

    public void AudioPlay()
    {
        audiosource.Play();
    }

    public void AudioStop()
    {
        audiosource.Stop();
    }

}
