using Helper;
using RecordIO;
using SocketConn;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using static Helper.FrontendData;



namespace Frontend
{
    // https://www.patrykgalach.com/2020/05/04/communication-between-unity-webgl-and-page/
    // https://docs.unity3d.com/Manual/webgl-interactingwithbrowserscripting.html

    public class BottonController : MonoBehaviour
    {

    }

    public class FrontendController : MonoBehaviour
    {
        ClientController clientController;
        RecordHandler recordHandler;
        public Text frameHint;
        public int currFrame { get; set; }

        public int FrameCount { get; set; }
        // TODO: Remove Button1 after actual remote control implemented
        Button1 remote_control;
        // Start is called before the first frame update
        void Start()
        {
            clientController = GetComponent<ClientController>();
            recordHandler = GetComponent<RecordHandler>();
            remote_control = GetComponent<Button1>();
        }

        /// <summary>
        /// Handle gameplay messages sent from frontend.
        /// Check for FrontendData::MsgType for more details.
        /// </summary>
        /// <param name="buffer"> JSON string sent by frontend</param>
        public void HandleMessage(string buffer)
        {
            // TODO: Deserialize buffer as FrontendData
            var msg = Helper.Utilities.Deserialize<FrontendData>(buffer);
            var _message = msg.message;
            //var _payload = msg.payload;
            //var _message = int.Parse(buffer);
            //var _payload = "test";

            // TODO: implement a switch case statement for msgtype
            // But DO NOT implement the actual procedures, but instead:
            // TODO: Call the functions defined below.
            switch (_message)
            {
                case MsgType.init_player_player:
                    EstablishConnection(msg.token);
                    break;
                case MsgType.init_replay_player:
                    LoadFrames(msg.replay_data);
                    UnityEngine.Debug.Log("init_replay_player!");
                    break;
                case MsgType.init_spectator_player:
                    EstablishConnection(msg.token);
                    break;
                case MsgType.load_frame:
                    //recordHandler.RenderFrameAt(int.Parse(_payload));
                    break;
                case MsgType.load_next_frame:
                    PlayNext();
                    break;
                case MsgType.load_prev_frame:
                    PlayPrev();
                    break;
                default:
                    break;
            }

        }

        /// <summary>
        /// Handle connection request from frontend and forward to the socket client.
        /// </summary>
        /// <param name="token">B64 string that refers to the URI of the game room.</param>
        private async void EstablishConnection(string token)
        {
            string uri = Utilities.Decode(token);
            Debug.Log(uri);
            bool res = await clientController.Connect(uri);
            if (res)
            {
                clientController.ReplyConnectionSuceed(token);
            }
            else
            {
                // TODO: notify the user that a connection to server has failed.
                Debug.Log("Connection failed!");
            }
        }
        /// <summary>
        /// Handle game record in the form of an array of json string that
        /// imported from javascript `FileReader' function. 
        /// </summary>
        /// <param name="json">The JSON string (in the form of an array)</param>
        private void LoadFrames(List<RenderDatum> gameData)
        {
            // TODO: convert json to suitable format and call RecordHandler::LoadArray
            recordHandler.LoadArray(gameData);
            frameHint.gameObject.SetActive(true);
            //Resume();
        }

        /// <summary>
        /// Play the frames "| |> |"
        /// </summary>
        private void Resume()
        {
            recordHandler.Resume();
        }

        /// <summary>
        /// Pause the frames "| || |"
        /// </summary>
        private void Pause()
        {
            recordHandler.Pause();
        }

        /// <summary>
        /// Play the prev frame "<<"
        /// </summary>
        private void PlayPrev()
        {
            recordHandler.RenderPrevFrame();
        }

        /// <summary>
        /// Play the next frame ">>"
        /// </summary>
        private void PlayNext()
        {
            recordHandler.RenderNextFrame();
        }

        /// <summary>
        /// Stop playing frames and reset.
        /// </summary>
        private void Stop()
        {
            recordHandler.Stop();
        }
        /// <summary>
        /// Output game record, usually invoked in spectular mode or play mode.
        /// </summary>
        private void SaveRecord()
        {
            string record = recordHandler.DumpRecord();
            return;
            // TODO: serialize record into JSON format and send it back to frontend
        }

        /// <summary>
        /// Send user names of both the user and the user's opponent to the frontend.
        /// </summary>
        /// <param name="self">User's name</param>
        /// <param name="opponent">Opponent's name</param>
        public void DumpUserName(string self, string opponent)
        {
            // TODO: serialize the fields into JSON format and send it back to frontend
            return;
        }

        /// <summary>
        /// Send number of frames to the frontend.
        /// </summary>
        /// <param name="count">Number of frames</param>
        public void DumpFrameCount(int count)
        {
            // TODO: serialize the fields into JSON format and send it back to frontend
            FrameCount = count;
            remote_control.totalFrames = count;
            return;
        }

        public void DumpCurrFrame(int rank)
        {
            frameHint.text = (rank + 1).ToString() + " / " + FrameCount.ToString();
            remote_control.CurrFrame = rank;
        }
        /// <summary>
        /// Interface for JavaScript to receive what we write to it.
        /// </summary>
        /// <param name="json">the JSON string</param>
        [DllImport("__Internal")]
        private static extern void Receive(string json);
    }

}
