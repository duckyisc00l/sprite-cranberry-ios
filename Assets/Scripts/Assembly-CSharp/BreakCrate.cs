using UnityEngine;

public class BreakCrate : MonoBehaviour
{
	[SerializeField]
	private GameObject LJ;

	[SerializeField]
	private GameObject player;

	private AudioSource audioSrc;

	private GameObject spriteSpread;

	private int timesHit;

	private int hitAmount;

	private void Start()
	{
		audioSrc = GetComponent<AudioSource>();
		spriteSpread = base.transform.Find("SpriteSpreadCrate").gameObject;
		base.transform.rotation = Quaternion.Euler(base.transform.up * Random.Range(0, 180));
		hitAmount = Random.Range(2, 5);
	}

	private void OnCollisionEnter(Collision hit)
	{
		if (!hit.collider.CompareTag("Fanta"))
		{
			return;
		}
		if ((bool)hit.collider.GetComponent<SodaCollision>() && hit.collider.GetComponent<SodaCollision>().damage > 0.05f)
		{
			timesHit += 2;
		}
		else
		{
			timesHit++;
		}
		audioSrc.pitch = 1f + (float)Random.Range(0, 6) / 10f;
		audioSrc.Play();
		int maxExclusive = base.transform.childCount - 1;
		if (timesHit < hitAmount)
		{
			GameObject gameObject = base.transform.GetChild(Random.Range(0, maxExclusive)).gameObject;
			GameObject obj = Object.Instantiate(base.transform.GetChild(Random.Range(0, maxExclusive)).gameObject, null);
			obj.transform.position = gameObject.transform.position;
			obj.transform.rotation = gameObject.transform.rotation;
			obj.SetActive(value: true);
		}
		else
		{
			LJ.GetComponent<NavigationScriptEnding>().cratesDestroyed++;
			if (!GetComponent<LJSodaCollision>())
			{
				player.GetComponent<Health>().hurt -= 0.5f;
			}
			DoBreakCrate();
		}
	}

	public void DoBreakCrate()
	{
		spriteSpread.gameObject.SetActive(value: true);
		spriteSpread.GetComponent<AudioSource>().pitch = 1f + (float)Random.Range(0, 6) / 10f;
		int num = base.transform.childCount - 1;
		for (int i = 0; i < num; i++)
		{
			base.transform.GetChild(i).gameObject.SetActive(value: true);
			GetComponent<Rigidbody>().isKinematic = true;
			GetComponent<BoxCollider>().enabled = false;
			GetComponent<MeshRenderer>().enabled = false;
		}
	}

	private void Update()
	{
		if (base.transform.childCount == 0)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
