using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using System.Collections.Concurrent;

public class NetworkManager : MonoBehaviour
{
    public const string GAME_OBJECT_NAME = "NetworkManager";

    static private NetworkManager instance;
    static public NetworkManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject gameObject = GameObject.Find(GAME_OBJECT_NAME);
                if (gameObject == null)
                    instance = new GameObject(GAME_OBJECT_NAME).AddComponent<NetworkManager>();
                else
                {
                    instance = gameObject.GetComponent<NetworkManager>();
                    if (instance == null)
                    {
                        instance = gameObject.AddComponent<NetworkManager>();
                    }
                }
            }
            return instance;
        }
    }

    enum State
    {
        None,
        Connecting,
        Failed,
        Success
    }

    public string serverIP = "localhost";
    public int serverPort = 5555;
    //bool isConnecting = true;

    private TcpClient socketConnection;
    private Thread clientReceiveThread;

    public delegate void ReceiveCallback(string packet);
    public delegate void ConnectCallbeck(bool isConnected);
    public delegate void LogCallback(string packet);

    //ConnectCallbeck OnConnectCallback;
    ReceiveCallback OnReceiveCallback;
    LogCallback OnLogCallback;

    ConcurrentQueue<string> recvQueue = new ConcurrentQueue<string>();
    int net_id = -1;
    State state = State.None;
    float timer;


    void Start()
    {
        //ConnectToTcpServer();
    }

	public void ConnectToServer(string ip, int port, LogCallback logcallback=null)
	{
        //OnConnectCallback = connectcallback;
        //OnReceiveCallback = receivecallback;

        serverIP = ip;
        serverPort = port;

        OnLogCallback = logcallback;
        ConnectToServer();
    }

	private void OnApplicationQuit()
	{
        state = State.None;
        if(clientReceiveThread != null)
            clientReceiveThread.Abort();

        if (socketConnection != null)
        {
            socketConnection.Close();
        }
    }

    public void Disconnect()
    {
        state = State.None;
        if (clientReceiveThread != null)
            clientReceiveThread.Abort();

        if (socketConnection != null)
        {
            socketConnection.Close();
        }
    }

    public void ConnectToServer()
    {
        state = State.Connecting;

        try
        {
            AddLog("서버접속 시도... " + serverIP + ":" + serverPort);

            clientReceiveThread = new Thread(new ThreadStart(ListenForData));
            clientReceiveThread.IsBackground = true;
            clientReceiveThread.Start();
        }
        catch (Exception e)
        {
            Debug.Log("On client connect exception " + e);
            //if(OnConnectCallback != null)
                //OnConnectCallback(false);
        }
    }

    private void ListenForData()
    {
        try
        {
            socketConnection = new TcpClient(serverIP, serverPort);
            OnConnectResult(true);

            Byte[] bytes = new Byte[2048];
            while (state == State.Success)
            {
                // Get a stream object for reading 				
                using (NetworkStream stream = socketConnection.GetStream())
                {
                    int length;
                    // Read incomming stream into byte arrary.
                    while ((length = stream.Read(bytes, 0, bytes.Length)) != 0)
                    {
                        byte[] incommingData = new byte[length];
                        Array.Copy(bytes, 0, incommingData, 0, length);
                        // Convert byte array to string message. 						
                        string recvPacket = Encoding.UTF8.GetString(incommingData);
                        //RecvPacket(recvPacket);
                        recvQueue.Enqueue(recvPacket);
                        Debug.Log("Recv : " + recvPacket);
						//if (OnReceiveCallback != null)
						//    OnReceiveCallback(recvPacket);
					}
				}
            }
        }
        catch (SocketException socketException)
        {
            Debug.Log("Socket exception: " + socketException);
            OnConnectResult(false);
        }
    }

    void OnConnectResult(bool isResult)
    {
        //isConnecting = isResult;

        if (isResult)
        {
            Debug.Log("Server connect success!!");
            state = State.Success;
            SendLogin();
        }
        else
        {
            Debug.Log("Server connect failed..");
            state = State.Failed;
            timer = 1;
            //ConnectToServer();
        }

        //if (OnConnectCallback != null)
        //OnConnectCallback(isResult);
    }

    public void SendPacket(string packet)
    {
        if (socketConnection == null)
        {
            return;
        }
        try
        {
            // Get a stream object for writing. 			
            NetworkStream stream = socketConnection.GetStream();
            if (stream.CanWrite)
            {
                string clientMessage = packet;
                // Convert string message to byte array.                 
                byte[] clientMessageAsByteArray = Encoding.UTF8.GetBytes(clientMessage);
                // Write byte array to socketConnection stream.                 
                stream.Write(clientMessageAsByteArray, 0, clientMessageAsByteArray.Length);
                //Debug.Log("Client sent his message - should be received by server");
            }
        }
        catch (SocketException socketException)
        {
            Debug.Log("Socket exception: " + socketException);
        }
    }

    public void SetReceiveCallback(ReceiveCallback recvFaunction)
    {
        OnReceiveCallback = recvFaunction;
    }

    void Update()
    {
        if (recvQueue.Count > 0)
        {
            string packet;
            if (recvQueue.TryDequeue(out packet))
                RecvPacket(packet);
        }

        if (state == State.Failed)
        {
            timer -= Time.deltaTime;
            if (timer < 0)
                ConnectToServer();
        }
    }

    void AddLog(string logText)
    {
        if (OnLogCallback != null)
            OnLogCallback(logText);

        Debug.Log(logText);
    }

    // Recv Packet -------------------------------------
    public void RecvPacket(string packetText)
    {
        //AddLog(packetText);

        Packet packet = JsonUtility.FromJson<Packet>(packetText);
        if (packet.type == PacketType.Connected) // Connect seccess
        {
            ///OnRecvConnected(packet);
        }
        else if (packet.type == PacketType.PlayVideo)
        {
            int index = packet.id;
            AttractManager.Instance.PlayVideo(index);
        }
        else if (packet.type == PacketType.StopVideo)
        {
            AttractManager.Instance.StopVideo();
        }
        else if (packet.type == PacketType.Message)
        {

        }
    }

    void OnRecvConnected(Packet packet)
    {
        net_id = packet.id;
        SendLogin();
    }

    // Send Packet --------------------------------------
    public void SendLogin()
    {
        Packet packet = new Packet();
        packet.type = PacketType.Login;
        packet.id = AttractManager.Instance.pcNum;
        packet.data = AttractManager.Instance.GetVideoCount();
        string packetText = JsonUtility.ToJson(packet);
        SendPacket(packetText);
    }

    //public void SendMessage(string msg)
    //{
    //    Packet packet = new Packet();
    //    packet.type = PacketType.Message;
    //    packet.id = net_id;
    //    packet.data = msg;
    //    string packetText = JsonUtility.ToJson(packet);
    //    SendPacket(packetText);
    //}
}