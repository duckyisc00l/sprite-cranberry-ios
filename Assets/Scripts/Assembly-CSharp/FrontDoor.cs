using UnityEngine;

public class FrontDoor : MonoBehaviour
{
	[SerializeField]
	private GameObject player;

	[SerializeField]
	private GameObject LJ;

	[SerializeField]
	private BoxCollider boxCollider;

	[SerializeField]
	private AudioSource audioSrc;

	[SerializeField]
	private AudioClip openSound;

	private int triggered;

	public void TryDoor()
	{
		if (triggered == 0)
		{
			player.GetComponent<GuidePlayer>().AssignNew("ARE YOU SURE?", 0);
		}
		else if (triggered == 1)
		{
			GetComponent<Animator>().Play("Open");
			LJ.GetComponent<NavigationScript>().openedDoor = true;
			StartCoroutine(LJ.GetComponent<NavigationScript>().DoRoamAround());
			boxCollider.enabled = false;
		}
		triggered++;
	}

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
}
