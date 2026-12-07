using UnityEngine;

public class PublicTrigger : MonoBehaviour
{
	public GameObject hit;

	private void OnTriggerEnter(Collider hit)
	{
		this.hit = hit.gameObject;
	}

	private void OnTriggerExit(Collider hit)
	{
		this.hit = null;
	}
}
