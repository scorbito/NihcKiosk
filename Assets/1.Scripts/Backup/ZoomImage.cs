using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ZoomImage : MonoBehaviour
{
    public ScrollRect scrollRect;
    public RawImage image;
    public float zoomRate = 0.001f;

    bool isZoom = false;
    float startDistance = 0;
    float startScale = 1;

    // test
    float mouseX;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void Show(Texture texture)
    {
        gameObject.SetActive(true);

        image.transform.localScale = Vector3.one;
        image.texture = texture;

		AspectRatioFitter arf = image.GetComponent<AspectRatioFitter>();
		arf.aspectRatio = texture.width / (float)texture.height;

		//RectTransform viewportRect = image.transform.parent.GetComponent<RectTransform>();
		//if (arf.aspectRatio > 1)
		//    viewportRect.sizeDelta = new Vector2(viewportRect.sizeDelta.x, -800);
		//else
		//    viewportRect.sizeDelta = new Vector2(viewportRect.sizeDelta.x, 0);
	}

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Hide();

        if (Input.touchCount > 1)
        {
            if (isZoom)
            {
                float current = Vector2.Distance(Input.touches[0].position, Input.touches[1].position);
                float v = current - startDistance;

                float s = v * zoomRate;
                SetScale(s);

                Debug.Log("startDistance : " + startDistance + " / current : " + current + " / scale " + s);
            }
            else
            {
                startScale = image.transform.localScale.x;
                startDistance = Vector2.Distance(Input.touches[0].position, Input.touches[1].position);
                isZoom = true;
            }
            scrollRect.enabled = false;
        }
        else
        {
            if (isZoom)
            {
                isZoom = false;
                scrollRect.enabled = true;
            }
        }

        // 확대 테스트
        if (Input.mouseScrollDelta.y != 0)
        {
            float scale = image.transform.localScale.x;
            scale += Input.mouseScrollDelta.y * 0.1f;
            scale = Mathf.Clamp(scale, 0.5f, 10f);
            image.transform.localScale = new Vector3(scale, scale, 1);
        }

        // 핀치투줌 마우스 테스트
        //if (Input.GetMouseButtonDown(1))
        //{
        //    mouseX = Input.mousePosition.x;
        //    startScale = image.transform.localScale.x;
        //}

        //if (Input.GetMouseButton(1))
        //{
        //    float v = Input.mousePosition.x - mouseX;
        //    float s = v * zoomRate;
        //    SetScale(s);
        //    Debug.Log("마우스 이동 거리 : " + v + " 크기 : " + s);
        //}
    }

    void SetScale(float s)
    {
        //float scale = image.transform.localScale.x;
        float scale = startScale + s;
        scale = Mathf.Clamp(scale, 0.5f, 10f);

        image.transform.localScale = new Vector3(scale, scale, 1);
    }
}
