using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragMoveButton : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler, IDropHandler, IPointerUpHandler, IPointerDownHandler
{
    [SerializeField]
    private Transform target_tf;
    [SerializeField]
    private Transform action_tf;

    private Vector2 space_vec;
    // ドラッグ前の位置
    private Vector3 prev_pos;

    public bool ondrag_flag { get; private set; }

    private void Start()
    {
        space_vec = new Vector2(action_tf.position.x - target_tf.position.x, action_tf.position.y - target_tf.position.y);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        ondrag_flag = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // ドラッグ中は位置を更新する
        target_tf.position = eventData.position - space_vec;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // ドラッグ前の位置に戻す
        //target_tf.position = prevPos;
        /*
        if (PhotonNetwork.connected)
            target_tf.GetComponent<OnlinePortPanel_Manager>().MovePanel(4);
        else
            target_tf.GetComponent<LocalPortPanel_Manager>().MovePanel(4);
        */

    }

    public void OnDrop(PointerEventData eventData)
    {
        // 確定
        //target_tf.position = eventData.position - space_vec;

    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("Up");
        ondrag_flag = false;

        if (PhotonNetwork.connected)
        {
            //target_tf.GetComponent<OnlinePortPanel_Manager>().MovePanel(4);
            if (target_tf.GetComponent<OnlinePortPanel_Manager>() != null)
            {
                Debug.Log("Nomal");
                StartCoroutine(target_tf.gameObject.GetComponent<ButtonConbine>().OnPointerUp());
                try
                {
                    target_tf.GetComponent<OnlinePortPanel_Manager>().MovePanel(4);
                    //余計な項目を表示にする
                    target_tf.GetComponent<OnlinePortPanel_Manager>().UnExtend(true);
                }
                catch (System.NullReferenceException e)
                {
                    Debug.Log(e);
                }
                finally
                {
                    var objs = FindObjectOfType<OnlinePortPanelStates>().mixing_obj_list;
                    foreach (var obj in objs)
                    {
                        obj.GetComponent<Mix_LocalPortPanel_Manager>().ExtendCoverObject(true);
                    }
                }
            }
            else
            {
                Debug.Log("Mix");
                target_tf.GetComponent<Mix_LocalPortPanel_Manager>().MovePanel(4);
            }

        }
        else
        {
            if(target_tf.GetComponent<LocalPortPanel_Manager>() != null)
            {
                Debug.Log("Nomal");
                StartCoroutine(target_tf.gameObject.GetComponent<ButtonConbine>().OnPointerUp());
                try
                {
                    target_tf.GetComponent<LocalPortPanel_Manager>().MovePanel(4);
                    //余計な項目を表示にする
                    target_tf.GetComponent<LocalPortPanel_Manager>().UnExtend(true);
                }
                catch (System.NullReferenceException e)
                {
                    Debug.Log(e);
                }
                finally
                {
                    var objs = FindObjectOfType<GroupSessionLocal>().mixing_obj_list;
                    foreach (var obj in objs)
                    {
                        obj.GetComponent<Mix_LocalPortPanel_Manager>().ExtendCoverObject(true);
                    }
                }
            }
            else
            {
                Debug.Log("Mix");
                target_tf.GetComponent<Mix_LocalPortPanel_Manager>().MovePanel(4);
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        space_vec = new Vector2(action_tf.position.x - target_tf.position.x, action_tf.position.y - target_tf.position.y);

        // ドラッグ前の位置を記憶しておく
        prev_pos = eventData.position - space_vec;

        if (PhotonNetwork.connected)
        {
            //余計な項目を非表示にする
            try
            {
                target_tf.GetComponent<OnlinePortPanel_Manager>().UnExtend(false);
            }
            catch (System.NullReferenceException e)
            {
                Debug.Log(e);
            }

            var objs = FindObjectOfType<OnlinePortPanelStates>().mixing_obj_list;
            foreach (var obj in objs)
            {
                obj.GetComponent<Mix_LocalPortPanel_Manager>().ExtendCoverObject(false);
            }
        }
        else
        {
            //余計な項目を非表示にする
            try
            {
                target_tf.GetComponent<LocalPortPanel_Manager>().UnExtend(false);
            }
            catch (System.NullReferenceException e)
            {
                Debug.Log(e);
            }

            var objs = FindObjectOfType<GroupSessionLocal>().mixing_obj_list;
            foreach (var obj in objs)
            {
                obj.GetComponent<Mix_LocalPortPanel_Manager>().ExtendCoverObject(false);
            }
        }

    }

    /// <summary>
    /// 変更前の座標に戻す
    /// </summary>
    public void PrevPos()
    {
        target_tf.position = prev_pos;

        if (PhotonNetwork.connected)
        {
            target_tf.GetComponent<OnlinePortPanel_Manager>().MovePanel(4);
        }
        else
        {
            target_tf.GetComponent<LocalPortPanel_Manager>().MovePanel(4);
        }
    }

}
