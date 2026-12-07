using UnityEngine;

public class TriggerAmbDeath : MonoBehaviour
{
	private void Update()
	{
		if (GetComponent<AudioSource>().pitch != 0.5f && Time.timeScale < 0.5f)
		{
			GetComponent<AudioSource>().pitch = -0.5f;
		}
	}
}
