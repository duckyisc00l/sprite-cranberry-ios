using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Alarm : MonoBehaviour
{
	[SerializeField]
	private GameObject LJ;

	[SerializeField]
	private GameObject player;

	[SerializeField]
	private string moveMessage;

	[SerializeField]
	private Animator animator;

	private AudioSource audioSrc;

	private bool animate;

	[SerializeField]
	private List<Transform> positions = new List<Transform>();

	private void Start()
	{
		audioSrc = GetComponent<AudioSource>();
	}

	private IEnumerator AlarmClockRaw()
	{
		animator.SetBool("Animate", value: true);
		audioSrc.time = 0.45f;
		audioSrc.Play();
		yield return new WaitForSeconds(2.75f);
		if (audioSrc.isPlaying)
		{
			if (!LJ.GetComponent<NavigationScript>().getAlarm && LJ.GetComponent<NavigationScript>().beganRoaming)
			{
				LJ.GetComponent<NavigationScript>().alarmClock = base.gameObject;
				LJ.GetComponent<NavigationScript>().getAlarm = true;
				player.GetComponent<GuidePlayer>().AssignNew("YOU CAUSED A DISTRACTION!", 0);
			}
		}
		else if (!LJ.GetComponent<NavigationScript>().getAlarm && LJ.GetComponent<NavigationScript>().beganRoaming)
		{
			player.GetComponent<GuidePlayer>().AssignNew("HE DIDN'T NOTICE IT!", 0);
		}
	}

	public void AlarmClock()
	{
		if (LJ.GetComponent<NavigationScript>().moving)
		{
			if (!animate)
			{
				StartCoroutine(AlarmClockRaw());
			}
			else
			{
				Stop();
			}
		}
	}

	public void Stop()
	{
		animator.SetBool("Animate", value: false);
		audioSrc.Stop();
	}

	public void Move()
	{
		int count = positions.Count;
		int index = Random.Range(0, count);
		if (base.transform.position != positions[index].position)
		{
			player.GetComponent<GuidePlayer>().AssignNew(moveMessage, 0);
			base.transform.parent.position = positions[index].position;
			base.transform.parent.rotation = positions[index].rotation;
		}
	}

	private void Update()
	{
		animate = animator.GetBool("Animate");
		if (audioSrc.time > 21.5f)
		{
			Stop();
		}
	}
}
