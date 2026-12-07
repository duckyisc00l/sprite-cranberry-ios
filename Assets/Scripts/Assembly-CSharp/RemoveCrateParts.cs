using System.Collections;
using UnityEngine;

public class RemoveCrateParts : MonoBehaviour
{
	[SerializeField]
	private bool particleRot;

	private void Start()
	{
		StartCoroutine(Remove());
	}

	private void OnDisable()
	{
		Object.Destroy(base.gameObject);
	}

	private IEnumerator Remove()
	{
		yield return new WaitForSeconds(3.5f);
		if ((bool)GetComponent<MeshCollider>())
		{
			GetComponent<MeshCollider>().enabled = false;
		}
		yield return new WaitForSeconds(2f);
		Object.Destroy(base.gameObject);
	}

	private void Update()
	{
		if (particleRot)
		{
			base.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
		}
	}
}
