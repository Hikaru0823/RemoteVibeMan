using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CreateWordPad_AR : MonoBehaviour
{

    [SerializeField]
    private GameObject wordPadParent;
    [SerializeField]
    private GameObject wordPad;
    [SerializeField]
    private GameObject spetialPad;
    [SerializeField]
    private GameObject enterPad;
    [SerializeField]
    private Sprite upArrowImage;
    [SerializeField]
    private Sprite leftArrowImage;
    [SerializeField]
    private Sprite enterArrowImage;
    [SerializeField]
    private GameObject canvas;

    private const float START_FX = -410.0f * 0.8f;
    private const float START_SX = -350.0f * 0.8f;
    private const float START_TX = -290.0f * 0.8f;
    private const float SPACE_X = 80.0f * 0.8f;
    private const float START_Y = -30.0f * 0.8f;
    private const float SPACE_Y = -90.0f * 0.8f;
    private const int FIRSTLINE = 10;
    private const int SECONDLINE = 9;
    private const int THIRDLINE = 8;

    private string[] firstWords = {"q", "w", "e", "r", "t", "y", "u", "i", "o", "p",
                                    "a", "s", "d", "f", "g", "h", "j", "k", "l",
                                       "z", "x", "c", "v", "b", "n", "m", "."};
    private string[] secondWords = {"Q", "W", "E", "R", "T", "Y", "U", "I", "O", "P",
                                    "A", "S", "D", "F", "G", "H", "J", "K", "L",
                                       "Z", "X", "C", "V", "B", "N", "M", "-"};

    // Start is called before the first frame update
    void Start()
    {
        CreateKeyBoard();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void CreateKeyBoard()
    {
        for (int i = 0; i < firstWords.Length; i++)
        {
            GameObject obj = Instantiate(wordPad, Vector3.zero, Quaternion.identity);
            obj.GetComponent<WordPanelController_AR>().thisFirstWord = firstWords[i].ToCharArray()[0];
            obj.GetComponent<WordPanelController_AR>().thisSecondWord = secondWords[i].ToCharArray()[0];
            obj.transform.parent = wordPadParent.transform;
            obj.transform.localScale = new Vector3(1,1,1) * 0.8f;
            obj.transform.rotation = wordPadParent.transform.rotation;
            float x = START_FX;
            float y = START_Y;
            int max = FIRSTLINE;
            int r = i;
            if (i > SECONDLINE && i < (FIRSTLINE + SECONDLINE))
            {
                //Debug.Log("Second : " + firstWords[i]);
                x = START_SX;
                y += SPACE_Y;
                r = i - FIRSTLINE;
                max = SECONDLINE;
            }
            else if (i >= (FIRSTLINE + SECONDLINE))
            {
                //Debug.Log("Third : " + firstWords[i]);
                x = START_TX;
                y += SPACE_Y * 2;
                r = i - (FIRSTLINE + SECONDLINE);
                max = THIRDLINE;
            }
            obj.transform.localPosition = new Vector3(x + (SPACE_X * (r % max)), y, 0);
            PlayerNameManager_AR.WordPadList.Add(obj);
        }
        for (int i = 0; i < 2; i++) // バックボタンとFirstSecond切り替えボタン
        {
            GameObject obj = Instantiate(spetialPad, Vector3.zero, Quaternion.identity);
            obj.transform.parent = wordPadParent.transform;
            obj.transform.localScale = new Vector3(1,1,1) * 0.8f;
            obj.transform.rotation = wordPadParent.transform.rotation;
            if (i == 0)
            {
                obj.transform.Find("ArrowImage").GetComponent<Image>().sprite = leftArrowImage;
                obj.GetComponent<SpetialPanelController_AR>().key = "LeftArrow";
                obj.transform.localPosition = new Vector3(420 * 0.8f, START_Y, 0);
            }
            else if (i == 1)
            {
                obj.transform.Find("ArrowImage").GetComponent<Image>().sprite = upArrowImage;
                obj.GetComponent<SpetialPanelController_AR>().key = "UpArrow";
                obj.transform.localPosition = new Vector3(-400 * 0.8f, START_Y + (SPACE_Y * 2), 0);
            }

        }
        GameObject enterObj = Instantiate(enterPad, Vector3.zero, Quaternion.identity);
        enterObj.transform.parent = wordPadParent.transform;
        enterObj.transform.localScale = new Vector3(1,1,1) * 0.8f;
        enterObj.transform.Find("ArrowImage").GetComponent<Image>().sprite = enterArrowImage;
        enterObj.GetComponent<EnterPanelController_AR>().key = "Enter";
        enterObj.transform.localPosition = new Vector3(410 * 0.8f, -165 * 0.8f, 0);
        enterObj.transform.rotation = wordPadParent.transform.rotation;
    }

    public void ClickedEnabledBtn()
    {
        //wordPadParent.transform.SetParent(canvas.transform,false);
        wordPadParent.transform.SetAsLastSibling();
        //wordPadParent.transform.parent(canvas,false);
        wordPadParent.SetActive(true);
    }

}
