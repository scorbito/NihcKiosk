using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Line : MonoBehaviour
{
    public RectTransform start;
    public RectTransform end;
    RectTransform rectTransform;
    public Vector2 destPos1;
    public Vector2 destPos2;
    public float notDrawDistance = 0;
    public float lineSize = 2;
    public float thumbnailMoveTime = 1;

    public enum State
    {
        Wait,
        Start,
        Play,
        End,
    }

    State state = State.Play;

    // Start is called before the first frame update
    void Start()
    {
        rectTransform = GetComponent<Image>().rectTransform;
    }

    public RectTransform RectTransform
    {
        get
        {
            if (rectTransform == null)
                rectTransform = GetComponent<RectTransform>();

            return rectTransform;
        }
    }

    public void SetData(RectTransform _start, RectTransform _end, bool isSelect=false)
    {
        start = _start;
        end = _end;

        if (isSelect)
            SetState(State.Play);
        else
            SetState(State.Start);
    }

    public void SetPlay()
    {
        state = State.Play;
    }

    // Update is called once per frame
    void Update()
    {
        if (start == null || end == null || rectTransform == null || state != State.Play)
            return;

        Vector2 s = start.anchoredPosition;
        Vector2 e = end.anchoredPosition;

        RectTransform parent = rectTransform.parent.GetComponent<RectTransform>();
        Vector2 spos = RectTransformUtility.WorldToScreenPoint(null, start.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, spos, null, out s);

        Vector2 epos = RectTransformUtility.WorldToScreenPoint(null, end.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, epos, null, out e);

        rectTransform.anchoredPosition = s;
        float dis = Vector2.Distance(s, e);
        if (notDrawDistance > 0)
            dis -= notDrawDistance;

        float angel = getAngle(s, e);
        rectTransform.localEulerAngles = new Vector3(0, 0, angel - 90);
        rectTransform.sizeDelta = new Vector2(lineSize, dis);
    }

    void SetState(State state)
    {
        this.state = state;

        if (state == State.Start)
        {
            Vector2 s = start.anchoredPosition;
            Vector2 e = end.anchoredPosition;

            RectTransform parent = RectTransform.parent.GetComponent<RectTransform>();

            Vector2 spos = RectTransformUtility.WorldToScreenPoint(null, start.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, spos, null, out s);

            Vector2 epos = RectTransformUtility.WorldToScreenPoint(null, end.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, epos, null, out e);

            rectTransform.anchoredPosition = s;
            float dis = Vector2.Distance(s, e);
            if (notDrawDistance > 0)
                dis -= notDrawDistance;

            float angel = getAngle(s, e);
            rectTransform.localEulerAngles = new Vector3(0, 0, angel - 90);
            rectTransform.sizeDelta = new Vector2(lineSize, 0);

            rectTransform.DOSizeDelta(new Vector2(lineSize, dis), thumbnailMoveTime).OnComplete(OnStartAniCompleted);
        }
    }

    void OnStartAniCompleted()
    {
        SetState(State.Play);
    }

    float getAngle(Vector2 start, Vector2 end)
    {
        float dy = end.y - start.y;
        float dx = end.x - start.x;

        return Mathf.Atan2(dy, dx) * (180.0f / Mathf.PI);
    }
}
