using UnityEngine;

public class LJCan : MonoBehaviour
{
	[SerializeField]
	private GameObject bodySkinmesh;

	private void Update()
	{
		if (bodySkinmesh.GetComponent<SkinnedMeshRenderer>().enabled)
		{
			base.gameObject.SetActive(value: true);
		}
		else
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
