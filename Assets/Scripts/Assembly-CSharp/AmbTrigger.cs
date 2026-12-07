using UnityEngine;

public class AmbTrigger : MonoBehaviour
{
	[SerializeField]
	private SkinnedMeshRenderer skinMesh;

	private bool trigger;

	private void Update()
	{
		if (skinMesh.enabled)
		{
			trigger = GetComponent<PublicTriggerPlayer>().player;
			if (trigger)
			{
				GetComponent<AudioSource>().Play();
				Object.Destroy(this);
			}
		}
	}
}
