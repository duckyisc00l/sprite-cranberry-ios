using System.Collections;
using UnityEngine;

public class RemoveCan : MonoBehaviour
{
	private void Start()
	{
		StartCoroutine(WaitDestroy());
	}

	private IEnumerator WaitDestroy()
	{
		yield return new WaitForSeconds(5f);
		LeanTween.scale(base.gameObject, Vector3.zero, 0.5f).setEaseInCubic().setOnComplete(() =>
		{
			Object.Destroy(base.gameObject);
		});
	}
}
