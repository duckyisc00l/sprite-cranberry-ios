using System.Collections.Generic;
using UnityEngine;

public class LJSodaCollision : MonoBehaviour
{
	[SerializeField]
	private bool crate;

	[Header("SOUNDS")]
	[SerializeField]
	private AudioSource hitAudioSrc;

	[SerializeField]
	private List<AudioClip> hitSounds = new List<AudioClip>();

	private void OnDisable()
	{
		GetComponent<Rigidbody>().isKinematic = true;
	}

	private void OnCollisionEnter(Collision hit)
	{
		if (hit.collider.name == "LJ")
		{
			return;
		}
		DoSound(hitAudioSrc, hitSounds);
		if (hit.collider.name == "Player")
		{
			GameObject gameObject = hit.collider.gameObject;
			if (!crate)
			{
				DoSound(hitAudioSrc, hitSounds);
				gameObject.GetComponent<Health>().DoTakeDamage(0.25f);
				return;
			}
			GetComponent<AudioSource>().Play();
			gameObject.GetComponent<Health>().DoTakeDamage(0.75f);
		}
		if (crate && !hit.collider.CompareTag("Crate"))
		{
			GetComponent<BreakCrate>().DoBreakCrate();
			GetComponent<AudioSource>().Play();
		}
	}

	private void DoSound(AudioSource audioSrc, List<AudioClip> audioList)
	{
		if (!(audioSrc == null))
		{
			audioSrc.clip = audioList[Random.Range(0, audioList.Count)];
			audioSrc.pitch = 1f + (float)Random.Range(0, 5) / 10f;
			audioSrc.Play();
		}
	}
}
