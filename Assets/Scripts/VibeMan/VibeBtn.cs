using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VibeBtn : Photon.MonoBehaviour
{

    private Color ONCOLOR = new Color(1, 1, 1);
    private Color OFFCOLOR = new Color(0.3f, 0.3f, 0.3f);

    private bool mouseOver_bool;
    float time = 0f;

    [SerializeField]
    private Image LampImage;
    [SerializeField]
    private Image LampImage_Btn;
    [SerializeField]
    private Image LampImage_8;
    [SerializeField]
    private Image LampImage_Btn_8;
    [SerializeField]
    private PhotonView m_photonView;
    [SerializeField]
    private AudioSource vibeSE;
    private bool vibe;

    private VibeManStates VS;
    

    // Use this for initialization
    void Start () {
        SerialStateManager.Instance.SetPosition(new Vector2(-13, -150), new Vector2(1, 1), new Vector2(1, 1));
        vibe = false;
        mouseOver_bool = false;
        VS = FindObjectOfType<VibeManStates>();
	}
	
	// Update is called once per frame
	void Update () {
		if(!VS.master_is_me)
        {
            switch (VibeManStates.WriteNumber)
            {
                case "9":
                    {
                        if (!vibe)
                        {
                            #if !UNITY_WEBGL
                            SerialManager.Write("9");
                            #endif
                            Debug.Log("Vibe!!");
                            vibe = true;
                        }
                        StartCoroutine("Delay_Client_Write9");
                        VibeManStates.WriteNumber = "";
                        m_photonView.RPC("ResetWriteNumber", PhotonTargets.MasterClient);
                        break;
                    }
                case "8":
                    {
                        if (!vibe)
                        {
                            #if !UNITY_WEBGL
                            SerialManager.Write("8" + ":" + "2" + ":" + "500");
                            #endif
                            Debug.Log("Vibe!!");
                            vibe = true;
                        }
                        StartCoroutine("Delay_Client_Write8");
                        VibeManStates.WriteNumber = "";
                        m_photonView.RPC("ResetWriteNumber", PhotonTargets.MasterClient);
                        break;
                    }
            }
        }
	}

    public void ClickedVibeBtn()
    {
        if(!vibe && VS.master_is_me)
        {
            VibeManStates.WriteNumber = "9";
            StartCoroutine("Delay");
        }
    }

    public void ClickedVibeBtn8()
    {
        if(!vibe && VS.master_is_me)
        {
            #if !UNITY_WEBGL
            SerialManager.Write("8" + ":" + "2" + ":" + "500");
            #endif
            StartCoroutine("Delay_Write8");
        }
    }

    IEnumerator Delay()
    {
        LampImage_Btn.color = ONCOLOR;
        vibeSE.Play();
        yield return new WaitForSeconds(0.5f);
        LampImage_Btn.color = OFFCOLOR;
        vibe = false;
    }
    IEnumerator Delay_Write8()
    {
        LampImage_Btn_8.color = ONCOLOR;
        vibeSE.Play();
        yield return new WaitForSeconds(0.5f);
        LampImage_Btn_8.color = OFFCOLOR;
        vibe = false;
    }
    IEnumerator Delay_Client_Write9()
    {
        LampImage.color = ONCOLOR;
        vibeSE.Play();
        yield return new WaitForSeconds(0.5f);
        LampImage.color = OFFCOLOR;
        vibe = false;

    }
    IEnumerator Delay_Client_Write8()
    {
        LampImage_8.color = ONCOLOR;
        vibeSE.Play();
        yield return new WaitForSeconds(0.5f);
        LampImage_8.color = OFFCOLOR;
        vibe = false;

    }

}
