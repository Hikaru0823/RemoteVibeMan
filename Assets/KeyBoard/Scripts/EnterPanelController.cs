using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using BayatGames.SaveGameFree;

public class EnterPanelController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private Image gazeCircle;
    private TMPro.TMP_Text nameText;
    private GameObject keyBoardPanel;

    private const float STARTTIME = 0.2f;
    private const float MAXTIME = 1.2f;

    public string key;

    private const string NAMEKEY = "PlayerName";
    private bool mouseOver;
    private bool delayFlag;
    private float circleScale;
    private float time;
    private float gazeDelayTime;
    private Vector3 gazeCircleScale;
    //private AudioSource selectSE;

    // Use this for initialization
    void Start()
    {
        time = 0;
        gazeDelayTime = 0.1f;
        circleScale = 0;
        delayFlag = false;
        mouseOver = false;
        gazeCircleScale = gazeCircle.transform.localScale;
        //selectSE = GameObject.Find("Script_Object").GetComponent<AudioSource>();

        keyBoardPanel = GameObject.FindWithTag("keybord");
        //nameText = GameObject.Find("Canvas/NamePanel/PlayerNameText").GetComponent<TMPro.TMP_Text>(); // タイトルに表示するニックネーム用
        nameText = GameObject.FindWithTag("nametext").GetComponent<TMPro.TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (mouseOver && !delayFlag)
        {

            time += Time.deltaTime;
            if (time >= STARTTIME)
            {
                if (!gazeCircle.enabled)
                {
                    gazeCircle.enabled = true;
                }
                circleScale = gazeCircleScale.x - ((time - STARTTIME) * gazeCircleScale.x);
                gazeCircle.transform.localScale = new Vector3(circleScale, circleScale);
                if (time >= MAXTIME)
                {
                    Clicked();
                }
            }
        }
    }
    
    public void Clicked()
    {
        switch (key)
        {
            case "Enter":
                {
                    string text = "";
                    for (int i = 0; i < PlayerNameManager.NameList.Count; i++)
                    {
                        text += PlayerNameManager.NameList[i];
                    }
                    time = 0;
                    mouseOver = false;
                    gazeCircle.transform.localScale = gazeCircleScale;
                    gazeCircle.enabled = false;
                    nameText.text = text;
                    //VariableScripts.MyName = text; // 自分の名前として使う関数に代入
                    SaveGame.Save(NAMEKEY, text);
                    keyBoardPanel.SetActive(false);

                    //プレイヤーの名前変更
                    PhotonNetwork.player.NickName = text;

                    //名前が変更されたことを伝える
                    FindObjectOfType<VibeManStates>().PlayerListUpdate();
                    var gss = FindObjectOfType<GroupSessionScene>();
                    var v = gss.m_photonView;
                    v.RPC("PunRPC_RecivePinChange",PhotonTargets.All);

                    break;
                }
        }
        //selectSE.PlayOneShot(selectSE.clip);
        //StartCoroutine("Delay");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseOver = true;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        mouseOver = false;
        gazeCircle.transform.localScale = gazeCircleScale;
        gazeCircle.enabled = false;
        if (gazeCircle.enabled)
        {
            gazeCircle.enabled = false;
        }
        time = 0;
    }
    IEnumerator Delay()
    {
        time = 0;
        delayFlag = true;
        yield return new WaitForSeconds(1.0f);
        delayFlag = false;
    }
}
