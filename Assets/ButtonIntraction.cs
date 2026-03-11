using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonIntraction : MonoBehaviour
{
    /// <summary>
    /// 回転の対象となるゲームオブジェクト
    /// </summary>
    [SerializeField]
    GameObject _gameObject;

    public IEnumerator RotateIntraction()
    {
        float max_time = 1.5f;
        float timer = 0f;
        AnimationCurve anim = new AnimationCurve(new Keyframe(0f, 0), new Keyframe(max_time, -360f));
        var rot = _gameObject.transform.localRotation;
        while (true)
        {
            timer += Time.deltaTime;
            _gameObject.transform.localRotation = Quaternion.Euler(_gameObject.transform.localRotation.x
                                                                , _gameObject.transform.localRotation.y
                                                                , anim.Evaluate(timer));
            if(timer >= max_time)
            {
                _gameObject.transform.localRotation = rot;
                timer = 0f;
                break;
            }
            yield return null;
        }
    }
}
