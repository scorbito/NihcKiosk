using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DropItem : MonoBehaviour
{
    public enum Shape
    {
        Box,
        Circle,
    }

    public Shape shape;

    SpriteRenderer bgImage = null;
    TextMeshPro text = null;
    SpriteRenderer image = null;
    GameObject selectImage;
    SpriteRenderer thumbBg = null;

    public CategoryData category_data = null;
    public KeywordData keyword_data = null;
    public FileData file_data = null;

    [HideInInspector]
    public string filePath;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void Initialize()
    {
        bgImage = GetComponent<SpriteRenderer>();
        text = transform.Find("Text").GetComponent<TextMeshPro>();
        image = transform.Find("Image").GetComponent<SpriteRenderer>();
        selectImage = transform.Find("Select").gameObject;
        thumbBg = transform.Find("ThumbBg").GetComponent<SpriteRenderer>();

        selectImage.SetActive(false);
        gameObject.SetActive(true);
    }

    public bool IsSelect
    {
        get { return selectImage.activeSelf; }
        set { selectImage.SetActive(value); }
    }

    public void SetCategoryData(CategoryData data)
    {
        category_data = data;
        CategoryButton button = PlayManager.Instance.mainView.GetCategory(data.CATE_PARENT_SEQ);

        bgImage.enabled = true;
        image.gameObject.SetActive(false);
        thumbBg.gameObject.SetActive(false);
        text.gameObject.SetActive(true);
        text.text = data.CATE_NM;

        // test
        //if (Application.isEditor)
        //{
        //    var list = DataManager.Instance.GetKeywordList(data.KEYWORD_SEQ);
        //    //var list = DataManager.Instance.GetFileList(data.KEYWORD_SEQ);
        //    text.text += "(" + list.Count + ")";
        //}

        SetRandomScale();

        Color bgColor = button.GetBGColor();
        Color textColor = button.GetTextColor();

        int rand = Random.Range(0, 2);
        if (rand == 0)
        {
            if (button.isBGAlpha)
                bgColor.a = 0.9f;

            bgImage.color = bgColor;
            text.color = textColor;
        }
        else
        {
            if (button.isTextAlpha)
                textColor.a = 0.9f;

            bgImage.color = textColor;
            text.color = bgColor;
        }
    }

    public void SetKeywordData(KeywordData data)
    {
        keyword_data = data;
        CategoryButton button = PlayManager.Instance.mainView.GetCategory(data.category);

        bgImage.enabled = true;
        image.gameObject.SetActive(false);
        thumbBg.gameObject.SetActive(false);
        text.gameObject.SetActive(true);
        text.text = data.TITLE;

        // test
        if (Application.isEditor)
        {
            var list = DataManager.Instance.GetKeywordList(data.KEYWORD_SEQ);
            //var list = DataManager.Instance.GetFileList(data.KEYWORD_SEQ);
            text.text += "(" + list.Count + ")";
        }

        SetRandomScale();

        Color bgColor = button.GetBGColor();
        Color textColor = button.GetTextColor();

        int rand = Random.Range(0, 2);
        if (rand == 0)
        {
            if (button.isBGAlpha)
                bgColor.a = 0.9f;

            bgImage.color = bgColor;
            text.color = textColor;
        }
        else
        {
            if (button.isTextAlpha)
                textColor.a = 0.9f;

            bgImage.color = textColor;
            text.color = bgColor;
        }
    }

    public void SetThumbKeywordData(KeywordData data)
    {
        keyword_data = data;
        CategoryButton button = PlayManager.Instance.mainView.GetCategory(data.category);

        bgImage.enabled = false;
        image.gameObject.SetActive(false);

        thumbBg.gameObject.SetActive(true);

        text.gameObject.SetActive(true);
        text.text = data.TITLE;

        // test
        if (Application.isEditor)
        {
            var list = DataManager.Instance.GetKeywordList(data.KEYWORD_SEQ);
            text.text += "(" + list.Count + ")";
        }

        SetRandomScale();

        Color bgColor = button.GetBGColor();
        Color textColor = button.GetTextColor();

        int rand = Random.Range(0, 2);
        if (rand == 0)
        {
            if (button.isBGAlpha)
                bgColor.a = 0.9f;

            thumbBg.color = bgColor;
            text.color = bgColor;
        }
        else
        {
            if (button.isTextAlpha)
                textColor.a = 0.9f;

            thumbBg.color = textColor;
            text.color = textColor;
        }
    }

    public void SetThumbnailData(FileData data)
    {
        file_data = data;
        //string file = data.STRG_FILE_NM.Split('.')[0];
        string path = DataManager.Instance.RootPath + "/files/" + data.STRG_FILE_NM;
        image.gameObject.SetActive(true);
        text.gameObject.SetActive(false);
        thumbBg.gameObject.SetActive(false);

        filePath = path;

        Texture2D texture = ResourceManager.Instance.GetTextureSut(path + ".suticon");
        //Texture2D texture = ResourceManager.Instance.GetTextureNormal(path);
        if (texture == null)
        {
            Debug.Log(filePath + ".suticon");
            gameObject.SetActive(false);
            return;
        }

        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
		image.sprite = sprite;

        SetRandomScale();
    }

    public void SetData()
    {
        SetRandomScale();
    }

    void SetRandomScale()
    {
        float scale = Random.Range(0.7f, 1.3f);
        int angle = Random.Range(-45, 45);

        transform.localScale = new Vector3(scale, scale, 1);
        transform.localEulerAngles = new Vector3(0, 0, angle);

        if (gameObject.name.Contains("Box"))
        {
            float rand = Random.Range(0.8f, 1f);
            BoxCollider2D collider = GetComponent<BoxCollider2D>();
            collider.size = new Vector2(rand, rand);
        }
        else
        {
            float rand = Random.Range(0.4f, 0.5f);
            CircleCollider2D collider = GetComponent<CircleCollider2D>();
            collider.radius = rand;
        }
    }
}
