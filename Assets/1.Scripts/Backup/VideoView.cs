using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoView : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject uiPlayer;
    public GameObject playButton;
    public GameObject pauseButton;
    public Slider timer_bar;
    public Text timer;
    public Text totalTime;

    bool isLoad = false;

    // Start is called before the first frame update
    void Start()
    {
        //videoPlayer.loopPointReached += EndReached;
        //videoPlayer.prepareCompleted += prepareCompleted;
    }

    public void Show()
    {
        //uiPlayer.SetActive(true);
        gameObject.SetActive(true);
        videoPlayer.time = 0f;
        videoPlayer.Play();

        playButton.SetActive(false);
        pauseButton.SetActive(true);
    }

    public void SetFilePath(string filePath)
    {
        videoPlayer.targetTexture.Release();
        videoPlayer.url = filePath;
        videoPlayer.Play();
        isLoad = true;

        videoPlayer.loopPointReached += EndReached;
        videoPlayer.prepareCompleted += prepareCompleted;
    }

    public void Hide()
    {
        videoPlayer.Stop();
        videoPlayer.loopPointReached -= EndReached;
        videoPlayer.prepareCompleted -= prepareCompleted;
        //videoPlayer.targetTexture.Release();
        //uiPlayer.SetActive(false);
        gameObject.SetActive(false);
    }

    public void OnPlayButton()
    {
        videoPlayer.Play();
        playButton.SetActive(false);
        pauseButton.SetActive(true);
    }

    public void OnPauseButton()
    {
        videoPlayer.Pause();
        playButton.SetActive(true);
        pauseButton.SetActive(false);
    }

    public void OnNextButton()
    {
        videoPlayer.time += 5;
    }

    public void OnPreButton()
    {
        videoPlayer.time -= 5;
    }

    public void OnVolumeUp()
    {
        float v = WindowVolumeManager.GetSystemVolume(WindowVolumeManager.VolumeUnit.Scalar);
        Debug.Log("Window volume : " + v);

        if (v < 1)
        {
            v = Mathf.Clamp(v + 0.05f, 0, 1);
            WindowVolumeManager.SetSystemVolume(v, WindowVolumeManager.VolumeUnit.Scalar);
            Debug.Log("Window set volume : " + v);
        }
    }

    public void OnVolumeDown()
    {
        float v = WindowVolumeManager.GetSystemVolume(WindowVolumeManager.VolumeUnit.Scalar);
        Debug.Log("Window volume : " + v);
        if (v > 0)
        {
            v = Mathf.Clamp(v - 0.05f, 0, 1);
            WindowVolumeManager.SetSystemVolume(v, WindowVolumeManager.VolumeUnit.Scalar);
            Debug.Log("Window set volume : " + v);
        }
    }

    void prepareCompleted(VideoPlayer vp)
    {
        if (isLoad)
        {
            videoPlayer.time = videoPlayer.length / 10f;
            videoPlayer.Pause();
            isLoad = false;

            timer.text = "00:00";
            totalTime.text = GetTimeText((float)videoPlayer.length);
            timer_bar.value = 0;
        }
    }

    void EndReached(VideoPlayer vp)
    {
        Debug.Log("Attract play end");
        //PlayManager.Instance.detailView.zoomView.Hide();
    }

	private void Update()
	{
        if (videoPlayer.isPlaying)
        {
            timer.text = GetTimeText((float)videoPlayer.time);
            totalTime.text = GetTimeText((float)videoPlayer.length);

            float process = (float)videoPlayer.time / (float)videoPlayer.length;
            timer_bar.value = process;
        }
	}

	string GetTimeText(float t)
    {
        string text = string.Empty;

        int time = (int)t;
        int hour = time / 3600;
        if (hour > 0)
            time %= 3600;
        int min = time / 60;
        int sec = time % 60;

        if (hour > 0)
            text = hour.ToString("0") + " : " + min.ToString("00") + " : " + sec.ToString("00");
        else
            text = min.ToString("0") + " : " + sec.ToString("00");

        return text;
    }
}
