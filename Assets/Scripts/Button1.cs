using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Button1 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }


    public void MyClick(Frontend.FrontendController controller)
    {
        string name = this.gameObject.name;
        string msg = "";
        UnityEngine.Debug.Log(name);
        switch(name)
        {
            case "init_player_player":
                msg = @"{""message"": ""init_player_player"",""token"": ""tokenB64""}";
                break;
            case "init_replay_player":
                msg = @"{""message"": ""init_player_player"",""replay_data"": ""blob""}";
                break;
            case "init_spectator_player":
                msg = @"{""message"": ""init_spectator_player"",""token"": ""tokenB64""}";
                
                break;
            case "load_next_frame":
                msg = @"{""message"": ""load_next_frame""}";
                break;
            case "load_prev_frame":
                msg = @"{""message"": ""load_prev_frame"",""index"": ""preev""}";
                break;
            default:
                break;
        }
        controller.HandleMessage(msg);

        //UnityEngine.Debug.Log("On Click 1!");
    }
}
