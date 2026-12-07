using UnityEngine;

public class DoorAITrigger : MonoBehaviour
{
	private GameObject door;

	[SerializeField]
	private bool allowAI = true;

	private void Start()
	{
		door = base.transform.parent.gameObject;
	}

	private void OnTriggerEnter(Collider hit)
	{
		if (!(hit.name != "LJ") && allowAI)
		{
			door.GetComponent<Door>().AIOpenDoor(open: true);
		}
	}

	private void OnTriggerExit(Collider hit)
	{
		if (!(hit.name != "LJ") && allowAI)
		{
			door.GetComponent<Door>().AIOpenDoor(open: false);
		}
	}

	public void DestroyDoor()
	{
		door.GetComponent<Animator>().Play("Destroy");
		door.GetComponent<AudioSource>().Play();
	}
}
