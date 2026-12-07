using UnityEngine;

public class MoveTree : MonoBehaviour
{
	[SerializeField]
	private LayerMask layer;

	private void Awake()
	{
		if (Physics.Raycast(base.transform.position, -Vector3.up, out var hitInfo, (int)layer))
		{
			base.transform.position = hitInfo.point;
		}
	}
}
