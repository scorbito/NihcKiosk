using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using System.IO;
using System;

public class AttractManager : MonoBehaviour
{
    public static AttractManager Instance;

    enum State
    {
        Wait,
        Load,
        Play,
        End,
    }

    public VideoPlayer videoPlayer;
    public GameObject videoTexture;
    public MediaTimer mediaTimer;

    public int pcNum = 0;
    

    int startHour = 0;
    int minute = 30;
    //int second = 0;
    bool isSyncPlay = false;
    int playIndex = 0;
    bool isTest = false;

    bool useNetwork = true;
    string serverIP = "localhost";
    int serverPort = 5555;

    State state;

    List<DirectoryInfo> dirList = new List<DirectoryInfo>();
    float timer = 0;

	private void Awake()
	{
        Instance = this;
    }

	// Start is called before the first frame update
	void Start()
    {
        LoadSetting();

        //videoPlayer.url = DataManager.Instance.RootPath + "Data/attract.mp4";
        videoPlayer.loopPointReached += EndReached;
        videoPlayer.prepareCompleted += prepareCompleted;

        string dir = DataManager.Instance.RootPath + "Attract/";
        DirectoryInfo dinfo = new DirectoryInfo(dir);
        if (dinfo.Exists)
        {
            DirectoryInfo[] list = dinfo.GetDirectories();
            dirList.AddRange(list);
            dirList.Sort((a, b) => a.Name.CompareTo(b.Name));
        }
        else
            Debug.Log("어트렉트 폴더 없음 - " + dir);

        playIndex = 0;
        state = State.Wait;
        Hide();

        if (useNetwork)
            NetworkManager.Instance.ConnectToServer(serverIP, serverPort);
    }

    public int GetVideoCount()
    {
        return dirList.Count;
    }

    public void PlayVideo(int index)
    {
        if (state == State.Play)
            return;

        mediaTimer.Show();

        DirectoryInfo dinfo = dirList[index];
        FileInfo[] files = dinfo.GetFiles();
        FileInfo file = files[pcNum];

        videoPlayer.url = file.FullName;// "Data/attract.mp4";
        videoPlayer.Play();
        //videoTexture.SetActive(true);
        //isPlaying = true;
        state = State.Load;
    }

    public void OnPlay()
    {
        videoPlayer.Play();
        videoTexture.SetActive(true);
        mediaTimer.gameObject.SetActive(false);
        state = State.Play;
        PlayManager.Instance.OnAttractPlay();
    }

    public void Hide()
    {
        videoPlayer.Stop();
        videoPlayer.time = 0;
        videoPlayer.targetTexture.Release();

        videoTexture.SetActive(false);
        mediaTimer.gameObject.SetActive(false);
        PlayManager.Instance.OnReset();
    }

	void prepareCompleted(VideoPlayer vp)
	{
        videoPlayer.time = 0;
        videoPlayer.Pause();
        
        //      if (isSyncPlay)
        //      {
        //          float s = (DateTime.Now.Second - second) + DateTime.Now.Millisecond / 1000f;
        //          videoPlayer.time = s;
        //          Debug.Log("video prepareCompleted second - " + s);
        //      }
        //videoTexture.SetActive(true);
    }

	void EndReached(VideoPlayer vp)
    {
        Debug.Log("Attract play end");
        StopVideo();
    }

    public void StopVideo()
    {
        videoPlayer.Stop();
        Hide();
        state = State.Wait;
        timer = 5;
    }

	private void Update()
	{
        if (dirList == null)
            return;

        if (state == State.Wait)
        {
            if(useNetwork == false)
                UpdateWait();
        }
        else if (state == State.Load)
        {
            //if (DateTime.Now.Second == 5)
            //{
            //    OnPlay();
            //}
        }
    }

    void UpdateWait()
    {
        DateTime now = DateTime.Now;
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (videoPlayer.isPlaying)
                Hide();
            else
            {
                int count = dirList.Count;
                //int index = now.Hour - hour;
                int index = now.Minute / 5;
                if (index >= count)
                    index = index % count;

                PlayVideo(index);
            }
        }

        if (isTest)
        {
            if (now.Second == 0)
            {
                Debug.Log(now.Minute + "분 " + now.Second + "초 - " + playIndex);
                PlayVideo(playIndex);
                playIndex = (playIndex + 1) % dirList.Count;
            }
        }
        else
        {
            bool check = true;
            if (timer > 0)
            {
                timer -= Time.deltaTime;
                if (timer < 0)
                    check = true;
                else
                    check = false;
            }

            if (check/* && isPlaying == false*/)
            {
                DateTime starTime = new DateTime(now.Year, now.Month, now.Day, startHour, 0, 0);
                TimeSpan t = now - starTime;
                int tmin = (int)t.TotalMinutes;
                int v = tmin % minute;

                if (v == 0)
                {
                    if (now.Second == 0)
                    {
                        int index = tmin / minute;
                        index = index % dirList.Count;
                        PlayVideo(index);
                    }
                }
                else
                {
                    v = minute - v;
                    if (v > 5)
                        timer = 60;
                    else if (v > 1)
                        timer = 1;
                    else
                        timer = 0;
                }
            }
        }
    }

    void LoadSetting()
    {
        string fileName = @"\setting.txt";
        string filePath = DataManager.Instance.RootPath + fileName;
        Debug.Log("setting file : " + filePath);

        if (File.Exists(filePath))
        {
            StreamReader sr = new StreamReader(filePath);
            while (true)
            {
                string readLine = sr.ReadLine();

                if (readLine == null)
                    break;

                if (readLine.Contains("#") || string.IsNullOrEmpty(readLine))
                    continue;

                string[] result = readLine.Split(new char[] { '|', '=' });
                for (int i = 0; i < result.Length; i++)
                {
                    result[i] = result[i].Trim().ToLower();
                }

                if (result[0].Equals("pc_number"))
                {
                    pcNum = int.Parse(result[1]);
                }

                if (result[0].Equals("minute"))
                {
                    minute = int.Parse(result[1]);
                }

				if (result[0].Equals("hour"))
				{
                    startHour = int.Parse(result[1]);
				}

                if (result[0].Equals("sync_play"))
                {
                    isSyncPlay = int.Parse(result[1]) == 0 ? false : true;
                }

                if (result[0].Equals("test_mode"))
                {
                    isTest = int.Parse(result[1]) == 0 ? false : true;
                }

                if (result[0].Equals("use_network"))
                {
                    useNetwork = int.Parse(result[1]) == 0 ? false : true;
                    Debug.Log("useNetwork : " + useNetwork);
                }

                if (result[0].Equals("server_ip"))
                {
                    serverIP = result[1];
                    Debug.Log("serverIP : " + serverIP);
                }

                if (result[0].Equals("server_port"))
                {
                    serverPort = int.Parse(result[1]);
                    Debug.Log("serverPort : " + serverPort);
                }
            }
            sr.Close();
        }
    }
}
