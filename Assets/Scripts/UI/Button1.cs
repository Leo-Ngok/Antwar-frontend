using System.Collections;
using System.Collections.Generic;
using System.IO;
//using UnityEditor;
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
        frontendController.HandleMessage("{\"message\": \"init_player_player\",\"token\": \"MTI3LjAuMC4xOjg3NjU=\"}");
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
        string dir = pathHint.text;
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
}
