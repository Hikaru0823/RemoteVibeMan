using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GazeTraceDropdownITem : MonoBehaviour
{
    static Color[] eight_colors = new Color[8] { new Color(0,0,0), new Color(1,0,0), new Color(1,1,0),
                                                new Color(1,0,1), new Color(0,1,0), new Color(0,1,1),
                                                new Color(0,0,1), new Color(1,1,1)};

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("item name:" + gameObject.name.Split('m')[1].Substring(1, 1));
        int num = int.Parse(gameObject.name.Split('m')[1].Substring(1, 1));
        var imgs = GetComponentsInChildren<UnityEngine.UI.Image>();
        Debug.Log("item image length: " + imgs.Length);
        imgs[imgs.Length - 1].color = eight_colors[num];
    }
}
