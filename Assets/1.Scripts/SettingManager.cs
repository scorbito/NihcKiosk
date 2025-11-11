using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class SettingManager : MonoBehaviour
{
    public string fileName = "setting.txt";

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void LoadSetting()
    {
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
                    int value = int.Parse(result[1]);
                }

                if (result[0].Equals("test_mode"))
                {
                    bool value = int.Parse(result[1]) == 0 ? false : true;
                }
            }
            sr.Close();
        }
    }
}
