using System;
using System.IO;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Helper;
using RecordIO;
using Newtonsoft.Json;
using Assets.Scripts.Helpers;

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
    
    // TODO: check for ws implementation in 
    // https://stackoverflow.com/questions/30523478/connecting-to-websocket-using-c-sharp-i-can-connect-using-javascript-but-c-sha
    /// <summary>
    /// Handle Network IO between the player and the Judger
    /// </summary>
    public class ClientController : MonoBehaviour
    {
        ClientWebSocket ws;
        RecordHandler recordHandler;
        GameController gameController;
        Frontend.FrontendController frontendController;
        string tokenB64;
        Thread thread;
        // Start is called before the first frame update
        void Start()
        {
            recordHandler = GetComponent<RecordHandler>();
            gameController = GetComponent<GameController>();
            frontendController = GetComponent<Frontend.FrontendController>();
            ws = new ClientWebSocket();
            thread = new Thread(new ThreadStart(Read));
        }


        /// <summary>
        /// Connect to the Judger by token message sent from HTML Frontend in a non-blocking manner.
        /// </summary>
        /// <param name="uri"></param>
        /// <returns>
        /// true, if succeed, otherwise return false.
        /// </returns>
        public async Task<bool> Connect(string uri)
        {
            // TODO: Connect the player to the room 
            try
            {
                byte[] token = Encoding.Default.GetBytes(uri);
                tokenB64 = Encoding.Default.GetString(token);
                await ws.ConnectAsync(new Uri("ws://" + uri), CancellationToken.None);
            }
            catch(Exception ex)
            {
                frontendController.DumpErrorMessage(ex.Message);
                return false;
            }

            thread.Start();
            return true;
        }

        /// <summary>
        /// Confirm that a connection to server is established.
        /// </summary>
        /// <param name="token">B64 token of the URI</param>
        public async void ReplyConnectionSuceed(string token)
        {
            // TODO: encapsulate the payload token in a JSON object that to be sent to Judger.
            Info info = new Info()
            {
                request = "connect", 
                token = token, 
                content = null
            };
            // TODO: Serialize as JSON string.
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.NullValueHandling = NullValueHandling.Ignore;
            string jsonString = JsonConvert.SerializeObject(info, settings);
            // TODO: Call Write
            await Write(jsonString);
        }

        /// <summary>
        /// Organize an action in 
        /// </summary>
        /// <param name="actionRequest"></param>
        public async void SendAction (ActionRequest actionRequest)
        {
            // TODO: encapsulate the payload action in a JSON object that to be sent to Judger.

            string content = JsonConvert.SerializeObject(new JudgerData()
            {
                player = gameController.PlayerID,
                op = new List<ActionRequest>() { actionRequest }
            }) ;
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
        }

        /// <summary>
        /// Send the JSON string to the remote Judger.
        /// </summary>
        /// <param name="buffer">Serialzied JSON string.</param>
        private async Task Write(string buffer)
        {
            // TODO: Encode the JSON string in UTF-8 byte array and send it to remote Judger (implement yourself)
            var bytes = Encoding.UTF8.GetBytes(buffer);
            var buf = new ArraySegment<Byte>(bytes, 0, bytes.Length);
            await ws.SendAsync(buf, WebSocketMessageType.Text, true, CancellationToken.None);
        }

        /// <summary>
        /// Read JSON string from the remote Judger (and pass it to Record handler).
        /// </summary>
        /// <returns></returns>
        private async void Read()
        {
            // TODO: Implement decoder (in UTF-8) for received byte stream
            // TODO: receive messages from Judger and Deserialize: use functions in Utilities where necessary
            ArraySegment<Byte> buffer = new ArraySegment<Byte>(new Byte[8192]);
            while (ws.State == WebSocketState.Open)
            {
                WebSocketReceiveResult result;
                using (var ms = new MemoryStream())
                {
                    do
                    {
                        result = await ws.ReceiveAsync(buffer, CancellationToken.None);
                        ms.Write(buffer.Array, buffer.Offset, result.Count);
                    } 
                    while (!result.EndOfMessage);

                    ms.Seek(0, SeekOrigin.Begin);

                    string str = Encoding.UTF8.GetString(ms.ToArray());
                    Debug.Log("Message received"+str);
                    return;
                    if (str.Contains("history"))
                    {
                        HistoryInfo info = Utilities.Deserialize<HistoryInfo>(str);
                        recordHandler.LoadArray(info.content);
                    }
                    else if (str.Contains("watch")|| str.Contains("action"))
                    {
                        WatchInfo info = Utilities.Deserialize<WatchInfo>(str);
                        recordHandler.Load(info.content);
                    }

                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, string.Empty, CancellationToken.None); 
                    }
                }
            }

        }

        /// <summary>
        /// Method invoked when the Controller instance is being removed.
        /// Treat it as the destructor of the class.
        /// </summary>
        private void OnDestroy()
        {
            // TODO: Close the web socket here
            if (ws != null) ws.Dispose();
            // TODO: release memory for the thread that receives data from Judger 
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }
    }
}

