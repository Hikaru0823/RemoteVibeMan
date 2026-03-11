using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SessionSceneButton : MonoBehaviour {

    private Color ONCOLOR = new Color(1, 1, 1);
    private Color OFFCOLOR = new Color(0.3f, 0.3f, 0.3f);

    [SerializeField]
    private Image LampImage;
    [SerializeField]
    private Image LampImage_Btn;
    [SerializeField]
    private PhotonView m_photonView;
    [SerializeField]
    private AudioSource vibeSE;
    private bool vibe;

    // Use this for initialization
    void Start () {
        vibe = false;
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    public void Click_Button()
    {
        VibeManStates.WriteNumber = "9";
        StartCoroutine("Delay");
    }

    
}
