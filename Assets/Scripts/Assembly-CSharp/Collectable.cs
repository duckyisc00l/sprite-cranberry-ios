using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> next = new List<GameObject>();

	private int count = -1;

	private BoxCollider boxCollider;

	private Animator animator;

	private AudioSource audioSrc;

	[SerializeField]
	private AudioClip collectFinal;

	private void Start()
	{
		animator = base.transform.GetChild(0).GetComponent<Animator>();
		audioSrc = base.transform.GetChild(0).GetComponent<AudioSource>();
		boxCollider = base.transform.GetChild(0).GetComponent<BoxCollider>();
	}

	private IEnumerator CollectRaw()
	{
		boxCollider.enabled = false;
		animator.Play("Collectable");
		audioSrc.Play();
		count++;
		yield return new WaitForSeconds(1.45f);
		if (count >= next.Count)
		{
			yield return new WaitForSeconds(2.75f);
			audioSrc.Stop();
			audioSrc.clip = collectFinal;
			audioSrc.Play();
			base.transform.GetChild(0).GetComponent<MeshCollider>();
		}
		else
		{
			SetPosition();
		}
	}

	public void Collect()
	{
		StartCoroutine(CollectRaw());
	}

	private void SetPosition()
	{
		base.transform.position = next[count].transform.position;
		boxCollider.enabled = true;
		animator.Play("New");
	}
}
