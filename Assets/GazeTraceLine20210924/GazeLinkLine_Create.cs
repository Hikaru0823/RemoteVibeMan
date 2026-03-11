using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// GazeTraceを作成するスクリプト
/// 使用するシーン内に配置すること
/// staticの変数が調節できる
/// </summary>
public class GazeLinkLine_Create : MonoBehaviour
{
    const float gazeLinkLineRejectTime = 0.5f;//Traceを分割する秒数

    static float gazeLinkLineInterval = 3f;//何秒間Traceを表示するか
    static bool gazeLinkLineFlag = false;//Traceの有効・無効切替
    static Color gazeLinkLineColor = new Color(1f, 0f, 0f);//Traceの色
    static float gazeLinkLineSize = 5;//Traceの太さ

    [SerializeField]
    Transform gazeLinkLineCanvas_Transform;
    [SerializeField]
    GameObject gazeLinkLine_Obj;//Traceを構築するObj
    [SerializeField]
    GameObject gazePointer_Obj;//Traceの元になるObj
    [SerializeField]
    Toggle gazeTrace_Toggle;//なければないで良し
    [SerializeField]
    GameObject gazeTraceValueChangeCover_Obj;//設定変更中は、操作できないようにするオブジェクト

    Dictionary<float, List<GameObject>> gazeLinkLineObj_Dic;
    List<List<GameObject>> gazeLinkLineObj_List_List;
    Vector2 _oldGazePoint = new Vector2(-1, -1);
    float gazeLinkLineTimer;
    int loops;
    GameObject g_obj;
    IEnumerator traceCreateCoroutine;

    // Start is called before the first frame update
    IEnumerator Start()
    {
        if (gazeTraceValueChangeCover_Obj != null)
        {
            if (gazeLinkLineFlag)
                gazeTraceValueChangeCover_Obj.GetComponent<Image>().color = new Color(0, 0, 0, 0f);
            else
            {
                if (!gazeTraceValueChangeCover_Obj.activeSelf)
                    gazeTraceValueChangeCover_Obj.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);
            }
            gazeTraceValueChangeCover_Obj.SetActive(true);
        }
        gazeLinkLineFlag = false;
        yield return new WaitForEndOfFrame();
        yield return new WaitForSeconds(0.5f);

        //初期化
        gazeLinkLineInterval = OptionManager.GazeTrace_Time;
        gazeLinkLineFlag = OptionManager.GazeTrace_Flag;
        gazeLinkLine_Obj.GetComponent<Image>().color = new Color(OptionManager.GazeTrace_Color.r,
                                                                    OptionManager.GazeTrace_Color.g,
                                                                        OptionManager.GazeTrace_Color.b,
                                                                            1.0f);
        gazeLinkLineSize = OptionManager.GazeTrace_Width;

        //ポインター
        if (g_obj == null)
            g_obj = Instantiate(gazePointer_Obj);
        g_obj.GetComponent<SpriteRenderer>().enabled = false;//見えなくする

        //初期化
        loops = -1;
        if (gazeLinkLineObj_Dic == null)
            gazeLinkLineObj_Dic = new Dictionary<float, List<GameObject>>();
        else
        {
            gazeLinkLineTimer = 0;
            _oldGazePoint = new Vector2(-1, -1);
            foreach (var list in gazeLinkLineObj_Dic)
            {
                foreach (var obj in list.Value)
                {
                    Destroy(obj);
                }
            }
        }

        //トグル使うならどうぞ
        if (gazeTrace_Toggle != null)
        {
            gazeTrace_Toggle.isOn = true;
            gazeTrace_Toggle.onValueChanged.AddListener(delegate
            {
                gazeLinkLineFlag = gazeTrace_Toggle.isOn;
            });
        }

