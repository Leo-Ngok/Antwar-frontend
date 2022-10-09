using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class ServerController : MonoBehaviour
{
    // Start is called before the first frame update
    Socket sockfd;
    GameController gameController;
    const int buf_size = 1024;
    List<Socket> sockets;
    private List<Thread> clientThreads;
    Thread serverThread;
    void Start()
    {
        sockets = new List<Socket>();
        clientThreads = new List<Thread>();
        gameController = GetComponent<GameController>();
        IPAddress ipAddr = IPAddress.Any;
        IPEndPoint endPoint = new IPEndPoint(ipAddr, 23000);
        sockfd = new Socket(ipAddr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        //sockfd.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        sockfd.Bind(endPoint);
        sockfd.Listen(20);
        Debug.Log("Socket server established");
        serverThread = new Thread(new ThreadStart(() =>
        {
            while(true) { Accept();  }
        }));
        serverThread.Start();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Recv(object client)
    {
        Socket _client = (Socket)client;
        byte[] buffer = new byte[buf_size];
        // var msgbyte = await _client.ReceiveAsync(buffer, SocketFlags.None);
        while (true)
        {
            using (var stream = new NetworkStream(_client))
            {
                int len = stream.Read(buffer, 0, buffer.Length);
                if (len == 0) break;
            }
            int strlen = 0;
            while (buffer[strlen++] != 0) ;
            strlen--;
            string msg = Encoding.UTF8.GetString(buffer, 0, strlen);
            Array.Clear(buffer, 0, strlen);
            gameController.respond(msg);
            
        }
        
    }
    
    async void Accept()
    {
        Socket handler = await sockfd.AcceptAsync();
        Debug.Log("Client with IP "
                  + ((IPEndPoint)handler.RemoteEndPoint).Address.ToString()
                  + " accepted");
        sockets.Add(handler);
        Thread client_thread = new Thread(new ParameterizedThreadStart(Recv));
        client_thread.Start(handler);
        clientThreads.Add(client_thread);
    }
    public void Broadcast(string msg)
    {
        int n = sockets.Count;
        byte[] buf = Encoding.UTF8.GetBytes(msg);
        for(int i = 0; i < n; i++)
        {
            Debug.Log("Bytes prepared:" + buf.Length);
            using (var stream = new NetworkStream(sockets[i]))
            {
                stream.Write(buf, 0, buf.Length);
            }
            //int len = await sockets[i].SendAsync(buf, SocketFlags.None);
            //Debug.Log("Bytes sent"+len.ToString());
        }
    }
    private void OnDestroy()
    {
        foreach (Socket sock in sockets)
        {
            sock.Close();
        }
        sockfd.Close();
    }
}
