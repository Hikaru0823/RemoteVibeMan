using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Linq;
using System;
using System.IO;

public class ButtonConbine : MonoBehaviour
{
    private static bool local_flag;

    RectTransform rt;
    Collider2D c2d;
    ButtonMouseOver BMO;
    LocalPortPanel_Manager LPPM;
    OnlinePortPanel_Manager OPPM;
    [SerializeField]
    DragMoveButton DMB;
    [SerializeField]
    GameObject imageobj_conbine_parent_obj;
    [SerializeField]
    GameObject imageobj_conbine_child_obj;

    private static GroupSessionLocal GSL;
    private static OnlinePortPanelStates OPPS;


    private static PhotonVideoChatManager PVCM;

    //List<RectTransform> rt_parent_list;
    //Dictionary<int,List<RectTransform>> rt_list;
    List<RectTransform> rt_list;
    List<Collider2D> c2d_list;
    Collider2D[] results;
    [SerializeField]
    ContactFilter2D contactfitter;
    bool overlap_flag;
    bool overlap_testanimation_bool;
    bool overlap_first_flag;

    IEnumerator overlapanimation_cor;
    List<GameObject> conbine_obj_list;
    private GameObject target_obj;

    Vector3 prev_scale;
    int target_num;
    float target_parent_scale_x, target_parent_scale_y;
    Collider2D target_c2d;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
    }

    // Start is called before the first frame update
    void Start()
    {
        c2d = GetComponent<Collider2D>();
        results = new Collider2D[4];
        //contactfitter = new ContactFilter2D();
        contactfitter.useTriggers = true;
        //rt_parent_list = new List<RectTransform>(); 
        //rt_list = new Dictionary<int, List<RectTransform>>();//new List<RectTransform>();
        BMO = GetComponent<ButtonMouseOver>();
        if (!PhotonNetwork.connected)
        {
            local_flag = true;
            LPPM = GetComponent<LocalPortPanel_Manager>();
            GSL = FindObjectOfType<GroupSessionLocal>();
        }
        else
        {
            local_flag = false;
            OPPM = GetComponent<OnlinePortPanel_Manager>();
            OPPS = FindObjectOfType<OnlinePortPanelStates>();
        }

        PVCM = FindObjectOfType<PhotonVideoChatManager>();
        overlap_first_flag = false;
        conbine_obj_list = new List<GameObject>();

        prev_scale = new Vector3(rt.localScale.x, rt.localScale.y, rt.localScale.z);
    }

    public void Prev_Scale_Change()
    {
        prev_scale = new Vector3(rt.localScale.x, rt.localScale.y, rt.localScale.z);
    }

    void FixedUpdate()
    {

        if (DMB.ondrag_flag)
        {
            Debug.Log("Ondrag_Flag");
            if (!overlap_first_flag)
            {
                Overlap_First();
            }
            else
            {
                Debug.Log("OverLaps_Here");
                //CheckOverlap();
                CheckOverlap_Collider();
            }
        }
    }

    void Overlap_First()
    {
        //rt_list = new List<RectTransform>();
        overlap_testanimation_bool = false;
        /*
        foreach (var obj in GSL.panel_objs)
        {
            if (obj != this.gameObject)
            {
                rt_list.Add(obj.GetComponent<RectTransform>());
            }
        }
        */
    }

    public void OverlapParentTarget_Set(RectTransform rt)
    {
        //rt_parent_list.Add(rt);
    }

    public void OverlapTarget_Set(int num,List<RectTransform> list)
    {
        Debug.Log("OverlapTargetSet:" + num);
        //rt_list = new List<RectTransform>();
        //rt_list.Add(rt_list.Count(),list);
        rt_list = list;
        /*
        var a = list[0].GetComponentInParent<GameObject>().transform.localScale;
        target_parent_scale_x = a.x;
        target_parent_scale_y = a.y;
        */
        if (!overlap_first_flag)
            overlap_first_flag = true;
    }

    public void OverlapTargetCollider_Set(int num, List<Collider2D> colider)
    {
        Debug.Log("OverlapTargetSet:" + num);
        //rt_list = new List<RectTransform>();
        //rt_list.Add(rt_list.Count(),list);
        c2d_list = colider;
        /*
        var a = list[0].GetComponentInParent<GameObject>().transform.localScale;
        target_parent_scale_x = a.x;
        target_parent_scale_y = a.y;
        */
        if (!overlap_first_flag)
            overlap_first_flag = true;
    }

    void CheckOverlap()
    {
        overlap_flag = false;
        var rc1 = new Rect(rt.position.x, rt.position.y, rt.rect.width * rt.gameObject.transform.localScale.x, rt.rect.height * rt.gameObject.transform.localScale.y);
        /*
        var r = rt.rect;
        r.center = rt.TransformPoint(r.center);
        r.size = rt.TransformVector(r.size);
        var rc1 = new Rect(r.position.x, r.position.y, r.width, r.height);
        */

        foreach (var obj in rt_list/*[parent_num]*/)
        {
            /*
            var r2 = obj.rect;
            r2.center = obj.TransformPoint(r2.center);
            r2.size = obj.TransformVector(r2.size);
            var rc2 = new Rect(r2.position.x, r2.position.y, r2.width , r2.height );
            */
            var rc2 = new Rect(obj.position.x, obj.position.y, obj.rect.width /** target_parent_scale_x*/, obj.rect.height /** target_parent_scale_y*/);

            Debug.Log("obj.rect.width" + obj.rect.width);
            if(rc1.Overlaps(rc2))
            {
                overlap_flag = true;
                if (!overlap_testanimation_bool)
                {
                    
                    overlap_testanimation_bool = true;
                    target_obj = obj.gameObject;
                    target_obj.GetComponentsInChildren<UnityEngine.UI.Image>()[1].enabled = true;
                    //target_num = rt_list/*[parent_num]*/.IndexOf(obj);

                    overlapanimation_cor = OverLap_TestAnimation(obj.gameObject);
                    StartCoroutine(overlapanimation_cor);
                    Debug.Log("Overlap" + target_num + "animation");
                }
                break;
            }
            else
            {
                if (overlap_testanimation_bool)
                {
                    try
                    {
                        StopCoroutine(overlapanimation_cor);
                    }
                    catch (System.Exception e)
                    {
                        Debug.Log(e);
                    }
                    rt.localScale = prev_scale;
                    target_obj.GetComponentsInChildren<UnityEngine.UI.Image>()[1].enabled = false;
                    overlap_testanimation_bool = false;
                }
            }
        }
            /*
        }
        else
        {
            if (overlap_testanimation_bool)
            {
                StopCoroutine(overlapanimation_cor);
                rt.localScale = prev_scale;
                target_obj.GetComponentsInChildren<UnityEngine.UI.Image>()[1].enabled = false;
                overlap_testanimation_bool = false;
            }
        }
        */
    }

    void CheckOverlap_Collider()
    {
        c2d.OverlapCollider(contactfitter, results);

        Debug.Log("overlap_testanimation_bool" + overlap_testanimation_bool);
        Debug.Log("overlap_flag" + overlap_flag);

        if (!overlap_testanimation_bool)
        {
            foreach (var _obj in c2d_list/*[parent_num]*/)
            {
                //Debug.Log("c2d.IsTouching(obj)" + c2d.IsTouching(_obj, new ContactFilter2D()));

                if (results.Contains(_obj))
                {
                    Debug.Log("Contain_Collider");

                    overlap_flag = true;
                    if (!overlap_testanimation_bool)
                    {
                        target_c2d = _obj;
                        var obj = rt_list[(c2d_list.IndexOf(_obj))];
                        if(obj == null)
                        {
                            break;
                        }
                        overlap_testanimation_bool = true;
                        target_obj = obj.gameObject;
                        target_obj.GetComponentsInChildren<UnityEngine.UI.Image>()[1].enabled = true;
                        target_num = rt_list/*[parent_num]*/.IndexOf(obj);

                        overlapanimation_cor = OverLap_TestAnimation(obj.gameObject);
                        StartCoroutine(overlapanimation_cor);
                        Debug.Log("Overlap" + target_num + "animation");
                        break;
                    }
                }
                /*
                else
                {
                    if (overlap_testanimation_bool)
                    {
                        StopCoroutine(overlapanimation_cor);
                        rt.localScale = prev_scale;
                        target_obj.GetComponentsInChildren<UnityEngine.UI.Image>()[1].enabled = false;
                        overlap_testanimation_bool = false;
                    }
                }
                */
            }
        }
        else
        {
            if (!results.Contains(target_c2d))
            {
                //コライダー間の移動
                if (overlap_testanimation_bool)
                {
                    try
                    {
                        StopCoroutine(overlapanimation_cor);
                    }
                    catch (System.Exception e)
                    {
                        Debug.Log(e);
                    }
                    rt.localScale = prev_scale;
                    target_obj.GetComponentsInChildren<UnityEngine.UI.Image>()[1].enabled = false;
                    overlap_testanimation_bool = false;
                    overlap_flag = false;
                }
            }
            else
            {

                //Debug.Log("contactfitter.isFiltering:" + contactfitter.isFiltering);
                //Debug.Log("c2d.IsTouching(target_c2d):" + c2d.IsTouching(target_c2d));

                /*
                if (results[1] != null)
                    Debug.Log("results[1]:" + results[1].name);
                else
                {
                    //コライダー間の移動
                    if (overlap_testanimation_bool)
                    {
                        StopCoroutine(overlapanimation_cor);
                        rt.localScale = prev_scale;
                        target_obj.GetComponentsInChildren<UnityEngine.UI.Image>()[1].enabled = false;
                        overlap_testanimation_bool = false;
                        overlap_flag = false;
                    }
                }
                */
            }
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("Exit");
        //コライダー間の移動
        try
        {
            StopCoroutine(overlapanimation_cor);
        }
        catch(System.Exception e)
        {
            Debug.Log(e);
        }
        rt.localScale = prev_scale;
        try
        {
            target_obj.GetComponentsInChildren<UnityEngine.UI.Image>()[1].enabled = false;
        }
        catch(System.Exception e)
        {
            Debug.Log(e);
        }
        overlap_testanimation_bool = false;
        overlap_flag = false;
        results = new Collider2D[4];
    }

    /// <summary>
    /// 外部呼出し
    /// </summary>
    public IEnumerator OnPointerUp()
    {
        Debug.Log("overlap_flag:::" + overlap_flag);
        if (overlap_flag)
        {
            if (target_obj == null)
                yield break;

            Debug.Log("データ受注");
            try
            {
                StopCoroutine(overlapanimation_cor);
            }
            catch (System.Exception e)
            {
                Debug.Log(e);
            }
            DMB.PrevPos();
            rt.localScale = prev_scale;
            target_obj.GetComponentsInChildren<UnityEngine.UI.Image>()[1].enabled = false;

            var ds = new DataSet();
            if(local_flag)
                yield return ds = LPPM.ReturnDataSet(ds);
            else
                yield return ds = OPPM.ReturnDataSet(ds);
            //target_obj.GetComponent<ButtonConbine>().AlignmentAndNewCardCreate(ds);
            var mlppm = target_obj.GetComponentInParent<Mix_LocalPortPanel_Manager>();
            ///int mix_pin_number = mlppm.pin_number;
            if (!mlppm.pin_number_list.ContainsKey(target_num))
            {
                mlppm.pin_number_list.Add(target_num, ds.original_pin_number);
                mlppm.image_name_list.Add(target_num, ds.image_name);
            }
            else
            {
                mlppm.pin_number_list[target_num] = (ds.original_pin_number);
                mlppm.image_name_list[target_num] = (ds.image_name);
            }
            ds.DataSetting(target_obj.GetComponentsInChildren<UnityEngine.UI.Image>()[0], target_obj.GetComponentInChildren<UnityEngine.UI.RawImage>(), target_obj.GetComponentInChildren<TMPro.TextMeshProUGUI>());
            mlppm.mcs.FourImageName[target_num] = ToRelativePath(ds.image_name);
            Debug.Log("ds.image_name:" + ds.image_name);
            mlppm.mcs.FourNumber[target_num] = ds.original_pin_number.ToString();
            mlppm.XML_Write();
            Debug.Log("Target_num:" + target_num);

            overlap_flag = false;
            overlap_testanimation_bool = false;

            mlppm.DrawLinkLine();
        }
        //overlap_first_flag = false;
    }

    private string ToRelativePath(string absolute_path)
    {
        if (!Path.IsPathRooted(absolute_path)) return absolute_path;

        UnityEngine.Debug.Log(absolute_path);
        Uri base_uri = new Uri(Application.dataPath + "\\");
        Uri target_uri = new Uri(absolute_path);

        Uri relative_uri = base_uri.MakeRelativeUri(target_uri);
        string relative_path = relative_uri.ToString();

        relative_path = relative_path.Replace('/', '\\');
        return relative_path;
    }
    /*
    /// <summary>
    /// 外部内部呼び出し
    /// </summary>
    public void AlignmentAndNewCardCreate(DataSet dataset)
    {
        Debug.Log("整列開始");
        //整列
        var image_objs = imageobj_conbine_parent_obj.GetComponentsInChildren<UnityEngine.UI.Image>();
        var length = image_objs.Length;
        if(length == 1)
        {
            image_objs[0].gameObject.transform.localScale = image_objs[0].gameObject.transform.localScale * 0.5f;
        }
        int x_l = 0;
        int y_l = 0;
        if (length < 4)
        {
            x_l = 2;
            y_l = 2;
        }
        else if (length < 6)
        {
            x_l = 2;
            y_l = 3;
        }
        else if (length < 9)
        {
            x_l = 3;
            y_l = 3;
        }
        //length = length;
        float ds_x = 1.0f / x_l;
        float ds_y = 1.0f / y_l;
        for (int i = 0; i < length; i++)
        {
            var x_ = ds_x * ((i % x_l) + (0.5f));
            var y_ = 1f - (ds_y * ((i % x_l) + (0.5f)));
            var image_rt = image_objs[i].GetComponent<RectTransform>();
            image_rt.pivot = new Vector2(x_, y_);
            image_rt.offsetMax = new Vector2(0f, 0f);
            image_rt.offsetMin = new Vector2(0f, 0f);
        }

        Debug.Log("新カード追加");
        //重ねる
        var obj = Instantiate(imageobj_conbine_child_obj);
        obj.transform.SetParent(imageobj_conbine_parent_obj.transform, false);
        //length = length;
        float x_p = ds_x * ((length % x_l) + (0.5f));//(1 / (x_l + 1)) * (1 + (length % x_l));
        float y_p = 1f - (ds_y * ((int)(length / x_l) + (0.5f)));//(1 / (y_l + 1)) * (1 + (length % y_l));
        var i_rt = obj.GetComponentInChildren<UnityEngine.UI.Image>().GetComponent<RectTransform>();
        var ri_rt = obj.GetComponentInChildren<UnityEngine.UI.RawImage>().GetComponent<RectTransform>();
        i_rt.pivot = new Vector2(x_p, y_p);
        i_rt.offsetMax = new Vector2(0f, 0f);
        i_rt.offsetMin = new Vector2(0f, 0f);
        ri_rt.pivot = new Vector2(x_p, y_p);
        ri_rt.offsetMax = new Vector2(0f, 0f);
        ri_rt.offsetMin = new Vector2(0f, 0f);
        conbine_obj_list.Add(obj);
        dataset.DataSetting(obj.GetComponentInChildren<UnityEngine.UI.Image>(), obj.GetComponentInChildren<UnityEngine.UI.RawImage>());
    }
    */

    IEnumerator OverLap_TestAnimation(GameObject t_obj)
    {
        //prev_scale = rt.localScale;
        var t_rt = t_obj.GetComponent<RectTransform>();
        float max_time = 1f;
        var ani_x = new AnimationCurve(new Keyframe(0f,rt.localScale.x), new Keyframe(max_time, t_rt.localScale.x));
        var ani_y = new AnimationCurve(new Keyframe(0f, rt.localScale.y), new Keyframe(max_time, t_rt.localScale.y));
        float time = 0f;
        while (true)
        {
            time += Time.deltaTime;
            rt.localScale = new Vector3(ani_x.Evaluate(time), ani_y.Evaluate(time), rt.localScale.z);
            if(time > max_time)
            {
                break;
            }
            yield return null;
        }
    }

    public class DataSet
    {
        public string image_name { get; set; }
        public Vector2 image_size { get; set; }
        public Quaternion image_rot {get; set;}
        public bool image_webcam_flag { get; set; }
        public int original_pin_number { get; set; }

        /// <summary>
        /// 受け取ったデータに元に画像データを反映する
        /// </summary>
        /// <param name="image"></param>
        /// <param name="rawimage"></param>
        public void DataSetting(UnityEngine.UI.Image image, UnityEngine.UI.RawImage rawimage, TMPro.TextMeshProUGUI text)
        {
            if (!PhotonNetwork.connected)
            {
                text.text = "No." + original_pin_number.ToString();
                if (!image_webcam_flag)
                {
                    //画像
                    image.enabled = true;
                    rawimage.enabled = false;

                    Debug.Log("image_name:" + image_name);
                    if (local_flag)
                        image.sprite = GSL.texture_dic[image_name];
                    else
                        image.sprite = OPPS.texture_dic[image_name];
                    image.gameObject.transform.localScale = image_size;
                    //image.gameObject.transform.localRotation = image_rot;
                    
                }
                else
                {
                    //Webcam
                    image.enabled = false;
                    rawimage.enabled = true;

                    var tex = PVCM.LocalWebCamera(PVCM.webcamdevice_list.IndexOf(image_name), true, original_pin_number);
                    rawimage.texture = tex;
                    rawimage.gameObject.transform.localScale = image_size;
                    //rawimage.gameObject.transform.localRotation = image_rot;
                }
            }
            else
            {
                text.text = "No." + original_pin_number.ToString();
                if (!image_webcam_flag)
                {
                    //画像
                    image.enabled = true;
                    rawimage.enabled = false;

                    Debug.Log("image_name:" + image_name);
                    if (local_flag)
                        image.sprite = GSL.texture_dic[image_name];
                    else
                        image.sprite = OPPS.texture_dic[image_name];
                    image.gameObject.transform.localScale = image_size;
                    //image.gameObject.transform.localRotation = image_rot;

                }
                else
                {
                    //Webcam
                    image.enabled = false;
                    rawimage.enabled = true;

                    var tex = PVCM.LocalWebCamera(PVCM.webcamdevice_list.IndexOf(image_name), true, original_pin_number);
                    rawimage.texture = tex;
                    rawimage.gameObject.transform.localScale = image_size;
                    //rawimage.gameObject.transform.localRotation = image_rot;
                }
            }
        }
    }

}
