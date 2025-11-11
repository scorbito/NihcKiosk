using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class LoadManager : MonoBehaviour
{
    public Text loadText;

    List<string> loadList = new List<string>();
    int index = 0;

    public string DataPath;

    // Start is called before the first frame update
    void Start()
    {
        if (Application.isEditor)
        {
            if (string.IsNullOrEmpty(DataPath))
                Debug.LogError("RootPath is null");
        }
        else
        {
            DataPath = Application.dataPath;
            DataPath = Directory.GetParent(DataPath).FullName + "/Data/files/";
        }

        loadText.text = "Start check file.. " + DataPath;
        Invoke("StartCheck", 1);
    }

    void StartCheck()
    {
        CheckFile(DataPath);

        if (loadList.Count > 0)
        {
            loadText.text = "File count : " + loadList.Count;

            index = -1;
            Invoke("LoadNext", 1f);
        }
        else
            OnLoadCompleted();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CheckFile(string path)
    {
        DirectoryInfo dir = new DirectoryInfo(path);

        FileInfo[] files = dir.GetFiles();
        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].Name.Contains(".suticon") /*|| files[i].Name.Contains(".sut")*/)
                continue;

            //string sutname = files[i].FullName + ".sut";
            string suticon = files[i].FullName + ".suticon";
            if (File.Exists(suticon) == false /*|| File.Exists(sutname) == false*/)
                loadList.Add(files[i].FullName);
        }

        DirectoryInfo[] dirlist = dir.GetDirectories();
        for (int i = 0; i < dirlist.Length; i++)
        {
            CheckFile(dirlist[i].FullName);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void LoadNext()
    {
		index++;

		if (index >= loadList.Count)
		{
            loadText.text = "Loading... (" + index + " / " + loadList.Count + ")\n\n Completed!";
            Invoke("OnLoadCompleted", 0.1f);
		}
		else
		{
			loadText.text = "Loading... (" + index + " / " + loadList.Count + ")\n\n" + loadList[index];

            Texture2D texture = ResourceManager.Instance.GetTextureNormal(loadList[index]);

            // Icon
            string savefile = loadList[index] + ".suticon";
            if (File.Exists(savefile) == false)
                ResourceManager.Instance.SaveTextureSut(savefile, texture, 256);

            //savefile = loadList[index] + ".sut";
            //if(File.Exists(savefile) == false)
            //ResourceManager.Instance.SaveTextureSut(savefile, texture, 4096);

            Invoke("LoadNext", 0.1f);
        }
	}

    void OnLoadCompleted()
    {
        Invoke("LoadPlayScene", 0.5f);
    }

    void LoadPlayScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Play");
    }
}
