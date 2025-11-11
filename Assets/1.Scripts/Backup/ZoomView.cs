using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ZoomView : MonoBehaviour
{
    public RawImage blurImage;
    public VideoView videoView;
    public RectTransform viewPort;
    public ZoomImage zoomImage;
    public Text title;
    public Text description;

    public RectTransform photoframe;
    public RectTransform maskframe;

    //bool isVideo = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void ShowVideo()
    {
        gameObject.SetActive(true);
        //title.text = PlayManager.Instance.detailView.keyword.text;

        zoomImage.Hide();
        videoView.Show();
        //videoView.gameObject.SetActive(true);
        blurImage.texture = videoView.videoPlayer.targetTexture;

        //isVideo = true;

        StartCoroutine(PlayOpen());
    }

    public void ShowImage(Texture texture)
    {
        gameObject.SetActive(true);
        //title.text = data.item_name;// PlayManager.Instance.detailView.keyword.text;
        //description.text = data.item_desc.Replace("\r\n", "");

        videoView.gameObject.SetActive(false);
        zoomImage.Show(texture);

        //blurImage.texture = PlayManager.Instance.detailView.blurImage.texture;
        float aspectRatio = (float)texture.width / texture.height;

        blurImage.GetComponent<AspectRatioFitter>().aspectRatio = aspectRatio;
        blurImage.gameObject.SetActive(true);

        //isVideo = false;

        StartCoroutine(PlayOpen());
    }

    public void Hide()
    {
        //PlayManager.Instance.detailView.OnZoomClose();

        videoView.Hide();
        gameObject.SetActive(false);
    }

    public void OnClose()
    {
        StartCoroutine(PlayClose());
        //Hide();
    }

    IEnumerator PlayOpen()
    {
        float AniTime = 1f;
        //float timer = 0;

        photoframe.sizeDelta = new Vector2(1780, 1780);
        maskframe.sizeDelta = new Vector2(1761, 1761);

        Vector3 imageScale = new Vector3(0.74f, 0.74f, 1);
        if (zoomImage.image.texture.width > zoomImage.image.texture.height)
            imageScale = new Vector3(0.82f, 0.82f, 1);

        zoomImage.transform.localScale = imageScale;
        videoView.transform.localScale = new Vector3(0.815f, 0.815f, 1);

        yield return null;

        photoframe.DOSizeDelta(new Vector2(2920, 2920), AniTime);
        maskframe.DOSizeDelta(new Vector2(2900, 2900), AniTime);
        zoomImage.transform.DOScale(Vector3.one, AniTime);
        videoView.transform.DOScale(Vector3.one, AniTime);

        yield return new WaitForSeconds(AniTime);

        //if (isVideo)
            //videoView.Show();
    }

    IEnumerator PlayClose()
    {
        float AniTime = 1f;
        //float timer = 0;

        //photoframe.sizeDelta = new Vector2(1780, 1780);
        //maskframe.sizeDelta = new Vector2(1761, 1761);
        //zoomImage.transform.localScale = new Vector3(0.8f, 0.8f, 1);
        //videoView.transform.localScale = new Vector3(0.8f, 0.8f, 1);
        Vector3 imageScale = new Vector3(0.735f, 0.735f, 1);
        if(zoomImage.image.texture.width > zoomImage.image.texture.height)
            imageScale = new Vector3(0.82f, 0.82f, 1);

        yield return null;

        photoframe.DOSizeDelta(new Vector2(1780, 1780), AniTime);
        maskframe.DOSizeDelta(new Vector2(1761, 1761), AniTime);

        zoomImage.transform.DOScale(imageScale, AniTime);
        zoomImage.image.transform.DOScale(Vector3.one, AniTime);
        videoView.transform.DOScale(new Vector3(0.815f, 0.815f, 1), AniTime);

        yield return new WaitForSeconds(AniTime);

        Hide();
    }
}
