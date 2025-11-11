using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using DG.Tweening;

public class CircleMove : MonoBehaviour
{
    public float range = 50;

    Vector2 start;
    Vector2 end;
    float time;
    float timer;
    bool isPlay = false;

    RectTransform rectTransform;
    // Start is called before the first frame update
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        SetFloating();
    }

    void SetFloating()
    {
        float v = range / 2f;
        float x = Random.Range(-v, v);
        float y = Random.Range(-v, v);
        end = new Vector2(x, y);
        start = rectTransform.anchoredPosition;
        time = Random.Range(3f, 5f);

        isPlay = true;
        timer = 0;
        //rectTransform.DOAnchorPos(new Vector2(x, y), t).OnComplete(SetFloating);
    }

	private void Update()
	{
        if (isPlay == false)
            return;

        timer += Time.deltaTime;
        if (timer < time)
        {
            Vector2 pos = Vector2.Lerp(start, end, timer / time);
            rectTransform.anchoredPosition = pos;
        }
        else
        {
            rectTransform.anchoredPosition = end;
            SetFloating();
        }
	}
}
