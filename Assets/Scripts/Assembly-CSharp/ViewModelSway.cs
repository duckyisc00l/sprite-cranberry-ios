using UnityEngine;

public class ViewModelSway : MonoBehaviour
{
	[SerializeField]
	private GameObject cameraVM;

	[SerializeField]
	private float smooth = 0.25f;

	[SerializeField]
	private float animateHolderSmooth;

	private float holderSmooth;

	private GameObject holder;

	[SerializeField]
	private float valueTo = 0.75f;

	private void Start()
	{
		holder = base.transform.parent.gameObject;
		holderSmooth = animateHolderSmooth;
	}

	private void Update()
	{
		if (Time.timeScale < 0.5f)
		{
			base.gameObject.SetActive(value: false);
		}
		if (base.transform.childCount == 0)
		{
			cameraVM.SetActive(value: false);
		}
		else
		{
			cameraVM.SetActive(value: true);
		}
		SetLayer();
		base.transform.parent.transform.rotation = Quaternion.identity;
		base.transform.rotation = Quaternion.Lerp(base.transform.rotation, Camera.main.transform.rotation, smooth);
		holder.transform.localPosition = Vector3.Lerp(holder.transform.localPosition, new Vector3(0f, valueTo, 0f), holderSmooth);
	}

	private void SetLayer()
	{
		int childCount = base.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			_ = base.transform.GetChild(i).gameObject;
			base.transform.GetChild(i).gameObject.layer = base.gameObject.layer;
		}
	}

	public void AnimateUp()
	{
		holderSmooth = 1f;
		valueTo = 0f;
		holderSmooth = animateHolderSmooth;
		valueTo = 0.75f;
		holder.transform.localPosition += new Vector3(0f, 0f, -2.5f);
	}
}
