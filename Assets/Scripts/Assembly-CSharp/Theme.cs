using UnityEngine;

public class Theme : MonoBehaviour
{
	[SerializeField]
	private AudioClip startLoop;

	[SerializeField]
	private AudioClip loop;

	private AudioSource audioSrc;

	private bool triggered;

	private void Awake()
	{
		audioSrc = GetComponent<AudioSource>();
		audioSrc.clip = startLoop;
		audioSrc.Play();
	}

	private void Update()
	{
		if (!audioSrc.isPlaying && !triggered)
		{
			triggered = true;
			audioSrc.loop = true;
			audioSrc.clip = loop;
			audioSrc.Play();
		}
	}
}
