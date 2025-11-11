using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainView : MonoBehaviour
{
    CategoryButton selectButton;
    CategoryButton[] categoryList;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void Initialize()
    {
        categoryList = transform.GetComponentsInChildren<CategoryButton>();
        for (int i = 0; i < categoryList.Length; i++)
            categoryList[i].gameObject.SetActive(false);

        List <CategoryData> list = DataManager.Instance.GetCategoryList(0);
        for (int i = 0; i < list.Count; i++)
        {
            if (i < categoryList.Length)
            {
                categoryList[i].title.text = list[i].CATE_NM;
                categoryList[i].gameObject.SetActive(true);
                categoryList[i].categoryIndex = list[i].CATE_SEQ;
            }
        }
    }

    public CategoryButton[] GetCategoryList()
    {
        return categoryList;
    }

    public CategoryButton GetCategory(int index)
    {
        if (index >= categoryList.Length)
            return null;

        CategoryButton cb = null;
        for (int i = 0; i < categoryList.Length; i++)
        {
            if (categoryList[i].categoryIndex == index)
            {
                cb = categoryList[i];
                break;
            }
        }

        return cb;
    }

    public void Show()
    {
        gameObject.SetActive(true);

        List<CategoryData> list = new List<CategoryData>();
        for (int i = 0; i < categoryList.Length; i++)
        {
            if (categoryList[i].categoryIndex < 0)
                continue;

            List<CategoryData>  keys = DataManager.Instance.GetCategoryList(categoryList[i].categoryIndex);
            if (keys.Count > 0)
            {
                //foreach(KeywordData data in keys)
                //    data.category = categoryList[i].index;

                list.AddRange(keys);
            }
        }

        if (list.Count < 0)
            return;

        list = PlayManager.Instance.ShuffleList(list);

        List<DropItem> items = DropItemManager.Instance.MakeDropItem(list.Count);
		for (int i = 0; i < items.Count; i++)
		{
            items[i].SetCategoryData(list[i]);
            //items[i].SetKeywordData(list[i]);
        }
	}

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void OnSelectItem(DropItem item)
    {
        PlayManager.Instance.SetState(PlayManager.State.Thumbnail);
        PlayManager.Instance.thumbnailView.SetData(item.category_data);
    }
}