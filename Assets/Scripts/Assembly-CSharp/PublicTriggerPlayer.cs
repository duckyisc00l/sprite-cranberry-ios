using UnityEngine;

public class PublicTriggerPlayer : MonoBehaviour
{
	public bool player;

	private void OnTriggerEnter(Collider hit)
	{
		if (hit.name == "Player")
		{
			player = true;
		}
	}

	private void OnTriggerExit(Collider hit)
	{
		if (hit.name == "Player")
		{
			player = false;
		}
	}
}
