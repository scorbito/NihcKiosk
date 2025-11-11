using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//using TMPro;

public class ThumbnailButton : MonoBehaviour
{
    CategoryData categoryData;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SetData(CategoryData data)
    {
        categoryData = data;
        CategoryButton cbutton = PlayManager.Instance.mainView.GetCategory(categoryData.CATE_PARENT_SEQ);

        Text text = transform.Find("Text").GetComponent<Text>();
        text.text = data.CATE_NM;
        text.color = cbutton.GetTextColor();

        float h = text.preferredHeight + 20;
        if (h < 470)
            h = 470;

        RectTransform rectTrans = GetComponent<RectTransform>();
        GetComponent<RectTransform>().sizeDelta = new Vector2(rectTrans.sizeDelta.x, h);

        RectTransform parent = transform.parent.GetComponent<RectTransform>();
        parent.sizeDelta = new Vector2(parent.sizeDelta.x, h);

        GetComponent<Image>().color = cbutton.GetBGColor();
    }

    public void OnClick()
    {
        PlayManager.Instance.thumbnailView.OnButtonClick(this);
    }

    public CategoryData GetCategoryData()
    {
        return categoryData;
    }
}
