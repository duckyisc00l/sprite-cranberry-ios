using System.Collections.Generic;
using UnityEngine;

public class StartRandom : MonoBehaviour
{
	[SerializeField]
	private List<Transform> positions = new List<Transform>();

	[SerializeField]
	private GameObject next;

	private void Start()
	{
		Transform transform = positions[Random.Range(0, positions.Count)];
		base.gameObject.transform.position = transform.position;
		base.gameObject.transform.rotation = transform.rotation;
	}
}
