using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchInfo : MonoBehaviour
{
    public float CheckTime = 60;
    public float ShowTime = 10;
    public GameObject panel;

    float timer = 0;

    // Start is called before the first frame update
    void Start()
    {
        timer = CheckTime;
        panel.SetActive(false);
    }

    public void OnReset()
    {
        timer = CheckTime;
        panel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
        {
            OnReset();
        }

        if (panel.activeSelf)
        {
            timer -= Time.deltaTime;
            if (timer < 0)
            {
                OnReset();
            }
        }
        else
        {
            timer -= Time.deltaTime;
            if (timer < 0)
            {
                panel.SetActive(true);
                timer = ShowTime;
            }
        }
    }
}
