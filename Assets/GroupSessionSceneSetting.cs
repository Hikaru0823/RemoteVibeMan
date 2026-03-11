using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroupSessionSceneSetting : MonoBehaviour
{
    [SerializeField]
    private AudioSource option_se;

    [SerializeField]
    private GameObject[] sceneobject;

    [SerializeField]
    private UnityEngine.UI.Image image;

    private Color oncolor = new Color(210f/255f, 255f/255f, 230f/255f);
    private Color offcolor = new Color(0.3f, 0.3f, 0.3f);

    private void Start()
    {
        SerialStateManager.Instance.SetPosition(new Vector2(88, -150), new Vector2(0, 1), new Vector2(0, 1));
        ObjectSetActive();
    }

    public void ObjectSetActive()
    {
        bool flag = true;
        foreach (var obj in sceneobject)
        {
            option_se.PlayOneShot(option_se.clip);
            obj.SetActive(!obj.activeSelf);
            flag = obj.activeSelf;
        }

        if (flag)
        {
            image.color = oncolor;
        }
        else
        {
            image.color = offcolor;
        }
    } 

}
