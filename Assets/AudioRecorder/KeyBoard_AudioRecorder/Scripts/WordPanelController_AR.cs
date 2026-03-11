using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class WordPanelController_AR : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public char thisFirstWord;
    public char thisSecondWord;
    public char thisthirdWord;

    [SerializeField]
    private Image gazeCircle;
    [SerializeField]
    private TMPro.TMP_Text firstWordText;
    [SerializeField]
    private TMPro.TMP_Text secondWordText;

    private const float STARTTIME = 0.2f;
    private const float MAXTIME = 1.2f;

    private bool mouseOver;
    private bool delayFlag;
    private float circleScale;
    private float time;
    private float gazeDelayTime;
    private Vector3 gazeCircleScale;
    //private AudioSource selectSE;

    // Use this for initialization
    void Start () {
        time = 0;
        gazeDelayTime = 0.1f;
        circleScale = 0;
        delayFlag = false;
        mouseOver = false;
        gazeCircleScale = gazeCircle.transform.localScale;
        firstWordText.text = thisFirstWord.ToString();
        secondWordText.text = thisSecondWord.ToString();
        //selectSE = GameObject.Find("Script_Object").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update () {
		if(mouseOver && !delayFlag)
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
        if(!delayFlag)
        {
            PlayerNameManager_AR.NameList.Add(thisFirstWord);
            //selectSE.PlayOneShot(selectSE.clip);
            StartCoroutine("Delay");
        }
    }

    public void ConvertWord()
    {
        var s = thisFirstWord;
        thisFirstWord = thisSecondWord;
        thisSecondWord = s;
        firstWordText.text = thisFirstWord.ToString();
        secondWordText.text = thisSecondWord.ToString();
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
