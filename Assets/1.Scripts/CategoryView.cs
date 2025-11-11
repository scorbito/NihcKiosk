using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CategoryView : MonoBehaviour
{
    public Transform buttonParent;

    CategoryButton button;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void Initialize()
    {
        
    }
    public void Show()
    {
        gameObject.SetActive(true);

        if (button != null)
        {
            Destroy(button.gameObject);
        }

        CategoryButton categoryButton = PlayManager.Instance.GetCategoryButton();
        button = GameObject.Instantiate(categoryButton.gameObject, buttonParent).GetComponent<CategoryButton>();

        if (button.categoryIndex < 0)
        {
            Debug.Log("CategoryButton index is -1");
            return;
        }

        
        Reflash();
	}

    public void Reflash()
    {
        List<CategoryData> list = DataManager.Instance.GetCategoryList(button.categoryIndex);
        //for (int i = 0; i < list.Count; i++)
        //    list[i].category = button.index;

        List<DropItem> items = DropItemManager.Instance.MakeDropItem(list.Count);
        for (int i = 0; i < items.Count; i++)
        {
            items[i].SetCategoryData(list[i]);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void OnMainButton()
    {
        PlayManager.Instance.OnMainButton();
    }

    public void OnSelectItem(DropItem item)
    {
        PlayManager.Instance.SetState(PlayManager.State.Thumbnail);
        PlayManager.Instance.thumbnailView.SetData(item.category_data);
    }
}