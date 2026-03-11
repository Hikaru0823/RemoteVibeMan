using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MovePanel_ButtonClick : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private const string selectmode_ = "select_mode_enter";
    const string DWELL_TIME = "dwell_time";
    private const string cooltime_flag_string = "coolime_flag";
    Image f_image;
    Button btn;
    //static Button s_btn;

    bool enter;
    //static bool btn_on;
    static bool once_on;

    int mode_type;
    float time = 0f;
    public static bool can_enter;

    // Start is called before the first frame update
    void Start()
    {
        can_enter = true;
        enter = false;
        f_image = GetComponentsInChildren<Image>()[1];
        btn = GetComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            can_enter = false;
            /*
            //連続再生なしの場合
            if (!BayatGames.SaveGameFree.SaveGame.Load<bool>(cooltime_flag_string, false))
            {
                once_on = true;
            }
            */
            once_on = true;
        });

        btn.interactable = false;
    }

    private void Update()
    {
        if (enter)
        {
            if (!can_enter)
            {
                f_image.fillAmount = 0f;
                return;
            }

            if (once_on)
                return;

            //クリック
            if (Input.GetMouseButtonDown(0))
            {
                if (mode_type != 2)
                    return;

                btn.onClick.Invoke();
            }

            if(mode_type != 2)
            {
                float max_t = BayatGames.SaveGameFree.SaveGame.Load<float>(DWELL_TIME, 2.0f);
                var anim = new AnimationCurve(new Keyframe(0, 0), new Keyframe(max_t, 1));
                time += Time.deltaTime;
                f_image.fillAmount = anim.Evaluate(time);
                if (time >= max_t)
                {
                    btn.onClick.Invoke();
                    time = 0f;
                    f_image.fillAmount = 0f;
                }
            }
        }


    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mode_type = BayatGames.SaveGameFree.SaveGame.Load<int>(selectmode_);

        Debug.Log("MovePanel_Enter");
        enter = true;

        if(mode_type == 2)
        {
            //クリック
            f_image.fillAmount = 1f;
        }
        else
        {
            //クリック以外
            f_image.fillAmount = 0f;
            time = 0f;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("MovePanel_Exit");
        enter = false;
        f_image.fillAmount = 0f;
        if (once_on)
            once_on = false;
    }

}
