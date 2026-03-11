using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    [SerializeField]
    private GameObject[] particle_obj;
    [SerializeField]
    private GameObject parent_obj;

    [SerializeField]
    private TMPro.TMP_Dropdown particle_dropdown;
    public List<string> dropdown_list { get; private set; } = new List<string>() { "なし", "波紋" , "波紋+音", "星","星+音", "花火" ,"花火+音" , "炎", "炎+音", /*"回転", "回転+音" */};
    private List<string> name_list = new List<string>() { "なし", "波紋", "星", "花火", "炎"/*, "回転"*/};


    private void Start()
    {
        //ParticleNameDropDownFirst();
    }

    public void ParticleNameDropDownFirst()
    {
        particle_dropdown.ClearOptions();
        particle_dropdown.AddOptions(dropdown_list);

        sound_toggle.isOn = XMLManager._fildsetting.Interaction_flag;
        toggle_bool = XMLManager._fildsetting.Interaction_flag;
        particle_dropdown.value = XMLManager._fildsetting.Interaction_num;

        particle_dropdown.onValueChanged.AddListener(delegate 
        {
            XMLManager._fildsetting.Interaction_num = particle_dropdown.value;
            XMLManager.XML_FieldSetting_Write();
        });
    }

    public IEnumerator InstanceParticleObjectAndPlay(Vector3 instance_position, float scale, GameObject game_obj)
    {
        int num = particle_dropdown.value - 1;
        if(num >= 0)
        {
            if(particle_dropdown.captionText.text == "回転")
            {
                StartCoroutine(game_obj.GetComponent<ButtonIntraction>().RotateIntraction());
                audiosource.PlayOneShot(particle_ac[num]);
            }
            else
            {
                var obj = Instantiate(particle_obj[num]);
                obj.transform.SetParent(parent_obj.transform, false);
                obj.transform.SetAsFirstSibling();
                var rt = obj.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                yield return obj.transform.localPosition = new Vector3(instance_position.x, instance_position.y, 0.01f);
                yield return obj.GetComponent<Coffee.UIExtensions.UIParticle>().scale = 4.0f - (0.5f * TitleManager.createnumber) + (0.5f * scale);

                obj.GetComponent<ParticleSystem>().Play();
                audiosource.PlayOneShot(particle_ac[num]);
            }
        }
    }

    public IEnumerator InstanceParticleObjectAndPlay(Vector3 instance_position, float scale, GameObject game_obj, int dropdown_value, bool reject_flag)
    {
        string caption_tex = dropdown_list[dropdown_value];
        string caption_tex_0 = caption_tex.Split('+')[0];
        int num = name_list.IndexOf(caption_tex_0)-1;//dropdown_value - 1;

        if (num >= 0)
        {
            if (caption_tex.Contains("回転"))
            {
                StartCoroutine(game_obj.GetComponent<ButtonIntraction>().RotateIntraction());
                if(caption_tex.Contains("音"))
                    audiosource.PlayOneShot(particle_ac[num]);
            }
            else
            {
                var obj = Instantiate(particle_obj[num]);
                obj.transform.SetParent(parent_obj.transform, false);
                obj.transform.SetAsFirstSibling();
                var rt = obj.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                yield return obj.transform.localPosition = new Vector3(instance_position.x, instance_position.y, 0.01f);
                yield return obj.GetComponent<Coffee.UIExtensions.UIParticle>().scale = 4.0f - (0.5f * TitleManager.createnumber) + (0.5f * scale);

                var particle = obj.GetComponent<ParticleSystem>();
                particle.Play();
                if (caption_tex.Contains("音"))
                    audiosource.PlayOneShot(particle_ac[num]);
                /*
                if (reject_flag)
                {
                    float duarationtime = particle.duration;
                    yield return new WaitForSeconds(duarationtime);
                    
                    yield return null;
                    game_obj.SetActive(false);
                }
                */
            }
        }
    }


    [SerializeField]
    private UnityEngine.UI.Toggle sound_toggle;
    [SerializeField]
    private AudioSource audiosource;
    [SerializeField]
    private AudioClip[] particle_ac;
    private bool toggle_bool = false;
    public void ParticleSoundEffect_Toggle()
    {
        toggle_bool = !toggle_bool;
        if (toggle_bool)
        {
            audiosource.volume = 0.8f;
        }
        else
        {
            audiosource.volume = 0f;
        }
        XMLManager._fildsetting.Interaction_flag = toggle_bool;
        XMLManager.XML_FieldSetting_Write();
    }


}
