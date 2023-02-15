using Helper;
using Newtonsoft.Json;
using RecordIO;
using SocketConn;
using System;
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

    
    public class FrontendController : MonoBehaviour
    {
        RemoteController remoteController;
        RecordHandler recordHandler;
        GameController gameController;
        public Text frameHint;
        // public int currFrame { get; set; }
        //public InputField pathHint;
        public int FrameCount { get; set; }
        public Toggle debugMode;
        // TODO: Remove Button1 after actual remote control implemented
        Button1 remote_control;

        private void setBackend()
        {
#if UNITY_EDITOR
            if (debugMode.isOn)
            {
                remoteController = GetComponent<BackendHandler>();
            }
            else
            {
                remoteController = GetComponent<ClientController>();
            }
#else
            remoteController = GetComponent<ClientController>();
#endif
        }

        // Start is called before the first frame update
        void Start()
        {

            recordHandler = GetComponent<RecordHandler>();
            remote_control = GetComponent<Button1>();
            gameController = GetComponent<GameController>();
        }

        /// <summary>
        /// Handle gameplay messages sent from frontend.
        /// Check for FrontendData::MsgType for more details.
        /// </summary>
        /// <param name="buffer"> JSON string sent by frontend</param>
        public void HandleMessage(string buffer)
        {
            setBackend();
            // TODO: Deserialize buffer as FrontendData
            FrontendData msg;
            try
            {
                msg = Helper.Utilities.Deserialize<FrontendData>(buffer);
            } catch(Exception ex)
            {
                DumpGameStatus(GameStatus.Nil, false);
                DumpErrorMessage(ex.Message);
                return;
            }

            // TODO: implement a switch case statement for msgtype
            // But DO NOT implement the actual procedures, but instead:
            // TODO: Call the functions defined below.
            switch (msg.message)
            {
                case MsgType.init_player_player:
                    EstablishConnection(msg.token, msg.message);
                    break;
                case MsgType.init_replay_player:
                    //LoadFrames(msg.replay_data);
                    LoadFrames(msg.payload);
                    break;
                case MsgType.init_spectator_player:
                    EstablishConnection(msg.token, msg.message);
                    break;
                case MsgType.load_frame:
                    recordHandler.RenderFrameAt(msg.index - 1);
                    break;
                case MsgType.load_next_frame:
                    PlayNext();
                    break;
                case MsgType.load_prev_frame:
                    PlayPrev();
                    break;
                case MsgType.save_result:
                    SaveRecord();
                    break;
                default:
                    break;
            }

        }

        /// <summary>
        /// Handle connection request from frontend and forward to the socket client.
        /// </summary>
        /// <param name="token">B64 string that refers to the URI of the game room.</param>
        private async void EstablishConnection(string token, MsgType msgType)
        {
            string uri = Utilities.Decode(token);
            bool res = await remoteController.Connect(uri);
            if (res)
            {
                remoteController.ReplyConnectionSucceed(token);
            }
            switch (msgType)
            {
                case MsgType.init_player_player:
                    DumpGameStatus(GameStatus.Play, res);
                    break;
                case MsgType.init_spectator_player:
                    DumpGameStatus(GameStatus.Spectate, res);
                    break;
                default:
                    break;
            }
        }
        private void LoadFrames(string gameData)
        {
            List<ReplayEntry> replayEntries = Utilities.Deserialize<List<ReplayEntry>>(gameData);
            LoadFrames(replayEntries);
        }
        /// <summary>
        /// Handle game record in the form of an array of json string that
        /// imported from javascript `FileReader' function. 
        /// </summary>
        /// <param name="json">The JSON string (in the form of an array)</param>
        private void LoadFrames(List<ReplayEntry> gameData)
        {
            // TODO: convert json to suitable format and call RecordHandler::LoadArray
            recordHandler.LoadArray(gameData);
            frameHint.gameObject.SetActive(true);
            DumpGameStatus(GameStatus.Replay, true);
            DumpFrameCount(gameData.Count);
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
            // TODO: serialize record into JSON format and send it back to frontend
            string record = recordHandler.DumpRecord();
            var replyData = new FrontendReplyData()
            {
                message = FrontendReplyData.MsgType.game_record,
                game_record = record
            };
            Send(replyData);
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
            // return;
            var replyData = new FrontendReplyData()
            {
                message = FrontendReplyData.MsgType.init_successfully,
                number_of_frames = count
            };
            Send(replyData);
            DumpCurrFrame(recordHandler.CurrFrame);
        }

        public void DumpCurrFrame(int rank)
        {
            frameHint.text = (rank + 1).ToString() + " / " + FrameCount.ToString();
            remote_control.CurrFrame = rank;
        }

        /// <summary>
        /// Send connection result of user's attempt to connect to judger.
        /// </summary>
        /// <param name="status">play, replay or spectate</param>
        /// <param name="res">result of attempt</param>
        public void DumpGameStatus(GameStatus status, bool res)
        {
            var replyData = new FrontendReplyData()
            {
                message = FrontendReplyData.MsgType.initialize_result,
                game_status = status,
                init_result = res
            };
            if(res)
            {
                remote_control.DisableButtonGroup();
            }
            Send(replyData);
        }

        public void DumpErrorMessage(string message)
        {
            Send(new FrontendReplyData() { 
                message = FrontendReplyData.MsgType.error_marker,
                err_msg = message
            });
        }
        public void DumpInitComplete()
        {
            Send(new FrontendReplyData()
            {
                message = FrontendReplyData.MsgType.loaded,
            });
        }
        /// <summary>
        /// Send data to frontend
        /// </summary>
        /// <param name="jsonObject">Data packet object to be sent.</param>
        private void Send(FrontendReplyData jsonObject)
        {
            string json = JsonConvert.SerializeObject(jsonObject);
            Debug.Log(json);
#if !UNITY_EDITOR
            Receive(json);
#endif
        }

        /// <summary>
        /// Interface for JavaScript to receive what we write to it.
        /// </summary>
        /// <param name="json">the JSON string</param>
        [DllImport("__Internal")]
        private static extern void Receive(string json);
    }

}
