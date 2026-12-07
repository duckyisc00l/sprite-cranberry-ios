using UnityEngine;

public class Door : MonoBehaviour
{
	private Animator animator;

	private AudioSource audioSrc;

	[SerializeField]
	private AudioClip openSound;

	[SerializeField]
	private AudioClip closeSound;

	[SerializeField]
	private GameObject player;

	private float Dist()
	{
		return (base.transform.position - player.transform.position).magnitude;
	}

	public void DoOpenSound()
	{
		if (!(Dist() > 2.25f))
		{
			audioSrc.clip = openSound;
			audioSrc.Play();
		}
	}

	public void DoCloseSound()
	{
		if (!(Dist() > 2.25f))
		{
			audioSrc.clip = closeSound;
			audioSrc.Play();
		}
	}

	private void Start()
	{
		animator = GetComponent<Animator>();
		audioSrc = GetComponent<AudioSource>();
	}

	public void Toggle()
	{
		bool flag = animator.GetBool("Opened");
		animator.SetBool("Opened", !flag);
	}

	public void AIOpenDoor(bool open)
	{
		animator.SetBool("Opened", open);
	}
}
