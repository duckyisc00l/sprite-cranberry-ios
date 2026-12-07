using System.Collections;
using UnityEngine;

public class BeginStart : MonoBehaviour
{
	[SerializeField]
	private GameObject fadeOut;

	private void Start()
	{
		StartCoroutine(Intro());
	}

	private void Awake()
	{
		GetComponent<AudioListener>().enabled = false;
	}

	private IEnumerator Intro()
	{
		Time.timeScale = 0.99f;
		fadeOut.SetActive(value: true);
		yield return new WaitForSeconds(2.5f);
		Time.timeScale = 1f;
		GetComponent<AudioListener>().enabled = true;
		fadeOut.GetComponent<Animator>().Play("FadeOut");
	}
}
