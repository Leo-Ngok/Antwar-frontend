using System.Collections;
using System.Collections.Generic;
using System;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Helper;
using RecordIO;

namespace SocketConn
{
    // TODO: check for ws implementation in 
    // https://stackoverflow.com/questions/30523478/connecting-to-websocket-using-c-sharp-i-can-connect-using-javascript-but-c-sha
    /// <summary>
    /// Handle Network IO between the player and the Judger
    /// </summary>
    public class ClientController : MonoBehaviour
    {
        ClientWebSocket ws;
        RecordHandler recordHandler;
        // Start is called before the first frame update
        void Start()
        {
            recordHandler = GetComponent<RecordHandler>();
            ws = new ClientWebSocket();
            Thread thread = new Thread(new ThreadStart(Read));
            thread.Start();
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
            // TODO: Remove the line after you have implemented this function
            await Utilities.PlaceHolderTask("ClientController", "Connect");
            // TODO: Connect the player to the room 
            // References:
            // https://docs.saiblo.net/developer/developer.html#_20
            // https://docs.saiblo.net/developer/developer.html#_25

            return false;
        }

        /// <summary>
        /// Confirm that a connection to server is established.
        /// </summary>
        /// <param name="token">B64 token of the URI</param>
        public void ReplyConnectionSuceed(string token)
        {
            // TODO: encapsulate the payload token in a JSON object that to be sent to Judger.
            // TODO: Serialize as JSON string.
            // TODO: Call Write
        }

        /// <summary>
        /// Organize an action in 
        /// </summary>
        /// <param name="actionRequest"></param>
        public void SendAction (ActionRequest actionRequest)
        {
            // TODO: encapsulate the payload action in a JSON object that to be sent to Judger.
            // TODO: Serialize as JSON string.
            // TODO: Call Write
        }

        /// <summary>
        /// Send the JSON string to the remote Judger.
        /// </summary>
        /// <param name="buffer">Serialzied JSON string.</param>
        private async Task Write(string buffer)
        {
            // TODO: Remove the line after you have implemented this function
            await Utilities.PlaceHolderTask("ClientController", "Write");
            // TODO: Encode the JSON string in UTF-8 byte array and send it to remote Judger (implement yourself)
        }

        /// <summary>
        /// Read JSON string from the remote Judger (and pass it to Record handler).
        /// </summary>
        /// <returns></returns>
        private async void Read()
        {
            // TODO: Remove the line after you have implemented this function
            await Utilities.PlaceHolderTask("ClientController", "Read");
            // TODO: Implement decoder (in UTF-8) for received byte stream
            // TODO: receive messages from Judger and Deserialize: use functions in Utilities where necessary
        }

        /// <summary>
        /// Method invoked when the Controller instance is being removed.
        /// Treat it as the destructor of the class.
        /// </summary>
        private void OnDestroy()
        {
            // TODO: Close the web socket here
            // TODO: release memory for the thread that receives data from Judger
        }
    }
}

