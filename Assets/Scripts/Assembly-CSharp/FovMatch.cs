using UnityEngine;

public class FovMatch : MonoBehaviour
{
	private void Update()
	{
		GetComponent<Camera>().fieldOfView = Camera.main.fieldOfView;
	}
}
