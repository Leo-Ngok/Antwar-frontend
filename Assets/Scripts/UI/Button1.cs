using SocketConn;
using System.Collections;
using System.Collections.Generic;
using System.IO;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.UI;

public class Button1 : MonoBehaviour
{
    public Frontend.FrontendController frontendController;
    public InputField pathHint;
    public GameObject openFileButton;
    public GameObject nextFrameButton;
    public GameObject playButton;
    public GameObject spectateButton;
    public GameObject saveRecordBtn;
    public Toggle debugToggle;
    public Toggle guestMode;
    private int currFrame;
    public int totalFrames;
    public int CurrFrame { 
        get => currFrame; 
        set { 
            currFrame = value;
            if (currFrame >= totalFrames - 1)
                nextFrameButton.SetActive(false);
        } }
    public void Play()
    {
        //   frontendController.HandleMessage("{\"message\": \"init_player_player\",\"token\": \"MTI3LjAuMC4xOjg3NjU=\"}");
#if UNITY_EDITOR
        if (debugToggle.isOn)
        {
            BackendHandler backendHandler = GetComponent<BackendHandler>();
            string path = EditorUtility.OpenFilePanel("Open file...", "", "exe");
            if (path == string.Empty) return;
            backendHandler.Connect(path);
        }
        else
        {
            
            frontendController.HandleMessage("{\"message\": \"init_player_player\",\"token\": \"" + Helper.Utilities.Encode(guestMode.isOn ? "127.0.0.1:23001" : "127.0.0.1:23000") + "\"}");
        }
#endif
    }
    public void Spectate()
    {
        frontendController.HandleMessage("{\"message\": \"init_player_player\",\"token\": \"MTI3LjAuMC4xOjg3NjU=\"}");
    }
    public void Next()
    {
        frontendController.HandleMessage("{\"message\": \"load_next_frame\"}");
    }
    public void Prev()
    {
        frontendController.HandleMessage("{\"message\": \"load_prev_frame\",\"index\": \"0\"}");
    }
    public void Open_file()
    {
        
#if UNITY_EDITOR
            BackendHandler backendHandler = GetComponent<BackendHandler>();
            string dir = EditorUtility.OpenFilePanel("Open record...", "", "json");
#else
        string dir = pathHint.text;
#endif
            if (dir.Length > 0)
            {
                var json = File.ReadAllText(dir);
                frontendController.HandleMessage(json);
                nextFrameButton.SetActive(true);
            }
    }
    public void SaveGameRecord()
    {
        frontendController.HandleMessage("{\"message\": \"save_result\"}");
    }

    public void DisableButtonGroup()
    {
        openFileButton.SetActive(false);
        playButton.SetActive(false);
        spectateButton.SetActive(false);
    }
    private void Start()
    {
#if UNITY_EDITOR
        openFileButton.SetActive(true);
        nextFrameButton.SetActive(true);
        playButton.SetActive(true);
        spectateButton.SetActive(true);
        saveRecordBtn.SetActive(true);
#endif
    }
}
