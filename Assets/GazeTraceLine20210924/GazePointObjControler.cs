using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GazePointObjControler : MonoBehaviour
{
    [SerializeField]
    GameObject controlTarget_Obj;

    float pos_z = 10;
    GazeLinkLine_Create _GLLC;

    // Start is called before the first frame update
    void Start()
    {
        _GLLC = FindObjectOfType<GazeLinkLine_Create>();
        //pos_z = Camera.main.gameObject.transform.position.z + 10;
    }

    // Update is called once per frame
    void Update()
    {
        var plot = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, pos_z));
        controlTarget_Obj.transform.position = plot;

        var point = Camera.main.WorldToScreenPoint(plot);
        StartCoroutine(_GLLC.GazeLinkLineManager(new Vector2(point.x, point.y)));
    }
}
