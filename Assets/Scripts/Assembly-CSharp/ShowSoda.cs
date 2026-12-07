using System.Collections;
using UnityEngine;

public class ShowSoda : MonoBehaviour
{
	[SerializeField]
	private GameObject player;

	public void ShowAll(bool enable)
	{
		int childCount = base.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			GameObject gameObject = base.transform.GetChild(i).gameObject;
			if (gameObject.CompareTag("Fanta"))
			{
				if (gameObject.name == "Box4")
				{
					gameObject.SetActive(enable);
					gameObject.GetComponent<MeshRenderer>().enabled = enable;
					gameObject.GetComponent<BoxCollider>().enabled = enable;
				}
				StartCoroutine(SetSoda(enable, gameObject));
			}
		}
	}

	private IEnumerator SetSoda(bool enable, GameObject soda)
	{
		while (enable)
		{
			Vector3 normalized = (player.transform.position - soda.transform.position).normalized;
			if (!(Vector3.Dot(player.transform.forward, normalized) < 0f))
			{
				break;
			}
			yield return null;
		}
		soda.GetComponent<MeshRenderer>().enabled = enable;
		soda.GetComponent<BoxCollider>().enabled = enable;
		if ((bool)soda.transform.Find("HitSounds"))
		{
			soda.transform.Find("HitSounds").GetComponent<Light>().enabled = enable;
		}
	}
}
