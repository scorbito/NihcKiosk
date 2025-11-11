using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MediaTimer : MonoBehaviour
{
    public Image[] images;
    public Text text;
    float timer = 0;
    int index;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void Show()
    {
        timer = 0;
        index = 0;

        for (int i = 0; i < images.Length; i++)
        {
            images[i].gameObject.SetActive(true);
        }

        text.text = "5초 후 미디어 아트가 시작됩니다...";

        gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if ((index+1) < timer)
        {
            images[index].gameObject.SetActive(false);
            index++;

            text.text = (5-index) + "초 후 미디어 아트가 시작됩니다...";

            if (index >= images.Length)
            {
                gameObject.SetActive(false);
                AttractManager.Instance.OnPlay();
            }
        }
    }
}
