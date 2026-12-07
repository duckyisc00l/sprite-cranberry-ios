using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySoundSoda : MonoBehaviour
{
	[SerializeField]
	private AudioSource shakeAudioSrc;

	[SerializeField]
	private List<AudioClip> shakeSounds = new List<AudioClip>();

	private bool deb;

	private void Start()
	{
		if (!GetComponent<Rigidbody>().isKinematic)
		{
			base.gameObject.GetComponent<AudioSource>().Play();
		}
	}

	private IEnumerator DoShakeSound()
	{
		if (!deb)
		{
			deb = true;
			shakeAudioSrc.clip = shakeSounds[Random.Range(0, shakeSounds.Count)];
			shakeAudioSrc.pitch = 1f + (float)Random.Range(0, 5) / 10f;
			shakeAudioSrc.Play();
			float seconds = shakeAudioSrc.clip.length * 0.35f;
			yield return new WaitForSeconds(seconds);
			deb = false;
		}
	}
}
