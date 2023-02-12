using Assets.Scripts.Helpers;
using Helper;
using Newtonsoft.Json;
using RecordIO;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace SocketConn
{
    class Info
    {
        public string request { get; set; }
        public string token { get; set; }
        public string content { get; set; }
    }

    class HistoryInfo
    {
        public string request { get; set; }
        public List<RenderDatum> content { get; set; }
    }

    class WatchInfo
    {
        public string request { get; set; }
        public RenderDatum content { get; set; }
    }
    public abstract class RemoteController : MonoBehaviour
    {

        protected RecordHandler recordHandler;
        protected GameController gameController;
        protected Frontend.FrontendController frontendController;
        protected string tokenB64;
        protected Thread thread;
        protected bool has_initialized = false;
        public Toggle debugMode;
        public Toggle guestMode;
        protected virtual void Start()
        {
            recordHandler = GetComponent<RecordHandler>();
            gameController = GetComponent<GameController>();
            frontendController = GetComponent<Frontend.FrontendController>();
            thread = new Thread(new ThreadStart(Read));
        }
        /// <summary>
        /// Attempt to connect to backend logic.
        /// </summary>
        /// <param name="uri">Location of backend service.</param>
        /// <returns></returns>
        public abstract Task<bool> Connect(string uri);
        /// <summary>
        /// Send to server that client has successfully connected to it.
        /// </summary>
        /// <param name="token"></param>
        public abstract void ReplyConnectionSucceed(string token);


        int curr_player = 0;
        /// <summary>
        /// Organize an action in JSON format invoke Write()
        /// </summary>
        /// <param name="actionRequest"></param>
        public virtual async void SendAction(ActionRequest actionRequest)
        {

            // TODO: encapsulate the payload action in a JSON object that to be sent to Judger.
#if UNITY_EDITOR
            if(!debugMode)
                curr_player = guestMode.isOn ? 1 : 0;
            /*if(actionRequest.type == ActionRequest.BuildingType.Barrack)
            {
                string ct = "{\"player\":" + curr_player + ",\"op\":[{\"type\":2,\"pos\": {\"x\":"+ actionRequest.pos.x +", \"y\":"+actionRequest.pos.y+"}}]}";
                curr_player = 1 - curr_player;
                Write(ct);
                return;
            }*/
#endif
            List<ActionRequest> requests = new List<ActionRequest>();
            requests.Add(actionRequest);
#if UNITY_EDITOR
            string content = Utilities.Serialize(requests);
#else
            string content = JsonConvert.SerializeObject(new JudgerData()
            {
                player = gameController.PlayerID,
                op = new List<ActionRequest>() { actionRequest }
            }) ;
#endif
                
#if UNITY_EDITOR
            curr_player = 1 - curr_player;
            Write(content);
#else
            Info info = new Info()
            {
                request = "action",
                content = content,
                token = tokenB64
            };
            // TODO: Serialize as JSON string.
            string jsonString = JsonConvert.SerializeObject(info);
            // TODO: Call Write
            Debug.Log("attempt to send action");
            await Write(jsonString);
#endif
        }
        /// <summary>
        /// Send JSON string to remote Logic.
        /// </summary>
        /// <param name="buffer">Json string to be sent.</param>
        /// <returns></returns>
        protected abstract Task Write(string buffer);

        /// <summary>
        /// Deserialize return data from remote Logic and semd it
        /// to other components of the app.
        /// </summary>
        /// <param name="message">JSON string to be deserialized</param>
        protected virtual void HandleMsg(string message)
        {
#if UNITY_EDITOR
            if(!has_initialized)
            {
                var props = Utilities.Deserialize<List<Models.Prop>>(message);
                /*int n = props.Count;
                for(int ii = 0; ii < n; ii++)
                {
                    Debug.Log(string.Format("prop[{0}] = {1}, {2}, ({3},{4})",ii, props[ii].type, props[ii].time, props[ii].pos.x, props[ii].pos.y));
                }*/
                has_initialized = true;
                recordHandler.LoadProps(props);
            } else
            {
                RenderDatum rd = Utilities.Deserialize<RenderDatum>(message);
                recordHandler.Load(rd);
            }
#else
            if (message.Contains("history"))
            {
                HistoryInfo info = Utilities.Deserialize<HistoryInfo>(message);
                recordHandler.LoadArray(info.content);
            }
            else if (message.Contains("watch") || message.Contains("action"))
            {
                WatchInfo info = Utilities.Deserialize<WatchInfo>(message);
                recordHandler.Load(info.content);
            }
#endif
        }

        /// <summary>
        /// Read JSON string from remote Logic (and pass it 
        /// to Record handler).
        /// </summary>
        protected abstract void Read();

    }
}

