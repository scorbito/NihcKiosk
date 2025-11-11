using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//using TMPro;

public class ThumbnailView : MonoBehaviour
{
    public Transform buttonParent;
    public GameObject buttonDummy;

    public Image titleImage;
    public Text titleText;

    public DetailView detailView;
    List<ThumbnailButton> buttonList = new List<ThumbnailButton>();

    CategoryData category_data;
    bool isKeywordView = false;
    int maxFileCount = 60;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void Initialize()
    {
        buttonDummy.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        ClearButton();
        //titleImage.gameObject.SetActive(false);
    }

    public void SetData(CategoryData data)
    {
        category_data = data;

        AddButton(data);
        MakeCategoryIcon(data);

        isKeywordView = false;
    }

    public void OnBackButton()
    {
        //if (buttonList.Count > 1)
        //{
        //    ThumbnailButton button = buttonList[buttonList.Count - 1];
        //    buttonList.Remove(button);
        //    Destroy(button.gameObject);

        //    button = buttonList[buttonList.Count - 1];
        //    MakeCategoryIcon(button.GetCategoryData());

        //    button.GetComponent<Button>().enabled = true;
        //}

        if (isKeywordView)
        {
            MakeCategoryIcon(category_data);
        }
        else
        {
            if (PlayManager.Instance.GetCategoryButton() == null)
                PlayManager.Instance.SetState(PlayManager.State.Main);
            else
                PlayManager.Instance.SetState(PlayManager.State.Category);
        }
    }

    void ClearButton()
    {
        for (int i = 0; i < buttonList.Count; i++)
            Destroy(buttonList[i].gameObject);

        buttonList.Clear();
    }

    void AddButton(CategoryData data)
    {
        if(buttonList.Count > 0)
            buttonList[buttonList.Count - 1].GetComponent<Button>().enabled = false;

        ThumbnailButton button = GameObject.Instantiate(buttonDummy, buttonParent).GetComponent<ThumbnailButton>();
        button.gameObject.SetActive(true);
        buttonList.Add(button);
        button.SetData(data);
    }

    void MakeCategoryIcon(CategoryData data)
    {
        //titleText.text = data.CATE_NM;

        StartCoroutine(MakeFiles(data));
        isKeywordView = false;
        titleImage.gameObject.SetActive(false);

        //      int rand = Random.Range(0, 2);

        //      if (isRandom == false)
        //          rand = (viewMode + 1) % 2;

        //      if (rand == 0)    // Keyword
        //      {
        //          MakeKeywords(data);
        //      }
        //else // File
        //{
        //          MakeFiles(data);
        //      }
        //      viewMode = rand;
    }

    IEnumerator MakeKeywords(FileData data)
    {
        DropItemManager.Instance.gameObject.SetActive(false);

        yield return null;

        List<FileData> list = DataManager.Instance.GetKeywordFileList(data.KEYWORD);
        //for (int i = 0; i < list.Count; i++)
            //list[i].category = data.category;

        Debug.Log("Keyword search - keyword : " + data.KEYWORD + " / count : " + list.Count);

        if (list.Count < 0)
            yield break;

        if (list.Count > maxFileCount)
        {
            list = PlayManager.Instance.ShuffleList(list);
            list = list.GetRange(0, maxFileCount);
        }

        List<DropItem> items = DropItemManager.Instance.MakeDropItem(list.Count);
        for (int i = 0; i < items.Count; i++)
        {
            items[i].SetThumbnailData(list[i]);
        }

        titleImage.gameObject.SetActive(true);
        titleText.text = data.KEYWORD;

        isKeywordView = true;
    }

    IEnumerator MakeFiles(CategoryData data)
    {
        DropItemManager.Instance.gameObject.SetActive(false);

        yield return null;

        List<FileData> list = DataManager.Instance.GetFileList(data.CATE_SEQ);
        //List<FileData> list = DataManager.Instance.GetFileList(1);

        Debug.Log("Count : " + list.Count);

        if (list.Count < 0)
            yield break;

        if (list.Count > maxFileCount)
        {
            list = PlayManager.Instance.ShuffleList(list);
            list = list.GetRange(0, maxFileCount);
        }

        List<DropItem> items = DropItemManager.Instance.MakeDropItem(list.Count);
        for (int i = 0; i < items.Count; i++)
        {
            items[i].SetThumbnailData(list[i]);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void OnButtonClick(ThumbnailButton button)
    {
        if (button == buttonList[buttonList.Count - 1])
        {
            MakeCategoryIcon(button.GetCategoryData());
            detailView.Hide();
        }
    }

    public void OnMainButton()
    {
        PlayManager.Instance.OnMainButton();
    }

    public void OnSelectItem(DropItem item)
    {
        detailView.Show(item.file_data);
        if (string.IsNullOrEmpty(item.file_data.KEYWORD) == false)
            StartCoroutine(MakeKeywords(item.file_data));

        //if (item.keyword_data != null)
        //    SetData(item.keyword_data);
        //else
        //detailView.Show(item.file_data);
    }
}
