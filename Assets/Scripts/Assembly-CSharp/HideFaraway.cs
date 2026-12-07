using System.Collections.Generic;
using UnityEngine;

public class HideFaraway : MonoBehaviour
{
	[Header("HOME")]
	[SerializeField]
	private float homeDecorDist;

	[SerializeField]
	private float homeLightingDist;

	[SerializeField]
	private GameObject homeMain;

	[SerializeField]
	private GameObject lighting;

	[SerializeField]
	private GameObject decor;

	[SerializeField]
	private GameObject keepFloor1;

	[SerializeField]
	private GameObject keepFloor2;

	[SerializeField]
	private GameObject floor1;

	[SerializeField]
	private GameObject buildOutter;

	[SerializeField]
	private GameObject floor2;

	[SerializeField]
	private float homeWindowDist;

	[SerializeField]
	private List<GameObject> windows = new List<GameObject>();

	[SerializeField]
	private float itemDist;

	[SerializeField]
	private GameObject items;

	[Header("OUTSIDE")]
	[SerializeField]
	private float outsideDist;

	[SerializeField]
	private GameObject trees;

	[SerializeField]
	private GameObject streetLights;

	[SerializeField]
	private float buildingsDist;

	[SerializeField]
	private GameObject buildings;

	private void Update()
	{
		HideHome();
		HideWindows();
		HideItems();
		HideChildren(trees, outsideDist);
		HideChildren(streetLights, outsideDist);
		HideChildren(buildings, buildingsDist);
	}

	private void HideHome()
	{
		if (!(homeMain == null))
		{
			float magnitude = (base.transform.position - homeMain.transform.position).magnitude;
			if (magnitude > homeDecorDist)
			{
				decor.SetActive(value: false);
			}
			else
			{
				decor.SetActive(value: true);
			}
			if (magnitude > homeLightingDist)
			{
				lighting.SetActive(value: false);
			}
			else
			{
				lighting.SetActive(value: true);
			}
			if (keepFloor1.GetComponent<PublicTriggerPlayer>().player || keepFloor2.GetComponent<PublicTriggerPlayer>().player)
			{
				floor2.SetActive(value: true);
				floor1.SetActive(value: false);
				buildOutter.SetActive(value: false);
				trees.transform.parent.gameObject.SetActive(value: false);
			}
			else
			{
				floor1.SetActive(value: true);
				buildOutter.SetActive(value: true);
				floor2.SetActive(value: false);
				trees.transform.parent.gameObject.SetActive(value: true);
			}
		}
	}

	private void HideChildren(GameObject parent, float setDist)
	{
		if (parent == null || !trees.transform.parent.gameObject.activeSelf)
		{
			return;
		}
		int childCount = parent.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = parent.transform.GetChild(i).gameObject;
			if ((base.transform.position - gameObject.transform.position).magnitude > setDist)
			{
				gameObject.SetActive(value: false);
			}
			else
			{
				gameObject.SetActive(value: true);
			}
		}
	}

	private void HideWindows()
	{
		if (decor == null || !decor.activeSelf)
		{
			return;
		}
		int count = windows.Count;
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = windows[i].gameObject;
			if ((base.transform.position - gameObject.transform.position).magnitude > homeWindowDist)
			{
				Mesh meshLOD = gameObject.GetComponent<WindowLOD>().meshLOD;
				gameObject.GetComponent<MeshFilter>().mesh = meshLOD;
			}
			else
			{
				Mesh mesh = gameObject.GetComponent<WindowLOD>().mesh;
				gameObject.GetComponent<MeshFilter>().mesh = mesh;
			}
		}
	}

	private void HideItems()
	{
		if (items == null)
		{
			return;
		}
		int childCount = items.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = items.transform.GetChild(i).gameObject;
			if (gameObject.name != "PREVIEWS" && (bool)gameObject.GetComponent<MeshRenderer>() && gameObject.GetComponent<MeshRenderer>().enabled)
			{
				float num = itemDist;
				if ((bool)gameObject.GetComponent<Rigidbody>() && !gameObject.GetComponent<Rigidbody>().isKinematic)
				{
					num = itemDist + 7.5f;
				}
				if ((base.transform.position - gameObject.transform.position).magnitude > num)
				{
					gameObject.SetActive(value: false);
				}
				else
				{
					gameObject.SetActive(value: true);
				}
			}
		}
	}
}
