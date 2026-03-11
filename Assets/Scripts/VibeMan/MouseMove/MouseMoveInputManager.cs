using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BayatGames.SaveGameFree;

public class MouseMoveInputManager : MonoBehaviour
{
    [SerializeField] private AudioClip ChargeEffectSound;
    private AudioSource this_AudioSouce;
    private MouseMoveDisplayer displayer;
    private Vector2 pre_MousePosition = default;
    private float Distance = 0;
    private bool isMouseMoveInput;
    private const int ActionPinNumber = 1;
    private GroupSessionLocal groupSession;
    private int MinThrehold = 3000;
    private int ThisThreshold_Level;
    private const float Unit_Threhold = 6000;
    private const int Threshold_MaxValue = 10, Threshold_MinValue = 1, Threshold_InitValue = 5;
    private const string Key_ThresholdValue = "MouseMoveThresholdValue";
    // Start is called before the first frame update
    void Start()
    {
        displayer = FindObjectOfType<MouseMoveDisplayer>();
        groupSession = FindObjectOfType<GroupSessionLocal>();
        this_AudioSouce = GetComponent<AudioSource>();

        ThisThreshold_Level = SaveGame.Load<int>(Key_ThresholdValue, Threshold_InitValue);
        Set_ThreholdValue(ThisThreshold_Level);
    }

    private void Update()
    {  
        if (groupSession.panelsetting_flag)
        {
            pre_MousePosition = default;
            return;
        } 
        if (!IsMouseMoveInput)
        {
            pre_MousePosition = default;
            return;
        }
        Vector2 mouse_position = Input.mousePosition;
        if(pre_MousePosition == default)
        {
            pre_MousePosition = mouse_position;
            return;
        }

        float distance = Get_Distance(mouse_position, pre_MousePosition);
        Distance += distance;
        bool is_max = Try_MouseAction(Distance);
        if (is_max) Distance = 0;
        displayer.SetValue(Distance / MaxMoveDistance);
        pre_MousePosition = mouse_position;
    }

    private float Get_Distance(Vector2 to_point, Vector2 from_point)
    {
        float distance = Mathf.Sqrt(Mathf.Pow(to_point.x - from_point.x, 2) + Mathf.Pow(to_point.y - from_point.y, 2));
        return distance;
    }

    private bool Try_MouseAction(float distance)
    {
        if (distance < MaxMoveDistance) return false;
        LocalPortPanel_Manager portManager = Get_LocalPortPanel();
        if (portManager == null) return false;
        this_AudioSouce.PlayOneShot(ChargeEffectSound);
        portManager.ClickPinButton();
        return true;
    }

    private LocalPortPanel_Manager Get_LocalPortPanel()
    {
        LocalPortPanel_Manager[] localPortPanels = FindObjectsOfType<LocalPortPanel_Manager>();
        foreach(LocalPortPanel_Manager portManager in localPortPanels)
        {
            if (portManager.PinNumber != ActionPinNumber) continue;

            return portManager;
        }
        return null;
    }

    public void Up_Threshold() { Set_ThreholdValue(ThisThreshold_Level+1); }
    public void Down_Threshold() { Set_ThreholdValue(ThisThreshold_Level-1); }

    private void Set_ThreholdValue(int value)
    {
        int set_value = Mathf.Clamp(value, Threshold_MinValue, Threshold_MaxValue);
        ThisThreshold_Level = set_value;
        displayer.Set_Threshold_Value(set_value);
        Distance = 0;
        displayer.SetValue(Distance);
        SaveGame.Save<int>(Key_ThresholdValue, ThisThreshold_Level);
    }

    public bool IsMouseMoveInput 
    { private get
        {
            return isMouseMoveInput;
        }
        set
        {
            isMouseMoveInput = value;
            FindObjectOfType<MouseMoveDisplayer>().SetActive(value);
        }
    }
    
    private float MaxMoveDistance { get { return Unit_Threhold * (ThisThreshold_Level - 1) + MinThrehold; } }
}
