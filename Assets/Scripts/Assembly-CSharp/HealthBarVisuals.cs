using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBarVisuals : MonoBehaviour
{
	[SerializeField]
	private GameObject player;

	[SerializeField]
	private bool clampHealth = true;

	private GameObject bar;

	[SerializeField]
	private bool notEnding;

	[SerializeField]
	private int maxHealth;

	private Image image;

	private Animator animator;

	private float hurt;

	private float hurtLast;

	private void Start()
	{
		if (notEnding)
		{
			int num = PlayerPrefs.GetInt("modeIndex", 1);
			maxHealth = ((num > 0) ? (-2) : (-3));
		}
		else
		{
			maxHealth = 4;
		}
		bar = base.transform.GetChild(0).gameObject;
		animator = bar.GetComponent<Animator>();
		image = bar.GetComponent<Image>();
		StartCoroutine(ShowUp(2.5f));
		hurt = player.GetComponent<Health>().hurt;
		hurtLast = hurt;
	}

	private void Update()
	{
		if (clampHealth)
		{
			player.GetComponent<Health>().hurt = Mathf.Clamp(player.GetComponent<Health>().hurt, -2f, float.PositiveInfinity);
		}
		hurt = player.GetComponent<Health>().hurt;
		if (hurt != hurtLast)
		{
			animator.Play("HealHealthBar");
		}
		hurtLast = hurt;
		image.fillAmount = Mathf.Lerp(image.fillAmount, Mathf.Clamp01((hurt - 2f) / (float)maxHealth), 0.25f);
	}

	private IEnumerator ShowUp(float timeout)
	{
		bar.SetActive(value: false);
		GetComponent<Image>().enabled = false;
		yield return new WaitForSeconds(timeout);
		bar.SetActive(value: true);
		GetComponent<Image>().enabled = true;
		animator.Play("HealHealthBar");
		if (maxHealth == 4)
		{
			maxHealth = -4;
		}
	}
}
