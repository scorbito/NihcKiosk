using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NetworkTest : MonoBehaviour
{
    public static NetworkTest Instance;

    public Text dummy;
    public int limitCount = 1000;
    public InputField inputServerIP;
    public InputField inputNick;
    public InputField inputSendMsg;

    RectTransform content;
    List<Text> listLog = new List<Text>();
    float timer = 0;
    
    private void Awake()
	{
        Instance = this;
    }

	// Start is called before the first frame update
	void Start()
    {
        content = dummy.transform.parent.GetComponent<RectTransform>();
        dummy.gameObject.SetActive(false);

        inputServerIP.text = PlayerPrefs.GetString("serverip", "localhost:8080");
    }

    public void OnConnectButton()
    {
        string ip = inputServerIP.text.Trim();
        string playerName = inputNick.text.Trim();
        //NetworkManager.Instance.serverIP = ip;

        PlayerPrefs.SetString("serverip", ip);
        //WebSocketManager.Instance.ConnectToServer("testNick", "testCharacter");
        NetworkManager.Instance.ConnectToServer(ip, 5555, AddLog);
    }

    public void OnSendButton()
    {
        if (string.IsNullOrEmpty(inputSendMsg.text))
            return;

        string msg = inputSendMsg.text.Trim();
        AddLog("서버메세지 전송 : " + msg);
        //WebSocketManager.Instance.SendMsg(msg);
        NetworkManager.Instance.SendMessage(msg);
    }

    public void AddLog(string logText)
    {
        Text text = Instantiate(dummy, content).GetComponent<Text>();
        text.text = logText;
        text.transform.localScale = Vector3.one;
        text.transform.position = Vector3.zero;
        text.rectTransform.sizeDelta = new Vector2(text.rectTransform.sizeDelta.x, text.preferredHeight);
        text.gameObject.SetActive(true);
        timer = 0.1f;
    }

    void SetScrollEndPos()
    {
        float h = GetComponentInChildren<ScrollRect>().GetComponent<RectTransform>().sizeDelta.y;
        if (content.sizeDelta.y > h)
        {
            float y = h - content.anchoredPosition.y;
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, y);
        }
    }

    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Space))
            //NetworkManager.Instance.SendPacket("test...");

        if (timer > 0)
        {
            timer -= Time.deltaTime;
            if (timer < 0)
                SetScrollEndPos();
        }
    }

    public void ConnectCallbeck(bool isConnected)
    {
        AddLog("서버접속 결과 : " + isConnected);
    }

    //public void ReceiveCallback(string packet)
    //{
    //    AddLog("받은패킷 : " + packet);

    //    JSONObject jsondata = new JSONObject(packet);
    //    int type = (int)jsondata["Type"].i;
    //    AddLog("Net Type : " + type.ToString());
    //    if (type == 0) // Connect seccess
    //    {
    //        //JSONObject common = jsondata["CommonConfig"];
    //        //configData.users = new List<UserData>();
    //        //List<JSONObject> list = common["Users"].list;
    //        //for (int i = 0; i < list.Count; i++)
    //        //{
    //        //    UserData user = new UserData();
    //        //    user.name = list[i]["Name"].str;
    //        //    user.school = list[i]["School"].str;
    //        //    configData.users.Add(user);

    //        //    AddLog("(add user) " + user.name + " / " + user.school);
    //        //}

    //        int netid = (int)jsondata["netid"].i;

    //        AddLog("(netid) " + netid);

    //        //OnNetworktCompleted();
    //    }
    //}

}
