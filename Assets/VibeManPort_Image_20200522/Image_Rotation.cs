using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Image_Rotation : MonoBehaviour
{
    private static RectTransform image_rt;
    private static float rotate;
    public static bool START_ROTATION_FLAG;

    private void Start()
    {
        START_ROTATION_FLAG = false;
        image_rt = GetComponent<RectTransform>();
        rotate = image_rt.localRotation.z; 
    }
    
    private static void Rotation_image(float rad)
    {
        rotate -= rad;
        image_rt.localRotation = Quaternion.EulerAngles(image_rt.localRotation.x, image_rt.localRotation.y, rotate);
    }

    private void FixedUpdate()
    {
        if(START_ROTATION_FLAG)
            Rotation_image(0.05f);
    }
}
