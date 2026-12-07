using System.Collections;
using UnityEngine;

public class Scissors : MonoBehaviour
{
	[SerializeField]
	private Menu menu;

	[SerializeField]
	private GameObject player;

	[SerializeField]
	private GameObject LJ;

	private bool used;

	private void Start()
	{
		used = PlayerPrefs.GetInt("scissors", 0) == 1;
		if (used)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private IEnumerator RunScissorsRaw()
	{
		PlayerPrefs.SetInt("scissors", 1);
		menu.skipAudio = true;
		LJ.GetComponent<NavigationScript>().scissorsDeath = true;
		GetComponent<AudioSource>().Play();
		Object.Destroy(GetComponent<BoxCollider>());
		Object.Destroy(GetComponent<MeshRenderer>());
		yield return new WaitForSeconds(0.75f);
		player.GetComponent<Health>().DoTakeDamage(2f);
	}

	public void RunScissors()
	{
		StartCoroutine(RunScissorsRaw());
	}
}
