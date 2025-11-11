using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//using TMPro;
using DG.Tweening;

public class DetailView : MonoBehaviour
{
    public Text title;
    public RawImage image;
    public Text description;
    public Image bg;

    int totalPage;
    int page;

    FileData file_data;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void Show(FileData data)
    {
        gameObject.SetActive(true);

        string str = data.TITLE.Replace('_', ' ');
        str = str.Split('.')[0];

        title.text = str;
        //description.text = data.DERPN;
        //string[] filename = data.STRG_FILE_NM.Split('.');
        description.text = data.KEYWORD;

        file_data = data;
        string path = DataManager.Instance.RootPath + "files/" + data.STRG_FILE_NM;
        Texture2D texture = ResourceManager.Instance.GetTextureNormal(path);
        image.texture = texture;
        image.GetComponent<AspectRatioFitter>().aspectRatio = (float)texture.width / texture.height;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void OnClose()
    {
        Hide();
    }

    public void OnLeftButton()
    {

    }

    public void OnRightButton()
    {

    }
}
