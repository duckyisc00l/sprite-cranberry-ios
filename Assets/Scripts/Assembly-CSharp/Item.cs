using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
	[SerializeField]
	private Vector3 pos;

	[SerializeField]
	private Quaternion rot;

	[SerializeField]
	private MonoBehaviour behavior;

	[SerializeField]
	private GameObject viewModel;

	[SerializeField]
	private GameObject LJ;

	[SerializeField]
	private GameObject player;

	private List<GameObject> items = new List<GameObject>();

	[SerializeField]
	private List<AudioClip> grabSounds = new List<AudioClip>();

	private AudioSource audioSrc;

	private bool usingGamepad;

	private void Start()
	{
		items = player.GetComponent<Inventory>().items;
		audioSrc = viewModel.GetComponent<AudioSource>();
		usingGamepad = PlayerPrefs.GetInt("usingGamepad", 0) == 1;
	}

	public void SetItem()
	{
		bool lableTriggered = player.GetComponent<GuidePlayer>().lableTriggered1;
		bool lableTriggered2 = player.GetComponent<GuidePlayer>().lableTriggered2;
		if (!lableTriggered && !base.gameObject.CompareTag("Fanta"))
		{
			player.GetComponent<GuidePlayer>().lableTriggered1 = true;
			player.GetComponent<GuidePlayer>().AssignNew((!usingGamepad) ? "USE <i>[ 1 ]</i> AND <i>[ 2 ]</i> OR <i>[ WHEEL ]</i> TO SELECT ITEMS" : "USE <i>[ LB ]</i> AND <i>[ RB ]</i> TO SELECT ITEMS", 0);
		}
		else if (lableTriggered && !lableTriggered2 && base.gameObject.CompareTag("Fanta"))
		{
			player.GetComponent<GuidePlayer>().lableTriggered2 = true;
			player.GetComponent<GuidePlayer>().AssignNew((!usingGamepad) ? "USE <i>[RMB]</i> SHAKE THE SODA SO IT'S MORE EFFECTIVE<br><i>[ SPACE ]</i> TO USE IT" : "USE <i>[ Y ]</i> SHAKE THE SODA SO IT'S MORE EFFECTIVE<br><i>[ RT ]</i> TO USE IT", 0);
			player.GetComponent<GuidePlayer>().AssignNew("SHAKE THE SODA, GET OUT, SEEK HELP AT THE GAS STATION", 1);
		}
		audioSrc.clip = grabSounds[Random.Range(0, grabSounds.Count)];
		audioSrc.Play();
		if (Compare())
		{
			Object.Destroy(base.gameObject);
			return;
		}
		items.Add(base.gameObject);
		behavior.enabled = true;
		base.gameObject.transform.SetParent(viewModel.transform);
		base.gameObject.transform.localPosition = pos;
		base.gameObject.transform.localRotation = rot;
		base.gameObject.SetActive(value: false);
	}

	private bool Compare()
	{
		int count = items.Count;
		if (count == 0)
		{
			return false;
		}
		for (int i = 0; i < count; i++)
		{
			GameObject gameObject = items[i];
			if (items[i].CompareTag(base.gameObject.tag))
			{
				if ((bool)gameObject.GetComponent<ItemQuantity>())
				{
					gameObject.GetComponent<ItemQuantity>().Add();
				}
				return true;
			}
		}
		return false;
	}
}
