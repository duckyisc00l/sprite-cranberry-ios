using System.Collections;
using UnityEngine;

public class SpriteCranberry : MonoBehaviour
{
	[SerializeField]
	private GameObject spriteCan;

	[SerializeField]
	private float force;

	public void ThrowSprite()
	{
		GameObject obj = Object.Instantiate(spriteCan, null);
		obj.SetActive(value: true);
		obj.GetComponent<Rigidbody>().isKinematic = false;
		obj.GetComponent<BoxCollider>().isTrigger = false;
		GetComponent<Animator>().SetTrigger("Attack");
		obj.GetComponent<AudioSource>().pitch = (float)Random.Range(-2, 3) / 10f + 1f;
		obj.transform.position = base.transform.position + (base.transform.forward / 2f + base.transform.up * 1.5f);
		obj.GetComponent<Rigidbody>().AddForce(base.transform.forward * force, ForceMode.Acceleration);
	}

	public IEnumerator ThrowSpriteCombo()
	{
		for (int i = 0; i < 3; i++)
		{
			ThrowSprite();
			yield return new WaitForSeconds(0.2f);
		}
	}
}
