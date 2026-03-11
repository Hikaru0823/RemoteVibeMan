using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class _ButtonEvent : MonoBehaviour//, IPointerEnterHandler, IPointerExitHandler
{
    private bool mouseOver_bool;
    float time = 0f;

    private VibeManStates VS;
    private Button _button;
    private Image _button_image;

    // Start is called before the first frame update
    void Start()
    {
        mouseOver_bool = false;
        _button = GetComponent<Button>();
        _button_image = GetComponent<Image>();
        VS = FindObjectOfType<VibeManStates>();
    }
    /*
    private void FixedUpdate()
    {
        if (mouseOver_bool)
        {
            time += Time.deltaTime;
            if (time >= VS.dwell_time)
            {
                _button.onClick.Invoke();
                time = 0f;
            }
        }
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (VibeManStates.selectmode_flag == 0)
        {
            //_button_image.raycastTarget = false;
            mouseOver_bool = true;
        }
        else if(VibeManStates.selectmode_flag == 2)
        {
            //_button_image.raycastTarget = false;
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (VibeManStates.selectmode_flag == 0)
        {
            //_button_image.raycastTarget = true;
            time = 0f;
            mouseOver_bool = false;
        }
    }
    */
}
