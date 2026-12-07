using UnityEngine;

public class CarHornTrigger : MonoBehaviour
{
	private AudioSource audioSrc;

	[SerializeField]
	private GameObject LJ;

	private bool triggered;

	private void Start()
	{
		audioSrc = GetComponent<AudioSource>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!triggered)
		{
			triggered = true;
			audioSrc.volume = 7.5f;
			audioSrc.Play();
			LJ.GetComponent<NavigationScript>().chaseForever = true;
		}
	}
}
