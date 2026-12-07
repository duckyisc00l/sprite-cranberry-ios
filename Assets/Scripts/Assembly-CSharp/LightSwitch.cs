using System.Collections.Generic;
using UnityEngine;

public class LightSwitch : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> lights = new List<GameObject>();

	private AudioSource audioSrc;

	private bool randomThat;

	private void Start()
	{
		audioSrc = GetComponent<AudioSource>();
		if (Random.Range(0, 2) == 1)
		{
			randomThat = true;
			ToggleLights();
		}
	}

	public void ToggleLights()
	{
		if (!randomThat)
		{
			audioSrc.Play();
		}
		randomThat = false;
		int count = lights.Count;
		for (int i = 0; i < count; i++)
		{
			Light component = lights[i].GetComponent<Light>();
			component.enabled = !component.enabled;
			if (component.transform.childCount > 0)
			{
				component.transform.Find("Ceiling Light").gameObject.SetActive(component.enabled);
			}
		}
	}
}
