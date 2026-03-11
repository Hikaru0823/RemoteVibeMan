using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Panel_LinkLine_Manager : MonoBehaviour
{
    [SerializeField]
    GameObject linkline_obj;
    static GameObject ll_obj;
    static List<GameObject> linkline_obj_list;

    static List<Mix_LocalPortPanel_Manager> mixpanel_script_list;

    //線を描くとこ
    static Transform _parent;

    //ローカルのやつ
    static GroupSessionLocal _GSL;
    //オンラインのやつ
    static OnlinePortPanelStates _OPPS;

    private void Start()
    {
        ll_obj = linkline_obj;
        try
        {
            _GSL = FindObjectOfType<GroupSessionLocal>();
            _parent = _GSL.panel_parent.transform;
        }
        catch(System.Exception e)
        {
            Debug.Log(e);
        }
        try
        {
            _OPPS = FindObjectOfType<OnlinePortPanelStates>();
            _parent = _OPPS.panel_parent.transform;
        }
        catch (System.Exception e)
        {
            Debug.Log(e);
        }
    }

    public static void ResetDataList()
    {
        Reset_LinkLineObject();
        linkline_obj_list = new List<GameObject>();
        mixpanel_script_list = new List<Mix_LocalPortPanel_Manager>();
    }

    /// <summary>
    /// ミックスパネルのスクリプトを追加する
    /// </summary>
    /// <param name="mlppm"></param>
    public static void Add_MixPanelScript(Mix_LocalPortPanel_Manager mlppm)
    {
        if (mixpanel_script_list == null)
            mixpanel_script_list = new List<Mix_LocalPortPanel_Manager>();

        mixpanel_script_list.Add(mlppm);
    }

    /// <summary>
    /// ミックスパネルのスクリプトを削除する
    /// </summary>
    /// <param name="mlppm"></param>
    public static void Reject_MixPanelScript(Mix_LocalPortPanel_Manager mlppm)
    {
        mixpanel_script_list.Remove(mlppm);
    }

    /// <summary>
    /// 保存した線を消します
    /// </summary>
    public static void Reset_LinkLineObject()
    {
        if (linkline_obj_list != null)
        {
            foreach (var obj in linkline_obj_list)
            {
                Destroy(obj);
            }
        }
    }

    /// <summary>
    /// カード同士を結ぶ線を作ります
    /// </summary>
    /// <returns></returns>
    public static IEnumerator CretateLinkLine()
    {
        Debug.Log("CretateLinkLine");
        //Debug.Log("mixpanel_script_list.Count:" + mixpanel_script_list.Count);

        if (mixpanel_script_list == null)
            yield break;

        if (mixpanel_script_list.Count == 0)
            yield break;

        if (linkline_obj_list == null)
            linkline_obj_list = new List<GameObject>();

        foreach (var mlppm in mixpanel_script_list)
        {
            var tg_1 = mlppm.parent_obj;
            foreach (var _obj in mlppm.pin_number_list.Values)
            {
                if (_obj != 9)
                {
                    GameObject tg_2;
                    if (!PhotonNetwork.connected)
                    {
                        tg_2 = _GSL.CardNumber_CardObject_Dic["No." + _obj];
                    }
                    else
                    {
                        tg_2 = _OPPS.CardNumber_CardObject_Dic["No." + _obj];
                    }
                    //var _x = tg_1.transform.position.x - tg_2.transform.position.x;
                    //var _y = tg_1.transform.position.y - tg_2.transform.position.y;
                    var _x = tg_1.transform.localPosition.x - tg_2.transform.localPosition.x;
                    var _y = tg_1.transform.localPosition.y - tg_2.transform.localPosition.y;
                    Debug.Log(_x);
                    Debug.Log(_y);

                    var dist = Mathf.Sqrt(Mathf.Pow(_x, 2) + Mathf.Pow(_y, 2));

                    var obj = Instantiate(ll_obj);
                    obj.transform.SetParent(_parent, false);
                    obj.transform.SetAsFirstSibling();
                    obj.GetComponent<RectTransform>().sizeDelta = new Vector2(dist, 5);
                    obj.GetComponent<UnityEngine.UI.Image>().color = mlppm.this_image_color;
                    obj.transform.localPosition = new Vector3(tg_1.transform.localPosition.x + /*(Mathf.Sign(-1 * _x) * (dist / 2))*/ (-_x / 2), tg_1.transform.localPosition.y + /*(Mathf.Sign(-1 * _y) * (5 / 2))*/ (-_y / 2), tg_1.transform.localPosition.z);
                    Debug.Log("Mathf.Atan2(_x,_y):" + Mathf.Atan2(_x, _y));
                    Debug.Log("Mathf.Atan(_y/_x):" + Mathf.Atan((_y / _x)));
                    obj.transform.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(_y, _x) * 360 / (2 * Mathf.PI));

                    linkline_obj_list.Add(obj);
                }
            }

        }

        yield return null;
    }

    
    /// <summary>
    /// カード同士を結ぶ線を作ります
    /// </summary>
    /// <param name="tg_1">ターゲット1</param>
    /// <param name="tg_2">ターゲット2</param>
    /// <param name="color">色</param>
    /// <param name="parent">親になるオブジェクト</param>
    /// <returns></returns>
    public static IEnumerator CretateLinkLine(GameObject tg_1, GameObject tg_2, Color color, Transform parent)
    {
        if (linkline_obj_list == null)
            linkline_obj_list = new List<GameObject>();

        //var _x = tg_1.transform.position.x - tg_2.transform.position.x;
        //var _y = tg_1.transform.position.y - tg_2.transform.position.y;
        var _x = tg_1.transform.localPosition.x - tg_2.transform.localPosition.x;
        var _y = tg_1.transform.localPosition.y - tg_2.transform.localPosition.y;
        Debug.Log(_x);
        Debug.Log(_y);

        var dist = Mathf.Sqrt(Mathf.Pow(_x, 2)+ Mathf.Pow(_y, 2));

        var obj = Instantiate(ll_obj);
        obj.transform.SetParent(parent,false);
        obj.transform.SetAsFirstSibling();
        obj.GetComponent<RectTransform>().sizeDelta = new Vector2(dist, 5);
        obj.GetComponent<UnityEngine.UI.Image>().color = color;
        obj.transform.localPosition = new Vector3(tg_1.transform.localPosition.x + (-_x/2), tg_1.transform.localPosition.y + (-_y / 2), tg_1.transform.localPosition.z);
        Debug.Log("Mathf.Atan2(_x,_y):"+Mathf.Atan2(_x, _y));
        Debug.Log("Mathf.Atan(_y/_x):" + Mathf.Atan((_y/_x)));
        obj.transform.localEulerAngles = new Vector3(0,0, Mathf.Atan2(_y,_x) * 360 / (2 * Mathf.PI));

        linkline_obj_list.Add(obj);

        yield return null;
    }

}
