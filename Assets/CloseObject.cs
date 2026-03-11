using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseObject : MonoBehaviour
{
    //ボタンを移動させるやつ

    [SerializeField]
    private RectTransform rt;
    //private Vector2 vec;
    private float movetime = 0.5f;
    [SerializeField]
    private UnityEngine.UI.Image image;

    [SerializeField]
    private bool start_bool;

    [SerializeField]
    private Sprite[] sprite;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void ObjectMove(string direct)
    {
        string[] data = direct.Split(':');

        switch (data[0])
        {
            case "y":
                StartCoroutine(Case_Y(float.Parse(data[1])));
                break;
            case "x":
                StartCoroutine(Case_X(float.Parse(data[1])));
                break;
        }
    }

    private IEnumerator Case_Y(float vec_y)
    {
        //vec.y = gameObject.transform.localPosition.y + (gameObject.transform.localScale.y);
        float move_dis;
        if(start_bool)
            move_dis = vec_y;
        else
            move_dis = -vec_y;

        start_bool = !start_bool;

        AnimationCurve anm = new AnimationCurve(new Keyframe(0f, rt.transform.localPosition.y), new Keyframe(1f, (rt.transform.localPosition.y + move_dis)));
        float time = 0;
        while (true)
        {
            time += Time.deltaTime;
            rt.transform.localPosition = new Vector3(rt.transform.localPosition.x,anm.Evaluate(time), rt.transform.localPosition.z);

            if(time >= movetime)
            {
                time = 0f;
                rt.transform.localPosition = new Vector3(rt.transform.localPosition.x, anm.Evaluate(movetime), rt.transform.localPosition.z);
                if (start_bool)
                    image.sprite = sprite[0];
                else
                    image.sprite = sprite[1];

                break;
            }

            yield return null;
        }


    }

    private IEnumerator Case_X(float vec_x)
    {
        float move_dis;
        if (start_bool)
            move_dis = vec_x;
        else
            move_dis = -vec_x;

        start_bool = !start_bool;

        AnimationCurve anm = new AnimationCurve(new Keyframe(0f, rt.transform.localPosition.x), new Keyframe(movetime, (rt.transform.localPosition.x + move_dis)));
        float time = 0;
        while (true)
        {
            time += Time.deltaTime;
            rt.transform.localPosition = new Vector3(anm.Evaluate(time), rt.transform.localPosition.y, rt.transform.localPosition.z);

            if (time >= movetime)
            {
                
                time = 0f;
                rt.transform.localPosition = new Vector3(anm.Evaluate(movetime), rt.transform.localPosition.y, rt.transform.localPosition.z);
                if (start_bool)
                    image.sprite = sprite[2];
                else
                    image.sprite = sprite[3];

                break;
            }

            yield return null;
        }


    }
}
