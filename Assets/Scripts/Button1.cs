using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class Button1 : MonoBehaviour
{
    public Frontend.FrontendController frontendController;
    public Text pathHint;
    public GameObject openFileButton;
    public GameObject nextFrameButton;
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
        frontendController.HandleMessage("{\"message\": \"init_player_player\",\"token\": \"d3NzOi8vYXJlcy5qdWRnZS5zYWlibG8ubmV0L2h1bWFuLzgvQWdsb3ZlLzE=\"}");
    }
    public void Spectate()
    {
        frontendController.HandleMessage("{\"message\": \"init_player_player\",\"token\": \"d3NzOi8vYXJlcy5qdWRnZS5zYWlibG8ubmV0L2h1bWFuLzgvQWdsb3ZlLzE=\"}");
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
        string dir = EditorUtility.OpenFilePanel("Choose game log", "", "json");
        if (dir.Length > 0)
        {
            var json = File.ReadAllText(dir);
            pathHint.text = "File path:\n" + dir;
            frontendController.HandleMessage(json);
            openFileButton.SetActive(false);
            nextFrameButton.SetActive(true);
        }
    }
}
