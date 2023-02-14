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

    class JudgerData
    {
        public string request { get; set; }
        public dynamic content { get; set; }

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
        public virtual async void SendAction(List<ActionRequest> actionRequests)
        {

            // TODO: encapsulate the payload action in a JSON object that to be sent to Judger.
#if UNITY_EDITOR
            if (!debugMode)
#endif
                curr_player = gameController.IsGuest ? 1 : 0; 
            InvertOpCoord(actionRequests);
            string content = Utilities.Serialize(actionRequests);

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
        /// Deserialize return data from remote Logic and send it
        /// to other components of the app.
        /// </summary>
        /// <param name="message">JSON string to be deserialized</param>
        protected virtual void HandleMsg(string message)
        {
            // Warning: the way that backend sends props in replay is yet to be justified. The implementation 
            // will just throw an exception when "history" is encountered.
#if !UNITY_EDITOR
            JudgerData info = Utilities.Deserialize<JudgerData>(message);
            switch (info.request)
            {
                case "history":
                    throw new System.NotImplementedException("Discuss with backend and judger and ask them how props are sent.");
                    //recordHandler.LoadArray(info.content, true);
                case "action":
                    if(!has_initialized)
                    {
                        has_initialized = true;
                        recordHandler.LoadProps(Utilities.Deserialize<List<Models.Prop>>(info.content));
                    } else
                    {
                        RenderDatum renderDatum = Utilities.Deserialize<RenderDatum>(info.content);
                        InvertRenderCoord(renderDatum);
                        recordHandler.Load(renderDatum);
                    }
                    break;
                case "watch":
                    {
                        RenderDatum renderDatum = Utilities.Deserialize<RenderDatum>(info.content);
                        InvertRenderCoord(renderDatum);
                        recordHandler.Load(renderDatum);
                    }
                    break;
                default:
                    throw new System.NotImplementedException(); // not possible
            }
#else
            if (!has_initialized)
            {
                var props = Utilities.Deserialize<List<Models.Prop>>(message);
                has_initialized = true;
                recordHandler.LoadProps(props);
            } else
            {
                RenderDatum rd = Utilities.Deserialize<RenderDatum>(message);
                InvertRenderCoord(rd);
                recordHandler.Load(rd);
            }
            
#endif
        }

        /// <summary>
        /// Read JSON string from remote Logic (and pass it 
        /// to Record handler).
        /// </summary>
        protected abstract void Read();

        private void InvertOpCoord(List<ActionRequest> actionRequests)
        {
            if (debugMode || gameController.IsGuest)
                return;
            foreach (ActionRequest request in actionRequests)
            {
                if(request.pos.x > 0 || request.pos.y > 0)
                    request.pos.Invert();
            }
        }
        private void InvertRenderCoord(RenderDatum entry)
        {
            if (debugMode || gameController.IsGuest)
                return;
            foreach (var ant in entry.ants)
            {
                ant.pos.Invert();
            }
            foreach (var barrack in entry.barracks)
            {
                barrack.pos.Invert();
            }
            foreach (var tower in entry.towers)
            {
                tower.pos.Invert();
            }
        }
    }
}

