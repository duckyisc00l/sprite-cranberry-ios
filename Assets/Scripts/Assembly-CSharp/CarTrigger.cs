using UnityEngine;

public class CarTrigger : MonoBehaviour
{
	private GameObject car;

	private Animator animator;

	[SerializeField]
	private GameObject LJ;

	[SerializeField]
	private AudioSource audioSrc;

	private bool triggered;

	private void Start()
	{
		car = base.transform.parent.Find("Car").gameObject;
		animator = car.GetComponent<Animator>();
	}

	private void OnTriggerEnter(Collider hit)
	{
		if (!(hit.name != "Player") && !triggered)
		{
			if (LJ.GetComponent<NavigationScript>().chase)
			{
				car.SetActive(value: false);
				return;
			}
			triggered = true;
			animator.SetTrigger("Drive");
			audioSrc.Play();
		}
	}
}
