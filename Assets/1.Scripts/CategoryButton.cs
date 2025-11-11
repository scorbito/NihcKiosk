using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CategoryButton : MonoBehaviour
{
    public int index;
    //public int keywordIndex = -1;
    public int categoryIndex = -1;
    
    public bool isBGAlpha;
    public bool isTextAlpha;
    public Text title;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public Color GetBGColor()
    {
        Color bgColor = GetComponent<Image>().color;

        return bgColor;
    }

    public Color GetTextColor()
    {
        Color textColor = transform.GetComponentInChildren<Text>().color;

        return textColor;
    }

    public void OnClick()
    {
        PlayManager.Instance.OnCategoryButton(this);
    }
}