        yield return new WaitForEndOfFrame();
        gazeLinkLineFlag = OptionManager.GazeTrace_Flag;
        if (gazeTraceValueChangeCover_Obj != null)
        {
            if (gazeLinkLineFlag)
                gazeTraceValueChangeCover_Obj.SetActive(false);
            else
                gazeTraceValueChangeCover_Obj.GetComponent<Image>().color = new Color(0, 0, 0, 0.6f);
        }
    }

    /// <summary>
    /// Traceを作成するコルーチンを管理するコルーチン
    /// これを外部から呼び出す
    /// 使用例に関しては、GazePointObjControler.csを参照すること
    /// </summary>
    /// <param name="point"></param>
    /// <returns></returns>
    public IEnumerator GazeLinkLineManager(Vector2 point)
    {
        if (!gazeLinkLineFlag)
            yield break;

        int time = (int)(gazeLinkLineTimer / gazeLinkLineRejectTime);
        //描画
        if (_oldGazePoint.x == -1)
        {
            //初期値
            _oldGazePoint = point;
        }
        else
        {
            if (traceCreateCoroutine == null)
            {
                traceCreateCoroutine = CreateGazeLinkLine(_oldGazePoint, point, time);
                yield return StartCoroutine(traceCreateCoroutine);
                _oldGazePoint = point;
                traceCreateCoroutine = null;
            }
        }
    }

    /// <summary>
    /// リセットするメソッド
    /// </summary>
    public void StateReset_Method()
    {
        StartCoroutine(Start());
    }

    public void gazeLinkLineBoolReset()
    {
        gazeLinkLineFlag = !gazeLinkLineFlag;
        var enableKey = "gazeTraceEnable_Key";

        int _v = 0;
        if (gazeLinkLineFlag)
            _v = 1;
        BayatGames.SaveGameFree.SaveGame.Save(enableKey, _v);
    }

    #region<<Traceを作成するコルーチン>>

    private void FixedUpdate()
    {
        if (gazeLinkLineFlag)
        {
            if (_oldGazePoint.x == -1)
                return;

            gazeLinkLineTimer += Time.deltaTime;

            //削除
            if (gazeLinkLineTimer >= gazeLinkLineInterval)
            {
                float calcTime = gazeLinkLineTimer - gazeLinkLineInterval;
                int l = (int)(calcTime / gazeLinkLineRejectTime);
                if (loops != l)
                {
                    //Debug.Log("loops:" + l);
                    loops = l;
                    if (gazeLinkLineObj_Dic.ContainsKey(loops))
                    {
                        //Debug.Log("Destroy!");
                        foreach (var obj in gazeLinkLineObj_Dic[loops])
                        {
                            Destroy(obj);
                        }
                        gazeLinkLineObj_Dic.Remove(loops);

                    }
                }
            }
        }
        else
        {
            if (_oldGazePoint.x != -1)
            {
                //初期化
                gazeLinkLineTimer = 0;
                loops = -1;
                _oldGazePoint = new Vector2(-1, -1);
                foreach (var list in gazeLinkLineObj_Dic)
                {
                    foreach (var obj in list.Value)
                    {
                        Destroy(obj);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Traceを作成するコルーチン
    /// </summary>
    /// <param name="vec_1">1つ前の座標</param>
    /// <param name="vec_2">今の座標</param>
    /// <param name="time">割り振られる場所</param>
    /// <returns></returns>
    IEnumerator CreateGazeLinkLine(Vector2 vec_1, Vector2 vec_2, int time)
    {
        var _x = vec_1.x - vec_2.x;
        var _y = vec_1.y - vec_2.y;
        var dist = Mathf.Sqrt(Mathf.Pow(_x, 2) + Mathf.Pow(_y, 2));

        var obj = Instantiate(gazeLinkLine_Obj);
        obj.name = time.ToString();
        obj.transform.SetParent(gazeLinkLineCanvas_Transform, false);
        obj.transform.SetAsFirstSibling();
        obj.GetComponent<RectTransform>().sizeDelta = new Vector2(dist, gazeLinkLineSize);
        //Debug.Log("Size:" + dist + ":" + gazeLinkLineSize);
        obj.transform.position = new Vector3(vec_1.x + (-_x / 2), vec_1.y + (-_y / 2), 0);
        //Debug.Log("Mathf.Atan2(_x,_y):" + Mathf.Atan2(_x, _y));
        //Debug.Log("Mathf.Atan(_y/_x):" + Mathf.Atan((_y / _x)));
        obj.transform.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(_y, _x) * 360 / (2 * Mathf.PI));
        if (!gazeLinkLineObj_Dic.ContainsKey(time))
        {
            gazeLinkLineObj_Dic.Add(time, new List<GameObject>());
        }
        gazeLinkLineObj_Dic[time].Add(obj);

        yield return null;

    }

    #endregion
}
