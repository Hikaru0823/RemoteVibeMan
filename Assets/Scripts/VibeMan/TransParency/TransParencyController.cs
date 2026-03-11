using Kirurobo;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransParencyController : MonoBehaviour
{
    #if !UNITY_WEBGL
    private UniWindowController uniWindowController;
    private TransParencyViewer transparencyViewer;
    #endif
    [SerializeField] private Canvas backgroudCanvas;

    // Start is called before the first frame update
    void Start()
    {
        #if !UNITY_WEBGL
        SceneManager.activeSceneChanged += OnSceneLoaded;
        uniWindowController = FindObjectOfType<UniWindowController>();
        transparencyViewer = FindObjectOfType<TransParencyViewer>();
        #endif
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.O))
            ChengeTransparencyState();
    }
    
    public void ChengeTransparencyState()
    {
        #if !UNITY_WEBGL
        SetTransparency(!uniWindowController.isTransparent);
        #endif
    }

    private void SetTransparency(bool isTransparency)
    {
        #if !UNITY_WEBGL
        uniWindowController.isTransparent = isTransparency;
        transparencyViewer.setCheck(isTransparency);
        backgroudCanvas.enabled = !isTransparency;
        #endif
    }

    void OnSceneLoaded(Scene current, Scene next)
    {
        #if !UNITY_WEBGL
        uniWindowController.isTransparent = false;
        #endif
    }
}
