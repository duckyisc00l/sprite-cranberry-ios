using System.Collections.Generic;
using UnityEngine;

public class SodaCollision : MonoBehaviour
{
	[SerializeField]
	private GameObject spill;

	[SerializeField]
	private AudioClip hitLJ;

	public float damage = 0.05f;

	private bool triggered;

	[SerializeField]
	private bool ending;

	[Header("SOUNDS")]
	[SerializeField]
	private AudioSource hitAudioSrc;

	[SerializeField]
	private List<AudioClip> hitSounds = new List<AudioClip>();

	[SerializeField]
	private AudioSource waterAudioSrc;

	[SerializeField]
	private List<AudioClip> waterSounds = new List<AudioClip>();

	private void OnCollisionEnter(Collision hit)
	{
		if (hit.collider.name == "Player")
		{
			return;
		}
		DoSound(hitAudioSrc, hitSounds);
		if (triggered)
		{
			return;
		}
		triggered = true;
		if (spill != null)
		{
			spill.SetActive(value: true);
			GetComponent<Rigidbody>().angularDrag = 25f;
			LeanTween.scale(base.gameObject, Vector3.one * 0.5f, 0.5f).setEasePunch();
			DoSound(waterAudioSrc, waterSounds);
		}
		if (!(hit.collider.name == "LJ"))
		{
			return;
		}
		GameObject gameObject = hit.collider.gameObject;
		if (!gameObject.transform.GetChild(0).GetComponent<SkinnedMeshRenderer>().enabled)
		{
			return;
		}
		hitAudioSrc.clip = hitLJ;
		hitAudioSrc.Play();
		if (ending)
		{
			gameObject.GetComponent<NavigationScriptEnding>().health += damage;
			if (gameObject.GetComponent<NavigationScriptEnding>().sneak)
			{
				StartCoroutine(gameObject.GetComponent<NavigationScriptEnding>().DoGoBehindStun());
			}
		}
		else if (spill != null)
		{
			StartCoroutine(gameObject.GetComponent<NavigationScript>().DoFall());
		}
		else
		{
			StartCoroutine(gameObject.GetComponent<NavigationScript>().DoSlow());
		}
	}

	private void DoSound(AudioSource audioSrc, List<AudioClip> audioList)
	{
		audioSrc.clip = audioList[Random.Range(0, audioList.Count)];
		audioSrc.pitch = 1f + (float)Random.Range(0, 5) / 10f;
		audioSrc.Play();
	}
}
