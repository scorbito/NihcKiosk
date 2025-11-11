using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.IO;

public class PlayManager : MonoBehaviour
{
    public static PlayManager Instance;

    public enum State
    {
        Main,
        Category,
        Thumbnail,
        Detail
    }

    public MainView mainView;
    public CategoryView categoryView;
    public ThumbnailView thumbnailView;
    public DetailView detailView;

    CategoryButton selectCategoryButton;
    DropItem downItem = null;

    State state;
    
	private void Awake()
	{
        Instance = this;
	}

	// Start is called before the first frame update
	void Start()
    {
        if (Application.isEditor == false)
            Cursor.visible = false;

        DataManager.Instance.Initialize();
        mainView.Initialize();
        categoryView.Initialize();
        thumbnailView.Initialize();

        detailView.Hide();

        SetState(State.Main);
    }

	private void OnApplicationQuit()
	{
        Cursor.visible = true;
    }

	public void OnCategoryButton(CategoryButton button)
    {
        selectCategoryButton = button;

        if (state == State.Main)
            SetState(State.Category);
        else if (state == State.Category)
            categoryView.Reflash();
    }

    public CategoryButton GetCategoryButton()
    {
        return selectCategoryButton;
    }

    public void OnMainButton()
    {
        SetState(State.Main);
    }

    void OnSelectItem(DropItem item)
    {
        switch (state)
        {
            case State.Main:
                {
                    mainView.OnSelectItem(item);
                }
                break;
            case State.Category:
                {
                    categoryView.OnSelectItem(item);
                }
                break;
            case State.Thumbnail:
                {
                    thumbnailView.OnSelectItem(item);
                }
                break;
        }
    }

	public void OnReset()
    {
        
    }

    public void OnAttractPlay()
    {
        //detailView.videoView.videoPlayer.Stop();
    }

    public State GetState()
    {
        return state;
    }

    public void SetState(State s)
    {
        state = s;

        switch (state)
        {
            case State.Main:
                {
                    mainView.Show();
                    categoryView.Hide();
                    thumbnailView.Hide();

                    selectCategoryButton = null;
                }
                break;
            case State.Category:
                {
                    mainView.Hide();
                    categoryView.Show();
                    thumbnailView.Hide();
                }
                break;
            case State.Thumbnail:
                {
                    mainView.Hide();
                    categoryView.Hide();
                    thumbnailView.Show();
                }
                break;
        }
    }

    private void Update()
    {
        UpdateItemSelect();

        if (Input.GetKeyDown(KeyCode.M))
            Cursor.visible = !Cursor.visible;
    }

    void UpdateItemSelect()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject())
                return;

            downItem = GetSelectItem();
            if(downItem != null)
                downItem.IsSelect = true;
        }
        else if (Input.GetMouseButton(0) && downItem != null)
        {
            DropItem item = GetSelectItem();
            if (item == null || item != downItem)
            {
                downItem.IsSelect = false;
                //downItem = null;
            }
            else if (item == downItem && downItem.IsSelect == false)
                downItem.IsSelect = true;

        }
        else if (Input.GetMouseButtonUp(0) && downItem != null)
        {
            if(downItem.IsSelect)
                OnSelectItem(downItem);

            downItem.IsSelect = false;
            downItem = null;
        }
    }

    DropItem GetSelectItem()
    {
        Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero, 10, LayerMask.GetMask("Item"));

        //If something was hit, the RaycastHit2D.collider will not be null.
        if (hit.collider != null)
        {
            DropItem item = hit.transform.GetComponent<DropItem>();
            if (item != null)
                return item;
        }

        return null;
    }

    public bool IsPointerOverUIObject(Vector2 touchPos)
    {
        PointerEventData eventDataCurrentPosition
            = new PointerEventData(EventSystem.current);

        eventDataCurrentPosition.position = touchPos;

        List<RaycastResult> results = new List<RaycastResult>();


        EventSystem.current
        .RaycastAll(eventDataCurrentPosition, results);

        return results.Count > 0;
    }

    // Load Image
    public Texture2D LoadLocalImage(string filePath)
    {
        if (filePath.ToLower().Contains(".jpg") == false && filePath.ToLower().Contains(".png") == false && filePath.ToLower().Contains("_thum") == false)
            return null;

        string path = DataManager.Instance.RootPath + filePath;

        Texture2D tex = null;
        byte[] fileData;

        if (System.IO.File.Exists(path))
        {
            fileData = System.IO.File.ReadAllBytes(path);
            tex = new Texture2D(2, 2);
            tex.LoadImage(fileData); //..this will auto-resize the texture dimensions.

            if (tex.width <= 8 || tex.height <= 8)  // 이미지 크기가 커서 실패시 리사이징
            {
                Debug.Log("텍스쳐 크기가 너무 커서 실패 - " + path);
                //tex = LoadImageResize(path);
            }
        }
        else
            Debug.Log("이미지 파일 없음 - " + path);

        return tex;
    }

    public string GetSampleImage(bool isThumb=false)
    {
        string path = DataManager.Instance.RootPath + "sample";

        DirectoryInfo dirinfo = new DirectoryInfo(path);
        FileInfo[] files = dirinfo.GetFiles();
        List<string> list = new List<string>();

        for (int i = 0; i < files.Length; i++)
        {
            if (files[i].Extension.Equals(".sut") || files[i].Extension.Equals(".suticon"))
                continue;

            list.Add(files[i].FullName);
        }

        int index = Random.Range(0, list.Count);
        path = list[index];

        return path;
    }

    public List<T> ShuffleList<T>(List<T> list)
    {
        int random1, random2;
        T temp;

        for (int i = 0; i < list.Count; ++i)
        {
            random1 = Random.Range(0, list.Count);
            random2 = Random.Range(0, list.Count);

            temp = list[random1];
            list[random1] = list[random2];
            list[random2] = temp;
        }

        return list;
    }
}
