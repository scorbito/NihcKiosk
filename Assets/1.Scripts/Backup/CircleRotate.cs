using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CircleRotate : MonoBehaviour
{
    public float startTime = 30;
    public float endTime = 60;

    // Start is called before the first frame update
    void Start()
    {
        SetRotate();

        float angle = Random.Range(0, 360);
        transform.localEulerAngles = new Vector3(0, 0, angle);
    }

    void SetRotate()
    {
        float t = Random.Range(startTime, endTime);
        float angle = 360;
        if (Random.Range(0, 2) == 0)
            angle = -360;

        transform.DORotate(new Vector3(0, 0, angle), t, RotateMode.FastBeyond360).SetLoops(-1).SetEase(Ease.Linear).OnComplete(SetRotate);
    }
}
