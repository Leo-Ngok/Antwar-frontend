using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using System;

public class GameController : MonoBehaviour
{
    ServerController serverController;
    public GameObject antfPrefab;
    Hashtable ants;
    bool proceed = true;
    Message received;
    // Start is called before the first frame update
    void Start()
    {
        serverController = this.GetComponent<ServerController>();
        ants = new Hashtable();
    }

    // Update is called once per frame
    void Update()
    {
        process_response();
    }
    void process_response()
    {
        if(!proceed)
        {
            proceed = true;
            Message response = new Message();
            switch (received.Type)
            {
                case 1:
                    GameObject new_ant = Instantiate(antfPrefab);
                    response.Type = 3;
                    response.HashCode = new_ant.GetHashCode();
                    ants.Add(response.HashCode, new_ant);
                    break;
                case 2:
                    ((GameObject)ants[received.HashCode]).transform.position = new Vector3(received.Coord[0], received.Coord[1]);
                    response.Type = 4;
                    response.HashCode = received.HashCode;
                    response.Coord.Add((int)((GameObject)ants[received.HashCode]).transform.position.x);
                    response.Coord.Add((int)((GameObject)ants[received.HashCode]).transform.position.y);
                    break;
                default:
                    break;
            }
            response.Timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();
            string res = JsonConvert.SerializeObject(response);
            Debug.Log(res);
            serverController.Broadcast(res);
        }
    }
    public void respond(string json) 
    {
        Debug.Log(json);
        try
        {

            received = JsonConvert.DeserializeObject<Message>(json);
            proceed = false;

        }
        catch (Exception e)
        {
            Debug.Log("Error json string");
            Debug.Log(json);
            Debug.Log(e.Message);
        }
    }
}
