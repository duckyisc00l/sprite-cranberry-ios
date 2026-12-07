using System.Collections.Generic;
using UnityEngine;

public class Footsteps : MonoBehaviour
{
	[SerializeField]
	private LayerMask layer;

	[SerializeField]
	private List<AudioClip> wood = new List<AudioClip>();

	[SerializeField]
	private List<AudioClip> carpet = new List<AudioClip>();

	[SerializeField]
	private List<AudioClip> snow = new List<AudioClip>();

	[SerializeField]
	private AudioSource audioSrc;

	[SerializeField]
	private float height;

	private void Footstep(string str)
	{
		switch (str)
		{
		case "Wood":
			audioSrc.clip = wood[Random.Range(0, wood.Count)];
			audioSrc.Play();
			break;
		case "Carpet":
			audioSrc.clip = carpet[Random.Range(0, carpet.Count)];
			audioSrc.Play();
			break;
		case "Snow":
			audioSrc.clip = snow[Random.Range(0, wood.Count)];
			audioSrc.Play();
			break;
		}
	}

	private void DoFootstepSound()
	{
		if (Physics.Raycast(base.transform.position, -base.transform.up, out var hitInfo, height / 2f + 0.2f, layer))
		{
			Footstep(hitInfo.collider.tag);
		}
	}
}
