using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItemManager : MonoBehaviour
{
    public static DropItemManager Instance;

    DropItem[] dummys;
    List<DropItem> items = new List<DropItem>();

	private void Awake()
	{
        Instance = this;
	}

	// Start is called before the first frame update
	void Start()
    {
        dummys = GetComponentsInChildren<DropItem>();
		for (int i = 0; i < dummys.Length; i++)
			dummys[i].gameObject.SetActive(false);
	}

    public List<DropItem> MakeDropItem(int count)
    {
        gameObject.SetActive(true);
        OnResetDrop(count);

        return items;
    }

    void OnResetDrop(int count)
    {
        for (int i = 0; i < items.Count; i++)
        {
            Destroy(items[i].gameObject);
        }
        items.Clear();

        for (int i = 0; i < count; i++)
        {
            int rand = Random.Range(0, dummys.Length);
            DropItem item = GameObject.Instantiate(dummys[rand].gameObject, transform).GetComponent<DropItem>();
            item.Initialize();

            float pos_x = Random.Range(-2f, 2f);
            int index = Mathf.RoundToInt(i / 2f);
            float pos_y = Random.Range(index * 1.5f, (index + 1) * 1.5f);
            item.transform.localPosition = new Vector3(pos_x, pos_y, 0);

            float bounciness = Mathf.Clamp(0.8f - (index / 20f), 0.1f, 0.9f);
            //Debug.Log(i + " : " + bounciness);
            item.GetComponent<Rigidbody2D>().sharedMaterial.bounciness = bounciness;

            items.Add(item);
        }
    }

    // Update is called once per frame
 //   void Update()
 //   {
	//	if (Input.GetMouseButtonDown(0))
	//	{
	//		Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
	//		RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero, 10, LayerMask.GetMask("Item"));

	//		//If something was hit, the RaycastHit2D.collider will not be null.
	//		if (hit.collider != null)
	//		{
	//			DropItem item = hit.transform.GetComponent<DropItem>();
	//			if (item != null)
	//				OnResetDrop();
	//		}
	//	}
	//}
}
