using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwipeChecker : MonoBehaviour
{
	bool isDrage = false;
	Vector2 startPoint;

	void Start()
	{

	}

	public void OnDragStart()
	{
		startPoint = Input.mousePosition;
		isDrage = true;
	}

	public void OnDrag()
	{
		if (isDrage == false)
			return;

		float distance = startPoint.x - Input.mousePosition.x;
		if (distance < -100)
			OnLeftSwipe();
		else if (distance > 100)
			OnRightSwipe();
	}

	void OnLeftSwipe()
	{
		//PlayManager.Instance.detailView.OnLeftButton();
		isDrage = false;
	}

	void OnRightSwipe()
	{
		//PlayManager.Instance.detailView.OnRightButton();
		isDrage = false;
	}

	public void OnDragEnd()
	{
		isDrage = false;
	}
}
